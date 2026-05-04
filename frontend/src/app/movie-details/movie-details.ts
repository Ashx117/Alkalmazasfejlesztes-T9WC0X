import { DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Movie } from '../models/movie';
import { Review } from '../models/review';
import { MovieService } from '../services/movie.service';
import { ReviewService } from '../services/review.service';

@Component({
  selector: 'app-movie-details',
  imports: [RouterLink, FormsModule, DatePipe],
  templateUrl: './movie-details.html',
  styleUrl: './movie-details.scss'
})
export class MovieDetailsComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly movieService = inject(MovieService);
  private readonly reviewService = inject(ReviewService);

  readonly movie = signal<Movie | null>(null);
  readonly reviews = signal<Review[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly submitError = signal<string | null>(null);
  readonly submitting = signal(false);

  author = '';
  comment = '';
  rating = 5;

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      this.error.set('Hiányzó film azonosító.');
      this.loading.set(false);
      return;
    }
    this.movieService.getById(id).subscribe({
      next: (m) => {
        this.movie.set(m);
        this.loadReviews(id);
      },
      error: () => {
        this.error.set('A film nem található vagy a szolgáltatás nem elérhető.');
        this.loading.set(false);
      }
    });
  }

  private loadReviews(movieId: string): void {
    this.reviewService.listByMovie(movieId).subscribe({
      next: (list) => {
        this.reviews.set(list);
        this.loading.set(false);
      },
      error: () => {
        this.reviews.set([]);
        this.loading.set(false);
      }
    });
  }

  submitReview(): void {
    const m = this.movie();
    if (!m?.id) return;
    if (!this.author.trim()) {
      this.submitError.set('Add meg a neved.');
      return;
    }
    this.submitting.set(true);
    this.submitError.set(null);
    this.reviewService
      .create({
        movieId: m.id,
        rating: this.rating,
        author: this.author.trim(),
        comment: this.comment.trim()
      })
      .subscribe({
        next: () => {
          this.author = '';
          this.comment = '';
          this.rating = 5;
          this.submitting.set(false);
          this.loadReviews(m.id!);
        },
        error: () => {
          this.submitError.set('Mentés sikertelen (review-service / validáció).');
          this.submitting.set(false);
        }
      });
  }
}
