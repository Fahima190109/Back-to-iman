import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { SubmitStory } from './submit-story';

// [গল্প জমা: পরীক্ষা] ভুল থাকলে আটকায়, ঠিক থাকলে পাঠায়, না গেলে লেখা রেখে দেয়
// আসল ব্যাকএন্ড লাগে না, backend নামের নকল একজন উত্তর দেয়।
describe('SubmitStory', () => {
  const storiesUrl = 'http://localhost:5255/api/stories';
  const categoriesUrl = 'http://localhost:5255/api/categories';
  const longStory = 'ক'.repeat(50);
  let backend: HttpTestingController;
  let fixture: ComponentFixture<SubmitStory>;
  let page: HTMLElement;

  beforeEach(async () => {
    TestBed.configureTestingModule({ providers: [provideRouter([]), provideHttpClientTesting()] });
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(SubmitStory);
    page = fixture.nativeElement;
    await fixture.whenStable();
  });

  // মানুষের মতো ঘরে লেখা
  const write = (id: string, value: string) => {
    const box = page.querySelector<HTMLInputElement>(`#${id}`)!;
    box.value = value;
    box.dispatchEvent(new Event(id === 'categoryId' ? 'change' : 'input'));
  };
  const fillForm = async (content = longStory) => {
    backend.expectOne(categoriesUrl).flush([{ id: 'c1', name: 'তওবা' }]);
    await fixture.whenStable();
    write('authorName', ' রহিম ');
    write('title', 'ফেরার গল্প');
    write('categoryId', 'c1');
    write('content', content);
  };
  const pressSubmit = async () => {
    page.querySelector<HTMLButtonElement>('button')!.click();
    await fixture.whenStable();
  };

  it('does not send an empty form and shows what is missing', async () => {
    expect(page.textContent).not.toContain('শিরোনাম লিখুন');
    await pressSubmit();
    backend.expectNone(storiesUrl);
    for (const message of ['নাম লিখুন', 'শিরোনাম লিখুন', 'একটি ক্যাটাগরি', 'অন্তত ৫০']) {
      expect(page.textContent).toContain(message);
    }
  });

  it('does not count spaces towards the 50 letters', async () => {
    await fillForm('ক' + ' '.repeat(60));
    await pressSubmit();
    backend.expectNone(storiesUrl);
    expect(page.textContent).toContain('অন্তত ৫০');
  });

  it('sends the story once and says it is waiting for approval', async () => {
    await fillForm();
    await pressSubmit();
    await pressSubmit();
    const request = backend.expectOne(storiesUrl);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({
      authorName: 'রহিম',
      title: 'ফেরার গল্প',
      categoryId: 'c1',
      content: longStory,
    });
    request.flush({});
    await fixture.whenStable();
    expect(page.textContent).toContain('অনুমোদনের অপেক্ষায়');
    expect(page.querySelector('form')).toBeNull();
  });

  it('keeps the writing when sending fails, so it can be sent again', async () => {
    await fillForm();
    await pressSubmit();
    backend.expectOne(storiesUrl).error(new ProgressEvent('error'));
    await fixture.whenStable();
    expect(page.textContent).toContain('গল্পটি জমা হয়নি');
    expect(page.querySelector<HTMLTextAreaElement>('#content')!.value).toBe(longStory);
    await pressSubmit();
    backend.expectOne(storiesUrl);
  });

  it('says so when categories cannot be loaded', async () => {
    backend.expectOne(categoriesUrl).error(new ProgressEvent('error'));
    await fixture.whenStable();
    expect(page.textContent).toContain('ক্যাটাগরি আনা যায়নি');
  });
});
