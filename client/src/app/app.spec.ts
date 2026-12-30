import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';

// [Angular শুরু: ধাপ ৭/৭] ইউনিট টেস্ট
// কেন: পরে কোড বদলাতে গিয়ে সাইটের নামটা ভুলে মুছে গেলে এই টেস্ট ফেল করে জানিয়ে দেবে।
// এটা সাইট চালাতে লাগে না, শুধু পরীক্ষা করে। npm test লিখলে চলে।
// আগের ধাপ: styles.css, এটাই শেষ।
describe('App', () => {
  it('shows the site name', async () => {
    // হেডারে লিংক আছে, তাই Router লাগে। পেজ লাগে না, তাই তালিকা খালি।
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    const page = fixture.nativeElement as HTMLElement;
    expect(page.querySelector('h1')?.textContent).toContain('ব্যাক টু ইমান');
  });
});
