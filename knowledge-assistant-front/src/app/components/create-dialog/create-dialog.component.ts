import { Component, DestroyRef, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { KnowledgeService } from '../../services/knowledge.service';

@Component({
  selector: 'app-create-dialog',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    MatProgressSpinnerModule,
  ],
  template: `
    <h2 mat-dialog-title>Nuevo registro</h2>

    <mat-dialog-content>
      <mat-form-field appearance="outline" class="full-width">
        <mat-label>Título</mat-label>
        <input
          matInput
          [formControl]="titleControl"
          placeholder="Ej: ¿Qué es Angular?"
          [disabled]="saving"
        />
        @if (titleControl.invalid && titleControl.touched) {
          <mat-error>El título es obligatorio</mat-error>
        }
      </mat-form-field>

      <mat-form-field appearance="outline" class="full-width">
        <mat-label>Contenido</mat-label>
        <textarea
          matInput
          [formControl]="contentControl"
          placeholder="Describe el contenido del conocimiento..."
          rows="6"
          [disabled]="saving"
        ></textarea>
        @if (contentControl.invalid && contentControl.touched) {
          <mat-error>El contenido es obligatorio</mat-error>
        }
      </mat-form-field>

      @if (error) {
        <div class="error-msg">
          <mat-icon>error_outline</mat-icon>
          <span>Error al guardar. Intenta de nuevo.</span>
        </div>
      }
    </mat-dialog-content>

    <mat-dialog-actions align="end">
      <button mat-button [disabled]="saving" mat-dialog-close>Cancelar</button>
      <button
        mat-raised-button
        color="primary"
        [disabled]="titleControl.invalid || contentControl.invalid || saving"
        (click)="save()"
      >
        @if (saving) {
          <mat-spinner diameter="18" />
        } @else {
          <mat-icon>save</mat-icon>
        }
        Guardar
      </button>
    </mat-dialog-actions>
  `,
  styles: [
    `
      .full-width {
        width: 100%;
        margin-bottom: 8px;
      }

      mat-dialog-content {
        min-width: 420px;
        padding-top: 8px;
      }

      .error-msg {
        display: flex;
        align-items: center;
        gap: 8px;
        padding: 8px 12px;
        background: #fff3e0;
        border-radius: 4px;
        color: #e65100;
        font-size: 13px;
        margin-top: 4px;
      }

      .error-msg mat-icon {
        font-size: 18px;
        width: 18px;
        height: 18px;
      }

      mat-spinner {
        display: inline-block;
      }
    `,
  ],
})
export class CreateDialogComponent {
  private readonly dialogRef = inject(MatDialogRef<CreateDialogComponent>);
  private readonly knowledgeService = inject(KnowledgeService);
  private readonly destroyRef = inject(DestroyRef);

  readonly titleControl = new FormControl('', { nonNullable: true, validators: [Validators.required] });
  readonly contentControl = new FormControl('', { nonNullable: true, validators: [Validators.required] });
  saving = false;
  error = false;

  save(): void {
    if (this.titleControl.invalid || this.contentControl.invalid) return;

    this.saving = true;
    this.error = false;

    this.knowledgeService
      .create({ title: this.titleControl.value.trim(), content: this.contentControl.value.trim() })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.dialogRef.close(true);
        },
        error: () => {
          this.error = true;
          this.saving = false;
        },
      });
  }
}
