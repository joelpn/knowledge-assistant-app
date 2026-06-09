export interface KnowledgeRecord {
  id: number;
  title: string;
  content: string;
  summary: string | null;
  category: string | null;
  recommendations: string | null;
  createdAt: string;
  updatedAt: string;
}

export interface KnowledgeResponse {
  records: KnowledgeRecord[];
  totalCount: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface CreateKnowledgeRecord {
  title: string;
  content: string;
}

export interface AiQuery {
  question: string;
}

export interface AiAnswer {
  answer: string;
}
