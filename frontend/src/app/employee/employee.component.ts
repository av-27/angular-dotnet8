import { Component, OnInit } from '@angular/core';
import { EmployeeApiService } from '../services/employes/employee-api.service';
import { NgFor } from '@angular/common';

@Component({
  selector: 'app-employee',
  standalone: true,
  imports: [NgFor],
  templateUrl: './employee.component.html',
  styleUrl: './employee.component.css'
})
export class EmployeeComponent implements OnInit{

employees: any[] = []; 

constructor(private employeeService: EmployeeApiService){}
 
ngOnInit(): void {
  this.employeeService.getEmployees().subscribe(emp => this.employees = emp); 
}

}