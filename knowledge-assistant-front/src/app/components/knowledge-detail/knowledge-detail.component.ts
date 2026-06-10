import { CommonModule } from '@angular/common';
import { Component, DestroyRef, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTabsModule } from '@angular/material/tabs';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { filter, interval, switchMap, takeWhile } from 'rxjs';
import { ConfirmDialogComponent } from '../confirm-dialog/confirm-dialog.component';
import { KnowledgeRecord } from '../../models/knowledge-record.model';
import { KnowledgeService } from '../../services/knowledge.service';

@Component({
  selector: 'app-knowledge-detail',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    RouterLink,
    MatCardModule,
    MatTabsModule,
    MatInputModule,
    MatFormFieldModule,
    MatButtonModule,
    MatProgressSpinnerModule,
    MatIconModule,
    MatDialogModule,
  ],
  template: `
    <div class="detail-container">
      <div class="top-bar">
        <a mat-button routerLink="/dashboard" class="back-link">
          <mat-icon>arrow_back</mat-icon>
          Volver al listado
        </a>
        <div class="top-bar-actions">
          <button mat-stroked-button (click)="refresh()" [disabled]="loading">
            <mat-icon>refresh</mat-icon>
            Refrescar
          </button>
          @if (!editing) {
            <button mat-stroked-button color="primary" (click)="startEditing()">
              <mat-icon>edit</mat-icon>
              Editar
            </button>
            <button
              mat-stroked-button
              color="warn"
              [disabled]="deleting"
              (click)="deleteRecord()"
            >
              @if (deleting) {
                <mat-spinner diameter="18" />
              } @else {
                <mat-icon>delete</mat-icon>
              }
              Eliminar
            </button>
          }
        </div>
      </div>

      @if (loading) {
        <div class="loading-state">
          <mat-spinner diameter="48" />
          <p>Cargando registro...</p>
        </div>
      } @else if (error) {
        <div class="error-state">
          <mat-icon class="error-icon">error_outline</mat-icon>
          <p>No se pudo cargar el registro</p>
          <a mat-raised-button color="primary" routerLink="/dashboard">Volver</a>
        </div>
      } @else if (record) {
        <mat-card class="header-card">
          <mat-card-header>
            @if (editing) {
              <div class="edit-title-field">
                <mat-form-field appearance="outline" class="full-width">
                  <mat-label>Título</mat-label>
                  <input matInput [formControl]="titleControl" />
                </mat-form-field>
              </div>
            } @else {
              <mat-card-title>{{ record.title }}</mat-card-title>
            }
            <mat-card-subtitle>
              @if (record.category) {
                <span class="category-badge">{{ record.category }}</span>
              }
              <span class="date-text">
                Creado: {{ record.createdAt | date: 'dd/MM/yyyy HH:mm' }}
              </span>
              @if (record.updatedAt) {
                <span class="date-text">
                  · Actualizado: {{ record.updatedAt | date: 'dd/MM/yyyy HH:mm' }}
                </span>
              }
            </mat-card-subtitle>
          </mat-card-header>
        </mat-card>

        <mat-card class="detail-card">
          <mat-tab-group animationDuration="300ms">
            <mat-tab label="Contenido original">
              <div class="tab-content">
                @if (editing) {
                  <mat-form-field appearance="outline" class="full-width">
                    <mat-label>Contenido</mat-label>
                    <textarea
                      matInput
                      [formControl]="contentControl"
                      rows="12"
                    ></textarea>
                  </mat-form-field>
                  <div class="edit-actions">
                    <button mat-button (click)="cancelEditing()">Cancelar</button>
                    <button
                      mat-raised-button
                      color="primary"
                      [disabled]="titleControl.invalid || contentControl.invalid || saving"
                      (click)="saveEdit()"
                    >
                      @if (saving) {
                        <mat-spinner diameter="18" />
                      } @else {
                        <mat-icon>save</mat-icon>
                      }
                      Guardar
                    </button>
                  </div>
                } @else {
                  <p class="content-text">{{ record.content }}</p>
                }
              </div>
            </mat-tab>

            <mat-tab label="Resumen">
              <div class="tab-content">
                @if (record.summary) {
                  <p class="summary-text">{{ record.summary }}</p>
                } @else {
                  <div class="pending-ai">
                    <mat-spinner diameter="20" />
                    <span>Generando resumen con IA...</span>
                  </div>
                }
              </div>
            </mat-tab>

            <mat-tab label="Recomendaciones">
              <div class="tab-content">
                @if (record.recommendations) {
                  <p class="recommendations-text">{{ record.recommendations }}</p>
                } @else {
                  <div class="pending-ai">
                    <mat-spinner diameter="20" />
                    <span>Generando recomendaciones con IA...</span>
                  </div>
                }
              </div>
            </mat-tab>
          </mat-tab-group>
        </mat-card>

        <mat-card class="qa-card">
          <mat-card-header>
            <mat-card-title>Consulta interactiva</mat-card-title>
            <mat-card-subtitle>
              Haz una pregunta sobre este documento y la IA la responderá
            </mat-card-subtitle>
          </mat-card-header>

          <mat-card-content>
            @if (queryError) {
              <div class="error-box">
                <mat-icon>error_outline</mat-icon>
                <span>Error al obtener respuesta. Intenta de nuevo.</span>
                <button mat-button color="primary" (click)="sendQuery()">Reintentar</button>
              </div>
            }
            @if (queryAnswer) {
              <div class="answer-box">
                <div class="answer-header">
                  <mat-icon color="primary">smart_toy</mat-icon>
                  <span>Respuesta</span>
                </div>
                <p class="answer-text">{{ queryAnswer }}</p>
              </div>
            }
          </mat-card-content>

          <mat-card-actions class="qa-input-row">
            <mat-form-field appearance="outline" class="qa-input">
              <mat-label>Escribe tu pregunta...</mat-label>
              <input
                matInput
                [(ngModel)]="queryText"
                (keyup.enter)="sendQuery()"
                [disabled]="queryLoading"
                placeholder="¿Qué quieres saber sobre este documento?"
              />
            </mat-form-field>
            <button
              mat-raised-button
              color="primary"
              class="qa-send-btn"
              [disabled]="!queryText.trim() || queryLoading"
              (click)="sendQuery()"
            >
              @if (queryLoading) {
                <mat-spinner diameter="20" />
              } @else {
                <mat-icon>send</mat-icon>
              }
              Enviar
            </button>
          </mat-card-actions>
        </mat-card>
      }
    </div>
  `,
  styles: [
    `
      .detail-container {
        max-width: 1000px;
        margin: 0 auto;
        padding: 24px;
        display: flex;
        flex-direction: column;
        gap: 16px;
      }

      .top-bar {
        display: flex;
        align-items: center;
        justify-content: space-between;
      }

      .top-bar-actions {
        display: flex;
        align-items: center;
        gap: 8px;
      }

      .back-link {
        align-self: flex-start;
        display: flex;
        align-items: center;
        gap: 4px;
      }

      .loading-state,
      .error-state {
        display: flex;
        flex-direction: column;
        align-items: center;
        justify-content: center;
        padding: 80px 0;
        gap: 12px;
        color: rgba(0, 0, 0, 0.6);
      }

      .error-icon {
        font-size: 48px;
        width: 48px;
        height: 48px;
        color: #f44336;
      }

      .header-card mat-card-header {
        padding-bottom: 0;
      }

      .category-badge {
        display: inline-block;
        background: #e3f2fd;
        color: #1565c0;
        padding: 2px 10px;
        border-radius: 12px;
        font-size: 12px;
        font-weight: 500;
        margin-right: 12px;
      }

      .date-text {
        font-size: 12px;
        color: rgba(0, 0, 0, 0.5);
      }

      .detail-card {
        min-height: 200px;
      }

      .tab-content {
        padding: 20px 4px;
      }

      .content-text {
        white-space: pre-wrap;
        line-height: 1.7;
        margin: 0;
      }

      .summary-text {
        line-height: 1.7;
        font-style: italic;
        color: rgba(0, 0, 0, 0.75);
        margin: 0;
      }

      .recommendations-text {
        white-space: pre-wrap;
        line-height: 1.7;
        margin: 0;
      }

      .pending-ai {
        display: flex;
        align-items: center;
        gap: 10px;
        color: rgba(0, 0, 0, 0.5);
        font-size: 14px;
        padding: 24px 0;
      }

      .qa-card {
        margin-top: 8px;
      }

      .error-box {
        display: flex;
        align-items: center;
        gap: 8px;
        padding: 12px 16px;
        background: #fff3e0;
        border: 1px solid #ffcc02;
        border-radius: 6px;
        color: #e65100;
        font-size: 14px;
        margin: 12px 0 0;
      }

      .error-box mat-icon {
        font-size: 20px;
        width: 20px;
        height: 20px;
      }

      .answer-box {
        background: #f5f5f5;
        border-radius: 8px;
        padding: 16px;
        margin: 12px 0 0;
        border-left: 4px solid #3f51b5;
      }

      .answer-header {
        display: flex;
        align-items: center;
        gap: 8px;
        font-weight: 500;
        font-size: 14px;
        margin-bottom: 8px;
      }

      .answer-text {
        margin: 0;
        line-height: 1.6;
        white-space: pre-wrap;
      }

      .qa-input-row {
        display: flex;
        align-items: flex-start;
        gap: 12px;
        padding: 16px;
      }

      .qa-input {
        flex: 1;
      }

      .qa-send-btn {
        display: flex;
        align-items: center;
        gap: 6px;
        min-width: 110px;
        height: 56px;
      }

      .qa-send-btn mat-spinner {
        display: inline-block;
      }

      .full-width {
        width: 100%;
      }

      .edit-title-field {
        width: 100%;
        margin-bottom: 8px;
      }

      .edit-actions {
        display: flex;
        justify-content: flex-end;
        gap: 8px;
        margin-top: 12px;
      }

      mat-spinner {
        display: inline-block;
      }
    `,
  ],
})
export class KnowledgeDetailComponent {
  private readonly route = inject(ActivatedRoute);
  private readonly knowledgeService = inject(KnowledgeService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly dialog = inject(MatDialog);

  record: KnowledgeRecord | null = null;
  loading = true;
  error = false;
  private recordId: number | null = null;

  private readonly router = inject(Router);

  queryText = '';
  queryLoading = false;
  queryError = false;
  queryAnswer: string | null = null;
  deleting = false;

  editing = false;
  saving = false;
  readonly titleControl = new FormControl('', { nonNullable: true, validators: [Validators.required] });
  readonly contentControl = new FormControl('', { nonNullable: true, validators: [Validators.required] });

  constructor() {
    this.route.paramMap
      .pipe(
        switchMap((params) => {
          const idParam = params.get('id');
          const id = idParam ? Number(idParam) : NaN;
          if (!idParam || isNaN(id)) {
            this.error = true;
            this.loading = false;
            return [];
          }
          this.recordId = id;
          this.loading = true;
          this.error = false;
          return this.loadRecord(id);
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (record) => {
          this.record = record;
          this.loading = false;
          this.startAiPolling();
        },
        error: () => {
          this.record = null;
          this.error = true;
          this.loading = false;
        },
      });
  }

  private loadRecord(id: number) {
    return this.knowledgeService.getById(id);
  }

  private startAiPolling(): void {
    if (!this.recordId || (this.record?.summary && this.record?.recommendations)) return;

    interval(10000)
      .pipe(
        switchMap(() => this.knowledgeService.getById(this.recordId!)),
        takeWhile((record) => !record.summary || !record.recommendations, true),
        filter((record) => !!record),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (record) => {
          this.record = record;
        },
      });
  }

  refresh(): void {
    if (!this.recordId) return;
    this.loading = true;

    this.loadRecord(this.recordId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (record) => {
          this.record = record;
          this.loading = false;
        },
        error: () => {
          this.loading = false;
        },
      });
  }

