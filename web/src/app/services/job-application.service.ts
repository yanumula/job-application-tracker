import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import {
  ApplicationStatus,
  JobApplication,
  JobApplicationRequest
} from '../models/job-application';

@Injectable({ providedIn: 'root' })
export class JobApplicationService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  getAll(status?: ApplicationStatus | '', company?: string): Observable<JobApplication[]> {
    let params = new HttpParams();

    if (status) {
      params = params.set('status', status);
    }

    if (company?.trim()) {
      params = params.set('company', company.trim());
    }

    return this.http.get<JobApplication[]>(this.apiUrl, { params });
  }

  getById(id: number): Observable<JobApplication> {
    return this.http.get<JobApplication>(`${this.apiUrl}/${id}`);
  }

  create(request: JobApplicationRequest): Observable<JobApplication> {
    return this.http.post<JobApplication>(this.apiUrl, request);
  }

  update(id: number, request: JobApplicationRequest): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
