import { Routes } from '@angular/router';
import { GradingComponent } from './features/grading/grading.component';
import { StudentsComponent } from './features/students/students.component';

export const routes: Routes = [
  { path: '', redirectTo: 'students', pathMatch: 'full' },
  { path: 'students', component: StudentsComponent },
  { path: 'grading', component: GradingComponent },
  { path: '**', redirectTo: 'students' }
];