  startEditing(): void {
    if (!this.record) return;
    this.titleControl.setValue(this.record.title);
    this.contentControl.setValue(this.record.content);
    this.editing = true;
  }

  cancelEditing(): void {
    this.editing = false;
  }

  saveEdit(): void {
    if (!this.record || this.titleControl.invalid || this.contentControl.invalid) return;

    this.saving = true;
    this.knowledgeService
      .update(this.record.id, {
        title: this.titleControl.value.trim(),
        content: this.contentControl.value.trim(),
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (updated) => {
          this.record = updated;
          this.editing = false;
          this.saving = false;
        },
        error: () => {
          this.saving = false;
        },
      });
  }

  deleteRecord(): void {
    if (!this.recordId) return;

    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      width: '400px',
      data: {
        title: 'Confirmar eliminación',
        message: '¿Eliminar este registro permanentemente?',
      },
    });

    dialogRef.afterClosed().pipe(takeUntilDestroyed(this.destroyRef)).subscribe(result => {
      if (!result) return;

      this.deleting = true;
      this.knowledgeService
        .delete(this.recordId!)
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: () => {
            this.router.navigate(['/dashboard']);
          },
          error: () => {
            this.deleting = false;
          },
        });
    });
  }

  sendQuery(): void {
    const question = this.queryText.trim();
    if (!question || !this.record || this.queryLoading) return;

    this.queryLoading = true;
    this.queryAnswer = null;
    this.queryError = false;

    this.knowledgeService.answerQuestion(this.record.id, question)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.queryAnswer = res.answer;
          this.queryText = '';
          this.queryLoading = false;
        },
        error: () => {
          this.queryLoading = false;
          this.queryError = true;
        },
      });
  }
}
