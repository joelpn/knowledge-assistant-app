import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { KnowledgeRecord, KnowledgeResponse } from '../models/knowledge-record.model';

@Injectable({ providedIn: 'root' })
export class KnowledgeService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.apiBaseUrl;

  getAll(
    pageNumber: number,
    pageSize: number,
    search?: string,
    category?: string,
  ): Observable<KnowledgeResponse> {
    let params = new HttpParams()
      .set('pageNumber', pageNumber)
      .set('pageSize', pageSize);

    if (search) params = params.set('search', search);
    if (category) params = params.set('category', category);

    return this.http.get<KnowledgeResponse>(this.baseUrl, { params });
  }

  getById(id: number): Observable<KnowledgeRecord> {
    return this.http.get<KnowledgeRecord>(`${this.baseUrl}/${id}`);
  }

  create(record: { title: string; content: string }): Observable<KnowledgeRecord> {
    return this.http.post<KnowledgeRecord>(this.baseUrl, record);
  }

  update(id: number, record: { title: string; content: string }): Observable<KnowledgeRecord> {
    return this.http.put<KnowledgeRecord>(`${this.baseUrl}/${id}`, record);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  answerQuestion(id: number, question: string): Observable<{ answer: string }> {
    return this.http.post<{ answer: string }>(`${this.baseUrl}/${id}/answer`, { question });
  }
}
