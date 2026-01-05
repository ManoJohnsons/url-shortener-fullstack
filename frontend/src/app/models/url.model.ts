export interface ShortenRequest {
    url: string;
}

export interface ShortenResponse {
    shortUrl: string;
}

export interface UrlStats {
    shortCode: string;
    totalClicks: number;
}