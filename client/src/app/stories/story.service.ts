import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

// [গল্পের তালিকা: ধাপ ১/৫] ব্যাকএন্ড থেকে গল্প আনা
// কেন: গল্প থাকে ব্যাকএন্ডে (রান্নাঘরে), পেজ থাকে ব্রাউজারে (হলঘরে)। কাউকে গিয়ে আনতে হয়।
// কেন আলাদা ফাইল: পরে অন্য পেজেরও গল্প লাগবে, তখন এই কোড আবার লিখতে হবে না।
// পরের ধাপ: home/home.ts

// ব্যাকএন্ডের ঠিকানা। সাইট হোস্টিংয়ে তোলার সময় এটা বদলাতে হবে।
const API_URL = 'http://localhost:5255/api';

// একটা গল্পে কী কী থাকে। নামগুলো ব্যাকএন্ডের StorySummaryDto-র সাথে মেলে (Stories.cs)।
// "| null" মানে ঘরটা ফাঁকাও থাকতে পারে। যেগুলো এখনো লাগে না, সেগুলো লিখিনি।
export interface StorySummary {
  id: string;
  title: string;
  summary: string | null;
  authorName: string;
  categoryName: string;
  publishedAt: string | null;
}

// ব্যাকএন্ড গল্পগুলো একটা প্যাকেটে পাঠায়, গল্প থাকে items-এর ভেতরে।
export interface StoryPage {
  items: StorySummary[];
}

// [গল্প জমা: ধাপ ১/৬] ব্যাকএন্ডে গল্প পাঠানো
// কেন এই ফাইলে: গল্প নিয়ে ব্যাকএন্ডের সাথে সব কথা এখান দিয়েই হয়। আগে শুধু আনত, এখন পাঠাতেও পারে।
// পরের ধাপ: submit-story/submit-story.ts

// ফর্মের তালিকায় দেখানোর জন্য ক্যাটাগরির নাম আর আইডি
export interface Category {
  id: string;
  name: string;
}

// জমা দিতে ব্যাকএন্ডের যা যা লাগে (Stories.cs-এর SubmitStoryRequest)
export interface NewStory {
  authorName: string;
  title: string;
  categoryId: string;
  content: string;
}

@Injectable({ providedIn: 'root' })
export class StoryService {
  // HttpClient = Angular-এর তৈরি জিনিস, যা অন্য ঠিকানা থেকে তথ্য আনতে পারে
  private readonly http = inject(HttpClient);

  // সবচেয়ে নতুন ১০টি প্রকাশিত গল্প। কোনগুলো প্রকাশিত, সেটা ব্যাকএন্ড ঠিক করে, আমরা না।
  getPublished(): Observable<StoryPage> {
    return this.http.get<StoryPage>(`${API_URL}/stories`);
  }

  // [গল্প জমা] ফর্মে কোন কোন ক্যাটাগরি দেখাব
  getCategories(): Observable<Category[]> {
    return this.http.get<Category[]>(`${API_URL}/categories`);
  }

  // [গল্প জমা] get = আনা, post = পাঠানো। এটা StoriesController.cs-এর Submit-এ যায় ("রহিমের গল্প" ধাপ ১)।
  submit(story: NewStory): Observable<unknown> {
    return this.http.post(`${API_URL}/stories`, story);
  }
}
