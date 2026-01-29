import { Component, OnInit } from '@angular/core';
import { EmployeeApiService } from '../services/employes/employee-api.service';
import { NgFor } from '@angular/common';
import { Employee } from '../Models/employee.model';


@Component({
  selector: 'app-employee',
  standalone: true,
  imports: [NgFor],
  templateUrl: './employee.component.html',
  styleUrl: './employee.component.css'
})
export class EmployeeComponent implements OnInit{

employees?: Employee[]; 
employeeToEdit?: Employee;  

constructor(private employeeService: EmployeeApiService){}
 
ngOnInit(): void {
  this.employeeService.getEmployees().subscribe({
    next: (response) => {
      this.employees = response.data; 
    }, 

    error: (error) => {
      console.log('Error while fetching employees' + error);
    }

  }); 
}

editEmployee(employeeToEdit:Employee){
  console.log("Editing employee: ", employeeToEdit); 
}

deleteEmployee(employeeToDelete:Employee){ 
  this.employeeService.deleteEmployee(employeeToDelete.id);
}

}
