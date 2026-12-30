import { Routes } from '@angular/router';
import { Home } from './home/home';
import { SubmitStory } from './submit-story/submit-story';

// [গল্পের তালিকা: ধাপ ৫/৫] কোন ঠিকানায় কোন পেজ
// কেন: Angular-কে বলতে হয় সাইট খুললে কোন পেজ বসবে। পেজটা বসে app.html-এর <router-outlet />-এ।
// path: '' মানে ঠিকানার পরে কিছু লেখা নেই, অর্থাৎ localhost:4200
// আগের ধাপ: home/home.css, এটাই শেষ। পরীক্ষা আছে home/home.spec.ts-এ।
//
// [গল্প জমা: ধাপ ৫/৬] নতুন ঠিকানা: localhost:4200/submit
// কেন: একই <router-outlet />-এ ঠিকানা অনুযায়ী আলাদা পেজ বসে।
// আগের ধাপ: submit-story/submit-story.css, পরের ধাপ: app.html
export const routes: Routes = [
  { path: '', component: Home },
  { path: 'submit', component: SubmitStory },
];
