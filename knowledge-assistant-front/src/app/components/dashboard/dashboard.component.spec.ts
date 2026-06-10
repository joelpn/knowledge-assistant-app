import { ComponentFixture, TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { MatDialog } from '@angular/material/dialog';
import { DashboardComponent } from './dashboard.component';
import { KnowledgeService } from '../../services/knowledge.service';
import { KnowledgeResponse } from '../../models/knowledge-record.model';

describe('DashboardComponent', () => {
  let component: DashboardComponent;
  let fixture: ComponentFixture<DashboardComponent>;
  let mockService: jasmine.SpyObj<KnowledgeService>;

  const emptyResponse: KnowledgeResponse = {
    records: [],
    totalCount: 0,
    totalPages: 0,
    hasNextPage: false,
    hasPreviousPage: false,
  };

  beforeEach(async () => {
    mockService = jasmine.createSpyObj('KnowledgeService', ['getAll', 'delete']);
    mockService.getAll.and.returnValue(of(emptyResponse));

    await TestBed.configureTestingModule({
      imports: [DashboardComponent, NoopAnimationsModule],
      providers: [
        provideRouter([]),
        { provide: KnowledgeService, useValue: mockService },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(DashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load records on init', () => {
    expect(mockService.getAll).toHaveBeenCalled();
    expect(component.records).toEqual([]);
    expect(component.loading).toBeFalse();
  });

  it('should display records when data arrives', () => {
    const response: KnowledgeResponse = {
      records: [
        { id: 1, title: 'Test', content: 'C', summary: null, category: null, recommendations: null, createdAt: '2026-01-01', updatedAt: '' },
      ],
      totalCount: 1,
      totalPages: 1,
      hasNextPage: false,
      hasPreviousPage: false,
    };
    mockService.getAll.and.returnValue(of(response));

    component.refresh();

    expect(component.records.length).toBe(1);
    expect(component.records[0].title).toBe('Test');
  });

  it('should set hasAiProcessing when records have no summary', () => {
    const response: KnowledgeResponse = {
      records: [
        { id: 1, title: 'A', content: 'C', summary: null, category: null, recommendations: null, createdAt: '2026-01-01', updatedAt: '' },
      ],
      totalCount: 1,
      totalPages: 1,
      hasNextPage: false,
      hasPreviousPage: false,
    };
    mockService.getAll.and.returnValue(of(response));

    component.refresh();

    expect(component.hasAiProcessing).toBeTrue();
  });

  it('should not set hasAiProcessing when all records have summary', () => {
    const response: KnowledgeResponse = {
      records: [
        { id: 1, title: 'A', content: 'C', summary: 'Done', category: 'Técnica', recommendations: 'Do this', createdAt: '2026-01-01', updatedAt: '' },
      ],
      totalCount: 1,
      totalPages: 1,
      hasNextPage: false,
      hasPreviousPage: false,
    };
    mockService.getAll.and.returnValue(of(response));

    component.refresh();

    expect(component.hasAiProcessing).toBeFalse();
  });

  it('should handle load error', () => {
    mockService.getAll.and.returnValue(throwError(() => new Error('fail')));

    component.refresh();

    expect(component.loadError).toBeTrue();
    expect(component.records).toEqual([]);
  });

  it('should call delete with dialog confirmation and refresh on success', () => {
    const dialog = TestBed.inject(MatDialog);
    spyOn(dialog, 'open').and.returnValue({ afterClosed: () => of(true) } as any);
    mockService.delete.and.returnValue(of(void 0));

    component.deleteRecord(1);

    expect(mockService.delete).toHaveBeenCalledWith(1);
    expect(mockService.getAll).toHaveBeenCalled();
  });

  it('should not call delete without dialog confirmation', () => {
    const dialog = TestBed.inject(MatDialog);
    spyOn(dialog, 'open').and.returnValue({ afterClosed: () => of(false) } as any);

    component.deleteRecord(1);

    expect(mockService.delete).not.toHaveBeenCalled();
  });

  it('should update pagination on page change', () => {
    component.onPageChange({ pageIndex: 1, pageSize: 25, length: 50 } as any);

    expect(component.pageIndex).toBe(1);
    expect(component.pageSize).toBe(25);
    expect(mockService.getAll).toHaveBeenCalled();
  });

  it('should render title in template', () => {
    const heading = fixture.debugElement.query(By.css('h1'));
    expect(heading).toBeTruthy();
    expect(heading.nativeElement.textContent).toContain('Base de Conocimiento');
  });
});
