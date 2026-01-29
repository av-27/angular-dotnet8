import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';  
import { Observable } from 'rxjs'; 
import { Employee } from '../../Models/employee.model';
import { ResponseModel } from '../../Models/response.model';

@Injectable({
  providedIn: 'root'
})

export class EmployeeApiService {

  private apiUrl = 'https://localhost:7120/api';

  constructor(private http: HttpClient ) { }

  getEmployees(): Observable<ResponseModel<Employee[]>> {
    return this.http.get<ResponseModel<Employee[]>>(`${this.apiUrl}/employee`);
  }
  
  deleteEmployee(employeeId: number): Observable<ResponseModel<null>> {
    return this.http.delete<ResponseModel<null>>(`${this.apiUrl}/employee/${employeeId}`);
  }
  
}
