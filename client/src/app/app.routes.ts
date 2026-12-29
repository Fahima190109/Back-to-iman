import { Routes } from '@angular/router';
import { Home } from './home/home';

// [গল্পের তালিকা: ধাপ ৫/৫] কোন ঠিকানায় কোন পেজ
// কেন: Angular-কে বলতে হয় সাইট খুললে কোন পেজ বসবে। পেজটা বসে app.html-এর <router-outlet />-এ।
// path: '' মানে ঠিকানার পরে কিছু লেখা নেই, অর্থাৎ localhost:4200
// আগের ধাপ: home/home.css, এটাই শেষ। পরীক্ষা আছে home/home.spec.ts-এ।
export const routes: Routes = [{ path: '', component: Home }];
