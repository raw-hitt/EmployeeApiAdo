using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using EmployeeApiAdo.Models;

namespace EmployeeApiAdo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public EmployeesController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        private SqlConnection GetConnection()
        {
            return new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        }

        // GET: api/employees
        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            List<Employee> employees = new();
            using (SqlConnection conn = GetConnection())
            {
                string query = "SELECT * FROM Employees";
                SqlCommand cmd = new(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    employees.Add(new Employee
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Department = reader["Department"].ToString(),
                        Email = reader["Email"].ToString(),
                        Salary = Convert.ToDecimal(reader["Salary"]),
                        DateOfJoining = Convert.ToDateTime(reader["DateOfJoining"])
                    });
                }
                conn.Close();
            }
            return Ok(employees);
        }

        // GET: api/employees/5
        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            Employee? employee = null;
            using (SqlConnection conn = GetConnection())
            {
                string query = "SELECT * FROM Employees WHERE Id = @Id";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    employee = new Employee
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Department = reader["Department"].ToString(),
                        Email = reader["Email"].ToString(),
                        Salary = Convert.ToDecimal(reader["Salary"]),
                        DateOfJoining = Convert.ToDateTime(reader["DateOfJoining"])
                    };
                }
                conn.Close();
            }

            if (employee == null)
                return NotFound();

            return Ok(employee);
        }

        // POST: api/employees
        [HttpPost]
        public IActionResult AddEmployee([FromBody] Employee employee)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = @"INSERT INTO Employees (Name, Department, Email, Salary, DateOfJoining)
                                 VALUES (@Name, @Department, @Email, @Salary, @DateOfJoining)";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@Name", employee.Name);
                cmd.Parameters.AddWithValue("@Department", employee.Department);
                cmd.Parameters.AddWithValue("@Email", employee.Email);
                cmd.Parameters.AddWithValue("@Salary", employee.Salary);
                cmd.Parameters.AddWithValue("@DateOfJoining", employee.DateOfJoining);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            return Ok("Employee added successfully.");
        }

        // PUT: api/employees/5
        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, [FromBody] Employee employee)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = @"UPDATE Employees SET 
                                 Name=@Name, Department=@Department, Email=@Email, 
                                 Salary=@Salary, DateOfJoining=@DateOfJoining WHERE Id=@Id";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Name", employee.Name);
                cmd.Parameters.AddWithValue("@Department", employee.Department);
                cmd.Parameters.AddWithValue("@Email", employee.Email);
                cmd.Parameters.AddWithValue("@Salary", employee.Salary);
                cmd.Parameters.AddWithValue("@DateOfJoining", employee.DateOfJoining);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                conn.Close();

                if (rows == 0)
                    return NotFound("Employee not found.");
            }

            return Ok("Employee updated successfully.");
        }

        // DELETE: api/employees/5
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = "DELETE FROM Employees WHERE Id=@Id";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                conn.Close();

                if (rows == 0)
                    return NotFound("Employee not found.");
            }

            return Ok("Employee deleted successfully.");
        }
    }
}
