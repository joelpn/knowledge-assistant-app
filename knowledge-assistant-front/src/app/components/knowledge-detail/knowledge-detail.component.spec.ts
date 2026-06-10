import { ComponentFixture, TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { ActivatedRoute } from '@angular/router';
import { provideRouter } from '@angular/router';
import { of, Subject, throwError } from 'rxjs';
import { MatDialog } from '@angular/material/dialog';
import { KnowledgeDetailComponent } from './knowledge-detail.component';
import { KnowledgeService } from '../../services/knowledge.service';
import { KnowledgeRecord } from '../../models/knowledge-record.model';

describe('KnowledgeDetailComponent', () => {
  let component: KnowledgeDetailComponent;
  let fixture: ComponentFixture<KnowledgeDetailComponent>;
  let mockService: jasmine.SpyObj<KnowledgeService>;
  let paramMapSubject: Subject<{ get: (key: string) => string | null }>;

  const mockRecord: KnowledgeRecord = {
    id: 1,
    title: 'Test Document',
    content: 'Test content for the document.',
    summary: 'Executive summary.',
    category: 'Técnica',
    recommendations: '1. Do this\n2. Do that',
    createdAt: '2026-01-01T00:00:00Z',
    updatedAt: '2026-01-02T00:00:00Z',
  };

  beforeEach(async () => {
    mockService = jasmine.createSpyObj('KnowledgeService', ['getById', 'delete', 'answerQuestion']);
    paramMapSubject = new Subject();

    await TestBed.configureTestingModule({
      imports: [KnowledgeDetailComponent, NoopAnimationsModule],
      providers: [
        provideRouter([]),
        { provide: KnowledgeService, useValue: mockService },
        {
          provide: ActivatedRoute,
          useValue: { paramMap: paramMapSubject.asObservable() },
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(KnowledgeDetailComponent);
    component = fixture.componentInstance;
  });

  it('should create', () => {
    paramMapSubject.next({ get: () => '1' });
    mockService.getById.and.returnValue(of(mockRecord));
    fixture.detectChanges();
    expect(component).toBeTruthy();
  });

  it('should load and render the record title', () => {
    mockService.getById.and.returnValue(of(mockRecord));
    paramMapSubject.next({ get: () => '1' });
    fixture.detectChanges();

    expect(component.record).toEqual(mockRecord);
    expect(component.loading).toBeFalse();

    const titleEl = fixture.debugElement.query(By.css('mat-card-title'));
    expect(titleEl.nativeElement.textContent).toContain('Test Document');
  });

  it('should show loading state initially', () => {
    expect(component.loading).toBeTrue();
  });

  it('should handle load error', () => {
    mockService.getById.and.returnValue(throwError(() => new Error('fail')));
    paramMapSubject.next({ get: () => '1' });
    fixture.detectChanges();

    expect(component.error).toBeTrue();
    expect(component.loading).toBeFalse();
  });

  it('should handle invalid id param', () => {
    paramMapSubject.next({ get: () => 'abc' });
    fixture.detectChanges();

    expect(component.error).toBeTrue();
  });

  it('should call delete and navigate to dashboard on success', () => {
    mockService.getById.and.returnValue(of(mockRecord));
    paramMapSubject.next({ get: () => '1' });
    fixture.detectChanges();

    const dialog = TestBed.inject(MatDialog);
    spyOn(dialog, 'open').and.returnValue({ afterClosed: () => of(true) } as any);
    mockService.delete.and.returnValue(of(void 0));
    const routerSpy = spyOn(component['router'], 'navigate');

    component.deleteRecord();

    expect(mockService.delete).toHaveBeenCalledWith(1);
    expect(routerSpy).toHaveBeenCalledWith(['/dashboard']);
  });

  it('should not delete without dialog confirmation', () => {
    mockService.getById.and.returnValue(of(mockRecord));
    paramMapSubject.next({ get: () => '1' });
    fixture.detectChanges();

    const dialog = TestBed.inject(MatDialog);
    spyOn(dialog, 'open').and.returnValue({ afterClosed: () => of(false) } as any);

    component.deleteRecord();

    expect(mockService.delete).not.toHaveBeenCalled();
  });

  it('should send query and display answer', () => {
    component.record = mockRecord;
    component.queryText = 'What is this?';
    mockService.answerQuestion.and.returnValue(of({ answer: 'This is a test.' }));

    component.sendQuery();

    expect(mockService.answerQuestion).toHaveBeenCalledWith(1, 'What is this?');
    expect(component.queryAnswer).toBe('This is a test.');
    expect(component.queryText).toBe('');
  });

  it('should handle query error', () => {
    component.record = mockRecord;
    component.queryText = 'What?';
    mockService.answerQuestion.and.returnValue(throwError(() => new Error('fail')));

    component.sendQuery();

    expect(component.queryError).toBeTrue();
    expect(component.queryLoading).toBeFalse();
  });

  it('should not send empty query', () => {
    component.record = mockRecord;
    component.queryText = '   ';

    component.sendQuery();

    expect(mockService.answerQuestion).not.toHaveBeenCalled();
  });
});
