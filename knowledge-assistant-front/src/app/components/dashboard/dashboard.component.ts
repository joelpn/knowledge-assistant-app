import { CommonModule } from '@angular/common';
import { Component, DestroyRef, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { RouterLink } from '@angular/router';
import { combineLatest, debounceTime, distinctUntilChanged, filter, interval, map, startWith, switchMap } from 'rxjs';
import { ConfirmDialogComponent } from '../confirm-dialog/confirm-dialog.component';
import { CreateDialogComponent } from '../create-dialog/create-dialog.component';
import { KnowledgeRecord } from '../../models/knowledge-record.model';
import { KnowledgeService } from '../../services/knowledge.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink,
    MatTableModule,
    MatPaginatorModule,
    MatInputModule,
    MatFormFieldModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatChipsModule,
    MatDialogModule,
    MatSelectModule,
    MatTooltipModule,
  ],
  template: `
    <div class="dashboard-container">
      <div class="dashboard-header">
        <h1>Base de Conocimiento</h1>
        <div class="header-actions">
          @if (hasAiProcessing) {
            <span class="auto-refresh-indicator">
              <mat-icon class="spin-icon">autorenew</mat-icon>
              Procesando IA...
            </span>
          }
          <button mat-stroked-button (click)="refresh()" [disabled]="loading">
            <mat-icon>refresh</mat-icon>
            Refrescar
          </button>
          <button mat-raised-button color="primary" (click)="openCreateDialog()">
            <mat-icon>add</mat-icon>
            Nuevo registro
          </button>
        </div>
      </div>

      @if (loadError) {
        <div class="error-banner">
          <mat-icon>error_outline</mat-icon>
          <span>Error al cargar los datos.</span>
          <button mat-button color="primary" (click)="refresh()">Reintentar</button>
        </div>
      }

      <div class="filters-row">
        <mat-form-field appearance="outline" class="search-field">
          <mat-icon matPrefix>search</mat-icon>
          <input
            matInput
            placeholder="Buscar por título o contenido..."
            [formControl]="searchControl"
          />
          <button
            *ngIf="searchControl.value"
            matSuffix
            mat-icon-button
            aria-label="Clear"
            (click)="searchControl.reset()"
          >
            <mat-icon>close</mat-icon>
          </button>
        </mat-form-field>

        <mat-form-field appearance="outline" class="category-field">
          <mat-icon matPrefix>folder</mat-icon>
          <mat-select [formControl]="categoryControl" placeholder="Todas las categorías">
            <mat-option [value]="null">Todas las categorías</mat-option>
            @for (cat of categories; track cat) {
              <mat-option [value]="cat">{{ cat }}</mat-option>
            }
          </mat-select>
          <button
            *ngIf="categoryControl.value"
            matSuffix
            mat-icon-button
            aria-label="Clear category"
            (click)="categoryControl.reset(); $event.stopPropagation()"
          >
            <mat-icon>close</mat-icon>
          </button>
        </mat-form-field>
      </div>

      <div class="table-wrapper">
        @if (loading) {
          <div class="loading-overlay">
            <mat-spinner diameter="40" />
          </div>
        }

        <table mat-table [dataSource]="records" class="knowledge-table">
          <ng-container matColumnDef="title">
            <th mat-header-cell *matHeaderCellDef>Título</th>
            <td mat-cell *matCellDef="let record">{{ record.title }}</td>
          </ng-container>

          <ng-container matColumnDef="category">
            <th mat-header-cell *matHeaderCellDef>Categoría</th>
            <td mat-cell *matCellDef="let record">
              @if (record.category) {
                <mat-chip>{{ record.category }}</mat-chip>
              } @else {
                <span class="no-category">—</span>
              }
            </td>
          </ng-container>

          <ng-container matColumnDef="aiStatus">
            <th mat-header-cell *matHeaderCellDef>Procesamiento IA</th>
            <td mat-cell *matCellDef="let record">
              @if (record.summary) {
                <span class="ai-done">
                  <mat-icon class="check-icon" color="primary">check_circle</mat-icon>
                  Procesado
                </span>
              } @else {
                <span class="ai-pending">
                  <mat-spinner diameter="16" class="inline-spinner" />
                  <span class="pending-text">Procesando en segundo plano...</span>
                </span>
              }
            </td>
          </ng-container>

          <ng-container matColumnDef="createdAt">
            <th mat-header-cell *matHeaderCellDef>Fecha de creación</th>
            <td mat-cell *matCellDef="let record">
              {{ record.createdAt | date: 'dd/MM/yyyy HH:mm' }}
            </td>
          </ng-container>

          <ng-container matColumnDef="acciones">
            <th mat-header-cell *matHeaderCellDef></th>
            <td mat-cell *matCellDef="let record" (click)="$event.stopPropagation()">
              <button
                mat-icon-button
                color="warn"
                matTooltip="Eliminar"
                [disabled]="deletingId === record.id"
                (click)="deleteRecord(record.id)"
              >
                @if (deletingId === record.id) {
                  <mat-spinner diameter="18" />
                } @else {
                  <mat-icon>delete</mat-icon>
                }
              </button>
            </td>
          </ng-container>

          <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
          <tr
            mat-row
            *matRowDef="let row; columns: displayedColumns"
            [routerLink]="['/knowledge', row.id]"
            class="clickable-row"
          ></tr>
        </table>

        @if (records.length === 0 && !loading) {
          <div class="empty-state">
            <mat-icon class="empty-icon">inventory_2</mat-icon>
            <p>No se encontraron registros</p>
          </div>
        }
      </div>

      <mat-paginator
        [length]="total"
        [pageSize]="pageSize"
        [pageIndex]="pageIndex"
        [pageSizeOptions]="[5, 10, 25]"
        (page)="onPageChange($event)"
        showFirstLastButtons
      >
      </mat-paginator>
    </div>
  `,
  styles: [
    `
      .dashboard-container {
        max-width: 1200px;
        margin: 0 auto;
        padding: 24px;
        display: flex;
        flex-direction: column;
        gap: 16px;
      }

      .dashboard-header {
        display: flex;
        align-items: center;
        justify-content: space-between;
      }

      .dashboard-header h1 {
        margin: 0;
        font-size: 24px;
        font-weight: 500;
      }

      .header-actions {
        display: flex;
        align-items: center;
        gap: 8px;
      }

      .auto-refresh-indicator {
        display: flex;
        align-items: center;
        gap: 4px;
        font-size: 12px;
        color: rgba(0, 0, 0, 0.5);
      }

      .spin-icon {
        animation: spin 1.5s linear infinite;
        font-size: 18px;
        width: 18px;
        height: 18px;
      }

      @keyframes spin {
        from { transform: rotate(0deg); }
        to { transform: rotate(360deg); }
      }

      .error-banner {
        display: flex;
        align-items: center;
        gap: 8px;
        padding: 12px 16px;
        background: #fff3e0;
        border: 1px solid #ffcc02;
        border-radius: 6px;
        color: #e65100;
        font-size: 14px;
      }

      .error-banner mat-icon {
        font-size: 20px;
        width: 20px;
        height: 20px;
      }

      .filters-row {
        display: flex;
        gap: 12px;
        align-items: flex-start;
      }

      .search-field {
        flex: 1;
      }

      .category-field {
        width: 220px;
        flex-shrink: 0;
      }

      .table-wrapper {
        position: relative;
        min-height: 200px;
      }

      .loading-overlay {
        position: absolute;
        inset: 0;
        display: flex;
        align-items: center;
        justify-content: center;
        background: rgba(255, 255, 255, 0.7);
        z-index: 10;
      }

      .knowledge-table {
        width: 100%;
      }

      .mat-column-title {
        flex: 2;
      }

      .mat-column-category {
        flex: 1;
      }

      .mat-column-aiStatus {
        flex: 1;
      }

      .mat-column-createdAt {
        flex: 1;
      }

      .mat-column-acciones {
        flex: 0 0 64px;
        text-align: center;
      }

      .no-category {
        color: rgba(0, 0, 0, 0.38);
      }

      .ai-done {
        display: inline-flex;
        align-items: center;
        gap: 6px;
        color: #2e7d32;
        font-size: 13px;
      }

      .check-icon {
        font-size: 18px;
        width: 18px;
        height: 18px;
      }

      .ai-pending {
        display: inline-flex;
        align-items: center;
        gap: 8px;
      }

      .inline-spinner {
        display: inline-flex;
      }

      .pending-text {
        font-size: 13px;
        color: rgba(0, 0, 0, 0.6);
      }

      .empty-state {
        display: flex;
        flex-direction: column;
        align-items: center;
        justify-content: center;
        padding: 48px 0;
        color: rgba(0, 0, 0, 0.38);
      }

      .clickable-row {
        cursor: pointer;
        transition: background-color 0.2s;
      }

      .clickable-row:hover {
        background-color: #f5f5f5;
      }

      .empty-icon {
        font-size: 48px;
        width: 48px;
        height: 48px;
        margin-bottom: 8px;
      }
    `,
  ],
})
export class DashboardComponent {
  private readonly knowledgeService = inject(KnowledgeService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly dialog = inject(MatDialog);

  readonly searchControl = new FormControl('');
  readonly categoryControl = new FormControl<string | null>(null);

  readonly categories = [
    'Técnica',
    'Financiera',
    'Legal',
    'Recursos Humanos',
    'Operaciones',
    'Estrategia',
  ];

  records: KnowledgeRecord[] = [];
  total = 0;
  totalPages = 0;
  hasNextPage = false;
  hasPreviousPage = false;
  pageIndex = 0;
  pageSize = 10;
  loading = false;
  loadError = false;
  hasAiProcessing = false;

  deletingId: number | null = null;

  readonly displayedColumns = ['title', 'category', 'aiStatus', 'createdAt', 'acciones'];

  constructor() {
    combineLatest([
      this.searchControl.valueChanges.pipe(debounceTime(400), distinctUntilChanged(), startWith('')),
      this.categoryControl.valueChanges.pipe(startWith(null)),
    ])
      .pipe(
        switchMap(([search, category]) => {
          this.pageIndex = 0;
          this.loading = true;
          this.loadError = false;
          return this.knowledgeService.getAll(
            this.pageIndex + 1,
            this.pageSize,
            search ?? undefined,
            category ?? undefined,
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (res) => {
          this.records = res.records;
          this.total = res.totalCount;
          this.totalPages = res.totalPages;
          this.hasNextPage = res.hasNextPage;
          this.hasPreviousPage = res.hasPreviousPage;
          this.hasAiProcessing = res.records.some(r => !r.summary);
          this.loading = false;
        },
        error: () => {
          this.records = [];
          this.total = 0;
          this.totalPages = 0;
          this.hasNextPage = false;
          this.hasPreviousPage = false;
          this.hasAiProcessing = false;
          this.loading = false;
          this.loadError = true;
        },
      });

    this.setupAutoRefresh();
  }

  private setupAutoRefresh(): void {
    interval(15000)
      .pipe(
        switchMap(() => this.knowledgeService.getAll(1, 1)),
        map(res => res.records.some(r => !r.summary)),
        filter(hasPending => hasPending),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe(() => this.refresh());
  }

  refresh(): void {
    this.loading = true;
    this.loadError = false;

    this.knowledgeService
      .getAll(
        this.pageIndex + 1,
        this.pageSize,
        this.searchControl.value ?? undefined,
        this.categoryControl.value ?? undefined,
      )
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.records = res.records;
          this.total = res.totalCount;
          this.totalPages = res.totalPages;
          this.hasNextPage = res.hasNextPage;
          this.hasPreviousPage = res.hasPreviousPage;
          this.hasAiProcessing = res.records.some(r => !r.summary);
          this.loading = false;
        },
        error: () => {
          this.records = [];
          this.total = 0;
          this.totalPages = 0;
          this.hasNextPage = false;
          this.hasPreviousPage = false;
          this.hasAiProcessing = false;
          this.loading = false;
          this.loadError = true;
        },
      });
  }

  openCreateDialog(): void {
    this.dialog
      .open(CreateDialogComponent, { width: '520px' })
      .afterClosed()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((result) => {
        if (result) this.refresh();
      });
  }

  deleteRecord(id: number): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      width: '400px',
      data: {
        title: 'Confirmar eliminación',
        message: '¿Eliminar este registro permanentemente?',
      },
    });

    dialogRef.afterClosed().pipe(takeUntilDestroyed(this.destroyRef)).subscribe(result => {
      if (!result) return;

      this.deletingId = id;
      this.knowledgeService
        .delete(id)
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: () => {
            this.deletingId = null;
            this.refresh();
          },
          error: () => {
            this.deletingId = null;
          },
        });
    });
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.refresh();
  }
}
