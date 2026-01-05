import { Injectable, signal } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class ToastService {
  msg = signal('');
  type = signal<'success' | 'error'>('success');
  isVisible = signal(false);

  show(message: string, type: 'success' | 'error' = 'success') {
    this.msg.set(message);
    this.type.set(type);
    this.isVisible.set(true);

    setTimeout(() => {
      this.isVisible.set(false);
    }, 3000);
  }
}
