import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { RoastRequest } from '../models/roast-request';
import { RoastResponse } from '../models/roast-response';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class RoastService {
  private readonly apiUrl = `${environment.apiUrl}/api/roast`;

  constructor(private readonly http: HttpClient) {}

  roast(request: RoastRequest): Observable<RoastResponse> {
    return this.http.post<RoastResponse>(this.apiUrl, request);
  }
}
