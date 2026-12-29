import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Home } from './home';

// [গল্পের তালিকা: পরীক্ষা] হোম পেজ চার অবস্থায় ঠিক জিনিস দেখায় কি না
// এখানে আসল ব্যাকএন্ড লাগে না। backend নামের নকল একজন আমাদের কথামতো উত্তর দেয়।
describe('Home', () => {
  let backend: HttpTestingController;
  let fixture: ComponentFixture<Home>;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideHttpClientTesting()] });
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(Home);
  });

  const request = () => backend.expectOne('http://localhost:5255/api/stories');
  const pageText = async () => {
    await fixture.whenStable();
    return (fixture.nativeElement as HTMLElement).textContent;
  };

  it('shows a loading message while waiting', async () => {
    request();
    expect(await pageText()).toContain('গল্প আনা হচ্ছে');
  });

  it('shows one card per story', async () => {
    const story = {
      title: 'ফেরার গল্প',
      summary: 'ছোট সারাংশ',
      authorName: 'রহিম',
      categoryName: 'তওবা',
      publishedAt: '2026-12-27T06:00:00Z',
    };
    const noExtras = { ...story, id: '2', title: 'দ্বিতীয়', summary: null, publishedAt: null };
    request().flush({ items: [{ ...story, id: '1' }, noExtras] });

    const text = await pageText();
    expect(fixture.nativeElement.querySelectorAll('article').length).toBe(2);
    for (const part of ['ফেরার গল্প', 'ছোট সারাংশ', 'রহিম', 'তওবা', '২৭ ডিসেম্বর', 'দ্বিতীয়']) {
      expect(text).toContain(part);
    }
  });

  it('says so when there are no stories', async () => {
    request().flush({ items: [] });
    expect(await pageText()).toContain('এখনো কোনো গল্প প্রকাশ হয়নি');
  });

  it('shows a message when the backend is down', async () => {
    request().error(new ProgressEvent('error'));
    expect(await pageText()).toContain('গল্পগুলো আনা যায়নি');
  });
});
