import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Lookup } from '../models/lookup.model';

@Injectable({ providedIn: 'root' })
export class LookupService {
  private readonly baseUrl = `${environment.apiUrl}/lookups`;

  constructor(private http: HttpClient) {}

  getAcademicYears(): Observable<Lookup[]> {
    return this.http.get<Lookup[]>(`${this.baseUrl}/academic-years`);
  }

  getSubjects(): Observable<Lookup[]> {
    return this.http.get<Lookup[]>(`${this.baseUrl}/subjects`);
  }
}
