import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { catchError, Observable, throwError } from 'rxjs';
import { ShortenRequest, ShortenResponse, UrlStats } from '../models/url.model';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root',
})
export class UrlService {
  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  encurtar(url: string): Observable<ShortenResponse> {
    const body: ShortenRequest = { url };

    return this.http
      .post<ShortenResponse>(`${this.apiUrl}/encurtar`, body)
      .pipe(catchError(this.handleError));
  }

  getStats(code: string): Observable<UrlStats> {
    return this.http.get<UrlStats>(`${this.apiUrl}/stats/${code}`);
  }

  // Tratamento básico de erro
  private handleError(error: HttpErrorResponse) {
    let errorMessage = 'Ocorreu um erro desconhecido';

    if (error.status === 429) {
      errorMessage = 'Muitas requisições! Aguarde alguns segundos.';
    } else if (error.error && error.error.errors) {
      // Lida com os erros de validações
      const firstErrorKey = Object.keys(error.error.errors)[0];
      errorMessage = error.error.errors[firstErrorKey][0];
    } else if (error.error && error.error.message) {
      errorMessage = error.error.message;
    }

    return throwError(() => new Error(errorMessage));
  }
}
