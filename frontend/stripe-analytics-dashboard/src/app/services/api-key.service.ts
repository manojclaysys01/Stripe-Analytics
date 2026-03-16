import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ApiKeyService {
  private apiUrl = `${environment.apiUrl}/api/apikeys`;

  constructor(private http: HttpClient) { }

  getKeys(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  createKey(): Observable<any> {
    return this.http.post(this.apiUrl, {});
  }

  deleteKey(id: string): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
