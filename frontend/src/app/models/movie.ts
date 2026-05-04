export interface Movie {
  id?: string;
  title: string;
  year: number;
  genre: string;
  director: string;
  description: string;
  posterUrl?: string | null;
}

export interface PagedMovies {
  items: Movie[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}
