// [Angular শুরু: ধাপ ২/৭] চাবি
// কেন: index.html-এ জায়গাটা খালি। কাউকে বলতে হয় "এবার Angular চালু করো, App দিয়ে শুরু করো"।
// আগের ধাপ: index.html, পরের ধাপ: app/app.ts
import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { App } from './app/app';

bootstrapApplication(App, appConfig)
  .catch((err) => console.error(err));
