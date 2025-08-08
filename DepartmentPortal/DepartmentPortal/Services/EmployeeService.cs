using DepartmentPortal.DTOs;
using System.Data.SqlClient;
using System.Data;

namespace DepartmentPortal.Services
{
    public class EmployeeService
    {
       
        private readonly string _connectionString;

        public EmployeeService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<EmployeeResponse> GetEmployees()
        {
            List<EmployeeResponse> employees = new();

            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_GetEmployees", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                employees.Add(new EmployeeResponse
                {
                    EmployeeID = Convert.ToInt32(reader["EmployeeID"]),
                    EmployeeName = reader["EmployeeName"].ToString(),
                    DepartmentID = Convert.ToInt32(reader["DepartmentID"]),
                    DepartmentName = reader["DepartmentName"].ToString()
                });
            }

            return employees;
        }

        public void AddOrEditEmployee(EmployeeRequest request)
        {
            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_AddEditEmployee", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@EmployeeID", request.EmployeeID ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@EmployeeName", request.EmployeeName);
            cmd.Parameters.AddWithValue("@DepartmentID", request.DepartmentID);
            cmd.Parameters.AddWithValue("@Mode", request.Mode);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void DeleteEmployee(int employeeId)
        {
            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_DeleteEmployee", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }

}

