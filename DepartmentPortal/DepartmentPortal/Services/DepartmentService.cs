using DepartmentPortal.DTOs;
using System.Data;
using System.Data.SqlClient;

namespace DepartmentPortal.Services
{
    public class DepartmentService
    {
        
        private readonly string _connectionString;

        public DepartmentService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<DepartmentResponse> GetDepartments()
        {
            List<DepartmentResponse> departments = new();

            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_GetDepartments", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                departments.Add(new DepartmentResponse
                {
                    DepartmentID = Convert.ToInt32(reader["DepartmentID"]),
                    DepartmentName = reader["DepartmentName"].ToString()
                });
            }

            return departments;
        }

        public void AddOrEditDepartment(DepartmentRequest request)
        {
            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_AddEditDepartment", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@DepartmentID", request.DepartmentID ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@DepartmentName", request.DepartmentName);
            cmd.Parameters.AddWithValue("@Mode", request.Mode);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void DeleteDepartment(int departmentId)
        {
            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_DeleteDepartment", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@DepartmentID", departmentId);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }

}

