import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { GradingPage, GradingRow, SaveGrade } from '../models/grade.model';

@Injectable({ providedIn: 'root' })
export class GradeService {
  private readonly baseUrl = `${environment.apiUrl}/grades`;

  constructor(private http: HttpClient) {}

  getBySubject(subjectId: number): Observable<GradingPage> {
    return this.http.get<GradingPage>(`${this.baseUrl}/subject/${subjectId}`);
  }

  save(grade: SaveGrade): Observable<GradingRow> {
    return this.http.put<GradingRow>(this.baseUrl, grade);
  }
}
