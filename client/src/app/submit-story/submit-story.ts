import { Component, ElementRef, inject, signal } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidatorFn, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Category, StoryService } from '../stories/story.service';

// [গল্প জমা: ধাপ ২/৬] ফর্মের মাথা
// কেন: কোন ঘরে কী নিয়ম, আর "জমা দিন" চাপলে কী হবে, সেটা ঠিক করা।
// ব্যাকএন্ডও একই নিয়ম যাচাই করে। এখানে করলে মানুষ সাথে সাথে ভুলটা জানতে পারে।
// আগের ধাপ: stories/story.service.ts, পরের ধাপ: submit-story.html

// লেখার আগে-পরের ফাঁকা জায়গা বাদ দিয়ে কত অক্ষর, তা দেখে। শুধু স্পেস চাপলে লেখা ধরা হয় না।
function textLength(min: number, max: number): ValidatorFn {
  return (box: AbstractControl<string>) => {
    const length = box.value.trim().length;
    return length < min || length > max ? { textLength: true } : null; // null মানে ভুল নেই
  };
}

@Component({
  imports: [ReactiveFormsModule, RouterLink],
  selector: 'app-submit-story',
  styleUrl: './submit-story.css',
  templateUrl: './submit-story.html',
})
export class SubmitStory {
  private readonly storyService = inject(StoryService);
  private readonly page = inject<ElementRef<HTMLElement>>(ElementRef);

  // ফর্মের চারটা ঘর। প্রতিটায়: শুরুতে কী থাকবে (খালি), আর কী নিয়ম।
  // সংখ্যাগুলো ব্যাকএন্ডের SubmitStoryValidator-এর সাথে মেলানো (Stories.cs)।
  protected readonly form = inject(FormBuilder).nonNullable.group({
    authorName: ['', textLength(1, 100)],
    title: ['', textLength(1, 200)],
    categoryId: ['', Validators.required],
    content: ['', textLength(50, 50_000)],
  });

  protected readonly categories = signal<Category[]>([]);
  protected readonly categoriesFailed = signal(false);
  // writing = লিখছে, sending = পাঠানো হচ্ছে, sent = জমা হয়েছে, error = জমা হয়নি
  protected readonly status = signal<'writing' | 'sending' | 'sent' | 'error'>('writing');

  constructor() {
    // পেজ খুললেই ক্যাটাগরিগুলো আনি, নাহলে বাছাই করার কিছু থাকবে না
    this.storyService.getCategories().subscribe({
      next: (categories) => this.categories.set(categories),
      error: () => this.categoriesFailed.set(true),
    });
  }

  // ঘরটায় ভুল আছে কি না। touched = মানুষ ঘরটা একবার ছুঁয়েছে, তাই শুরুতেই লাল লেখা দেখায় না।
  protected hasError(name: keyof typeof this.form.controls): boolean {
    const box = this.form.controls[name];
    return box.invalid && box.touched;
  }

  protected submit(): void {
    if (this.status() === 'sending') return; // দুবার চাপলেও একবারই যাবে

    if (this.form.invalid) {
      // সব ভুল দেখাও, আর প্রথম ভুল ঘরটায় নিয়ে যাও
      this.form.markAllAsTouched();
      this.page.nativeElement.querySelector<HTMLElement>('[formControlName].ng-invalid')?.focus();
      return;
    }

    const { authorName, title, categoryId, content } = this.form.getRawValue();
    this.status.set('sending');
    this.storyService
      .submit({
        authorName: authorName.trim(),
        title: title.trim(),
        categoryId,
        content: content.trim(),
      })
      .subscribe({
        next: () => this.status.set('sent'),
        // লেখা ফর্মেই থাকে, তাই মানুষ আবার চেষ্টা করতে পারে
        error: () => this.status.set('error'),
      });
  }
}
