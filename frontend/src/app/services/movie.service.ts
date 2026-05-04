import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { Movie, PagedMovies } from '../models/movie';

@Injectable({ providedIn: 'root' })
export class MovieService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.movieApiUrl;

  list(page: number, pageSize: number, q?: string) {
    let params = new HttpParams().set('page', String(page)).set('pageSize', String(pageSize));
    if (q?.trim()) params = params.set('q', q.trim());
    return this.http.get<PagedMovies>(`${this.baseUrl}/movies`, { params });
  }

  getById(id: string) {
    return this.http.get<Movie>(`${this.baseUrl}/movies/${encodeURIComponent(id)}`);
  }
}
