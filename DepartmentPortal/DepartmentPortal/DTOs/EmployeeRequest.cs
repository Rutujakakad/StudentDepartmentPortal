namespace DepartmentPortal.DTOs
{
    public class EmployeeRequest
    {
        public int? EmployeeID { get; set; } // Nullable for Add
        public string EmployeeName { get; set; }
        public int DepartmentID { get; set; }
        public string Mode { get; set; } // "Add" or "Edit"
    }
}
