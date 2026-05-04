import { Routes } from '@angular/router';
import { MovieDetailsComponent } from './movie-details/movie-details';
import { MoviesListComponent } from './movies-list/movies-list';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'movies' },
  { path: 'movies', component: MoviesListComponent },
  { path: 'movies/:id', component: MovieDetailsComponent }
];
