import { Component, inject, signal } from '@angular/core';
import { StoryService, StorySummary } from '../stories/story.service';

// [গল্পের তালিকা: ধাপ ২/৫] হোম পেজের মাথা
// কেন: গল্প আনতে বলা, আর এখন কী অবস্থা (আনছি, পেয়েছি, নাকি পাইনি) তা মনে রাখা।
// আগের ধাপ: stories/story.service.ts, পরের ধাপ: home.html
@Component({
  selector: 'app-home',
  styleUrl: './home.css',
  templateUrl: './home.html',
})
export class Home {
  // signal = এমন বাক্স, যার ভেতরের জিনিস বদলালে স্ক্রিনও নিজে থেকে বদলায়
  protected readonly stories = signal<StorySummary[]>([]);
  protected readonly status = signal<'loading' | 'ready' | 'error'>('loading');

  constructor() {
    // পেজ খুললেই গল্প আনতে বলি। উত্তর আসতে একটু সময় লাগে, তাই দুটো কথা বলে রাখি:
    inject(StoryService)
      .getPublished()
      .subscribe({
        // next = গল্প পেলে কী করব
        next: (page) => {
          this.stories.set(page.items);
          this.status.set('ready');
        },
        // error = না পেলে কী করব (যেমন ব্যাকএন্ড বন্ধ)
        error: () => this.status.set('error'),
      });
  }

  // "2026-12-27T..." কে "২৭ ডিসেম্বর, ২০২৬" বানায়
  protected banglaDate(date: string): string {
    return new Date(date).toLocaleDateString('bn-BD', { dateStyle: 'long' });
  }
}
