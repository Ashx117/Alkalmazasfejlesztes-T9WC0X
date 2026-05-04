import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { Review } from '../models/review';

@Injectable({ providedIn: 'root' })
export class ReviewService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.reviewApiUrl;

  listByMovie(movieId: string) {
    return this.http.get<Review[]>(`${this.baseUrl}/reviews`, {
      params: { movieId }
    });
  }

  create(body: { movieId: string; rating: number; author: string; comment: string }) {
    return this.http.post<Review>(`${this.baseUrl}/reviews`, body);
  }
}
