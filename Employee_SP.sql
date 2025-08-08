--EMployee table sp
-- Get All Employees
CREATE PROCEDURE sp_GetEmployees
AS
BEGIN
    SELECT e.EmployeeID, e.EmployeeName, e.DepartmentID, d.DepartmentName
    FROM Employee e
    JOIN Department d ON e.DepartmentID = d.DepartmentID;
END;

-- Add or Edit Employee
CREATE PROCEDURE sp_AddEditEmployee
    @EmployeeID INT = NULL,
    @EmployeeName NVARCHAR(100),
    @DepartmentID INT,
    @Mode NVARCHAR(10) -- 'Add' or 'Edit'
AS
BEGIN
    IF @Mode = 'Add'
    BEGIN
        INSERT INTO Employee (EmployeeName, DepartmentID)
        VALUES (@EmployeeName, @DepartmentID);
    END
    ELSE IF @Mode = 'Edit'
    BEGIN
        UPDATE Employee
        SET EmployeeName = @EmployeeName,
            DepartmentID = @DepartmentID
        WHERE EmployeeID = @EmployeeID;
    END
END;

-- Delete Employee
CREATE PROCEDURE sp_DeleteEmployee
    @EmployeeID INT
AS
BEGIN
    DELETE FROM Employee WHERE EmployeeID = @EmployeeID;
END;
