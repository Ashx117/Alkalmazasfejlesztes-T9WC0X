import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Movie } from '../models/movie';
import { MovieService } from '../services/movie.service';

@Component({
  selector: 'app-movies-list',
  imports: [RouterLink, FormsModule],
  templateUrl: './movies-list.html',
  styleUrl: './movies-list.scss'
})
export class MoviesListComponent implements OnInit {
  private readonly movieService = inject(MovieService);

  readonly movies = signal<Movie[]>([]);
  readonly page = signal(1);
  readonly pageSize = signal(10);
  readonly totalPages = signal(1);
  readonly totalCount = signal(0);
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);
  searchQuery = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.movieService.list(this.page(), this.pageSize(), this.searchQuery || undefined).subscribe({
      next: (p) => {
        this.movies.set(p.items);
        this.totalPages.set(p.totalPages);
        this.totalCount.set(p.totalCount);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Nem sikerült betölteni a filmeket. Ellenőrizd, hogy a movie-service fut-e.');
        this.loading.set(false);
      }
    });
  }

  applySearch(): void {
    this.page.set(1);
    this.load();
  }

  prevPage(): void {
    if (this.page() > 1) {
      this.page.update((n) => n - 1);
      this.load();
    }
  }

  nextPage(): void {
    if (this.page() < this.totalPages()) {
      this.page.update((n) => n + 1);
      this.load();
    }
  }
}
