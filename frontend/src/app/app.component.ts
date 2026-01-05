import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { UrlStats } from './models/url.model';
import { UrlService } from './services/url.service';
import { ToastService } from './services/toast.service';

interface HistoryItem {
  shortCode: string;
  originalUrl: string;
  shortUrl: string;
  date: Date;
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss',
})
export class AppComponent implements OnInit {
  longUrl: string = '';
  shortUrl: string = '';
  isLoading: boolean = false;
  stats: UrlStats | null = null;
  history: HistoryItem[] = [];

  private urlService = inject(UrlService);
  public toastService = inject(ToastService);

  ngOnInit(): void {
    this.loadHistory();
  }

  onEncurtar() {
    if (!this.longUrl) return;

    const urlPattern = /^(http|https):\/\/[^ "]+$/;
    if (!urlPattern.test(this.longUrl)) {
      this.toastService.show('A URL deve começar com http:// ou https://', 'error');
      return;
    }

    this.isLoading = true;
    this.shortUrl = '';
    this.stats = null;

    this.urlService.encurtar(this.longUrl).subscribe({
      next: (res) => {
        this.shortUrl = res.shortUrl;
        this.addToHistory(this.longUrl, res.shortUrl);
        this.toastService.show('URL encurtada com sucesso!', 'success');
        this.isLoading = false;
        this.longUrl = ''; // Limpa o input
      },
      error: (err) => {
        this.isLoading = false;
      },
    });
  }

  copiarLink(url: string) {
    navigator.clipboard.writeText(url);
    this.toastService.show('Link copiado!', 'success');
  }

  verStats(shortUrl: string) {
    const code = shortUrl.split('/').pop() || '';

    this.urlService.getStats(code).subscribe({
      next: (res) => (this.stats = res),
      error: () => (this.isLoading = false),
    });
  }

  addToHistory(original: string, short: string) {
    const code = short.split('/').pop() || '';
    const newItem: HistoryItem = {
      originalUrl: original,
      shortUrl: short,
      shortCode: code,
      date: new Date(),
    };

    this.history = [newItem, ...this.history].slice(0, 5);
    localStorage.setItem('urlHistory', JSON.stringify(this.history));
  }

  loadHistory() {
    const saved = localStorage.getItem('urlHistory');
    if (saved) this.history = JSON.parse(saved);
  }
}
