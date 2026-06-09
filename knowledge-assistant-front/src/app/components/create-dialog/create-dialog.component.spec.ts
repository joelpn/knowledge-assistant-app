import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { of, throwError } from 'rxjs';
import { CreateDialogComponent } from './create-dialog.component';
import { KnowledgeService } from '../../services/knowledge.service';

describe('CreateDialogComponent', () => {
  let component: CreateDialogComponent;
  let fixture: ComponentFixture<CreateDialogComponent>;
  let mockService: jasmine.SpyObj<KnowledgeService>;

  beforeEach(async () => {
    mockService = jasmine.createSpyObj('KnowledgeService', ['create']);
    mockService.create.and.returnValue(of({ id: 1, title: 'New', content: 'Content', summary: null, category: null, recommendations: null, createdAt: '', updatedAt: '' }));

    await TestBed.configureTestingModule({
      imports: [CreateDialogComponent, NoopAnimationsModule],
      providers: [
        { provide: KnowledgeService, useValue: mockService },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(CreateDialogComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should start with empty form', () => {
    expect(component.titleControl.value).toBe('');
    expect(component.contentControl.value).toBe('');
    expect(component.saving).toBeFalse();
    expect(component.error).toBeFalse();
  });

  it('should not save when form is invalid', () => {
    component.save();
    expect(mockService.create).not.toHaveBeenCalled();
  });

  it('should save when form is valid', () => {
    component.titleControl.setValue('Test Title');
    component.contentControl.setValue('Test Content');

    component.save();

    expect(mockService.create).toHaveBeenCalledWith({ title: 'Test Title', content: 'Test Content' });
  });

  it('should close dialog with true on successful save', () => {
    const closeSpy = spyOn(component['dialogRef'], 'close');
    component.titleControl.setValue('Title');
    component.contentControl.setValue('Content');

    component.save();

    expect(closeSpy).toHaveBeenCalledWith(true);
  });

  it('should set error on save failure', () => {
    mockService.create.and.returnValue(throwError(() => new Error('fail')));
    component.titleControl.setValue('Title');
    component.contentControl.setValue('Content');

    component.save();

    expect(component.error).toBeTrue();
    expect(component.saving).toBeFalse();
  });

  it('should trim values before sending', () => {
    component.titleControl.setValue('  Title with spaces  ');
    component.contentControl.setValue('  Content with spaces  ');

    component.save();

    expect(mockService.create).toHaveBeenCalledWith({ title: 'Title with spaces', content: 'Content with spaces' });
  });
});
