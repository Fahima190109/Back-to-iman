import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';

// [Angular শুরু: ধাপ ৩/৭] পরিচয়পত্র
// কেন: Angular-কে জানাতে হয় App কোথায় বসবে, কী দেখাবে আর দেখতে কেমন হবে।
//   selector    = কোথায় বসবে (index.html-এর <app-root> জায়গায়)
//   templateUrl = কী দেখাবে
//   styleUrl    = দেখতে কেমন হবে
// আগের ধাপ: main.ts, পরের ধাপ: app.html
@Component({
  imports: [RouterLink, RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {}
