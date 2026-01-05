import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { ToastService } from '../services/toast.service';
import { catchError, throwError } from 'rxjs';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const toastService = inject(ToastService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      let errorMessage = 'Ocorreu um erro inesperado.';

      if (error.status === 429) {
        errorMessage = 'Muitas requisições! Aguarde um pouco.';
      } else if (error.status === 0) {
        errorMessage = 'Falha na conexão com o servidor.';
      } else if (error.error?.errors) {
        // Erros de validação do .NET (FluentValidation)
        const firstKey = Object.keys(error.error.errors)[0];
        errorMessage = error.error.errors[firstKey][0];
      } else if (error.error?.message) {
        errorMessage = error.error.message;
      }

      toastService.show(errorMessage, 'error');

      return throwError(() => error);
    })
  );
};
