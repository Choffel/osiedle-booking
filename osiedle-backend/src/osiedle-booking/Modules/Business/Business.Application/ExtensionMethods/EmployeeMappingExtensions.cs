 using Business.Application.DTOs.EmployeeDTOs;
 using Business.Domain.Aggregates;
 using Business.Domain.Entities;

 namespace Business.Application.ExtensionMethods;

 public static class EmployeeMappingExtensions
 {
     public static EmployeeResponseDto ToResponseDto(this Employee employee)
     {
         return new EmployeeResponseDto(
             employee.Id,
             employee.BusinessId,
             employee.FirstName,
             employee.LastName,
             employee.Position,
             employee.Email
         );
     }

     public static EmployeePublicDto ToPublicDto(this Employee employee)
     {
         return new EmployeePublicDto(
             employee.Id.Value,
             employee.FirstName,
             employee.LastName,
             employee.Position
         );
     }
 }
