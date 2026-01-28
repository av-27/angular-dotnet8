import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';  
import { Observable } from 'rxjs'; 

@Injectable({
  providedIn: 'root'
})

export class EmployeeApiService {

  private apiUrl = 'https://localhost:7120/api';

  constructor(private http: HttpClient ) { }

  getEmployees(): Observable<any> {
    return this.http.get(`${this.apiUrl}/employee`);
  }
  
}
