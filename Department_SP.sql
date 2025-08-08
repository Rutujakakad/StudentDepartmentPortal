--Sp for department
-- Get All Departments
CREATE PROCEDURE sp_GetDepartments
AS
BEGIN
    SELECT * FROM Department;
END;

-- Add or Edit Department
CREATE PROCEDURE sp_AddEditDepartment
    @DepartmentID INT = NULL,
    @DepartmentName NVARCHAR(100),
    @Mode NVARCHAR(10) -- 'Add' or 'Edit'
AS
BEGIN
    IF @Mode = 'Add'
    BEGIN
        INSERT INTO Department (DepartmentName)
        VALUES (@DepartmentName);
    END
    ELSE IF @Mode = 'Edit'
    BEGIN
        UPDATE Department
        SET DepartmentName = @DepartmentName
        WHERE DepartmentID = @DepartmentID;
    END
END;

-- Delete Department
CREATE PROCEDURE sp_DeleteDepartment
    @DepartmentID INT
AS
BEGIN
    DELETE FROM Department WHERE DepartmentID = @DepartmentID;
END;
