import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { KnowledgeService } from './knowledge.service';
import { environment } from '../../environments/environment';

describe('KnowledgeService', () => {
  let service: KnowledgeService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        KnowledgeService,
      ],
    });
    service = TestBed.inject(KnowledgeService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('getAll should send GET with pagination params', () => {
    service.getAll(1, 10).subscribe();
    const req = httpMock.expectOne(`${environment.apiBaseUrl}?pageNumber=1&pageSize=10`);
    expect(req.request.method).toBe('GET');
    req.flush({ records: [], totalCount: 0, totalPages: 0, hasNextPage: false, hasPreviousPage: false });
  });

  it('getAll should include search and category when provided', () => {
    service.getAll(1, 10, 'angular', 'Técnica').subscribe();
    const encodedCategory = encodeURIComponent('Técnica');
    const req = httpMock.expectOne(
      `${environment.apiBaseUrl}?pageNumber=1&pageSize=10&search=angular&category=${encodedCategory}`,
    );
    expect(req.request.method).toBe('GET');
    req.flush({ records: [], totalCount: 0, totalPages: 0, hasNextPage: false, hasPreviousPage: false });
  });

  it('getById should send GET with id', () => {
    service.getById(42).subscribe();
    const req = httpMock.expectOne(`${environment.apiBaseUrl}/42`);
    expect(req.request.method).toBe('GET');
    req.flush({ id: 42, title: 'Test' });
  });

  it('create should send POST with payload', () => {
    service.create({ title: 'New', content: 'Content' }).subscribe();
    const req = httpMock.expectOne(environment.apiBaseUrl);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ title: 'New', content: 'Content' });
    req.flush({ id: 1, title: 'New', content: 'Content' });
  });

  it('update should send PUT with payload', () => {
    service.update(1, { title: 'Updated', content: 'Updated Content' }).subscribe();
    const req = httpMock.expectOne(`${environment.apiBaseUrl}/1`);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual({ title: 'Updated', content: 'Updated Content' });
    req.flush({ id: 1, title: 'Updated', content: 'Updated Content' });
  });

  it('delete should send DELETE', () => {
    service.delete(1).subscribe();
    const req = httpMock.expectOne(`${environment.apiBaseUrl}/1`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });

  it('answerQuestion should send POST to answer endpoint', () => {
    service.answerQuestion(1, 'What?').subscribe();
    const req = httpMock.expectOne(`${environment.apiBaseUrl}/1/answer`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ question: 'What?' });
    req.flush({ answer: 'Response' });
  });
});
