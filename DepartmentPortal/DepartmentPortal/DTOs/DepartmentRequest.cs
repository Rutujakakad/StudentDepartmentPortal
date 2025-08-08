namespace DepartmentPortal.DTOs
{
    public class DepartmentRequest
    {
        public int? DepartmentID { get; set; } // Nullable for Add
        public string DepartmentName { get; set; }
        public string Mode { get; set; } // "Add" or "Edit"
    }
}
