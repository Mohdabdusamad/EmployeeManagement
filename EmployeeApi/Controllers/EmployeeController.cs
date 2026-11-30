using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private static readonly List<Employee> employees = new ()
        {
            new Employee
            {
                Id = 1,
                Name = "Abdus",
                Department = "CSE",
                Designation = "Student",
                Salary =100000000
            },

            new Employee
            {
                Id = 2,
                Name = "Yusha",
                Department = "IT",
                Designation = "Student",
                Salary =1000000
            },

            new Employee
            {
                Id = 3,
                Name = "Kaif",
                Department = "ECE",
                Designation = "Student",
                Salary =100000
            }
        };
        [HttpGet]
        public ActionResult<List<Employee>> GetEmployees()
        {
            return Ok(employees);
        }

        [HttpGet("id")]
        public ActionResult<List<Employee>> GetEmployees(int id)
        {
            var employee = employees.FirstOrDefault(t => t.Id == id);
            if(employee == null)
            {
                return NotFound("Employee not Found");
            }
            return Ok(employee);
        }
    }
}