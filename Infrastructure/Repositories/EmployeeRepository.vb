Imports System.Data.SqlClient
Imports Domain.Domain.Entities
Imports Domain.Domain.Interfaces
Imports Infrastructure.Data
Imports System.Configuration

Imports Infrastructure.Infrastructure.Data

Namespace Infrastructure.Repositories

    Public Class EmployeeRepository
        Implements IEmployeeRepository
        Private ReadOnly connectionString As String = ConfigurationManager.ConnectionStrings("mousaDB").ConnectionString

        Public Sub Add(emp As Employee) Implements IEmployeeRepository.Add
            Using conn = DbHelper.GetConnection()
                conn.Open()
                Dim cmd = New SqlCommand("INSERT INTO Employees (FirstName, LastName, Email, IsActive, DepartmentId) VALUES (@FirstName, @LastName, @Email, @IsActive, @DepartmentId)", conn)
                cmd.Parameters.AddWithValue("@FirstName", emp.FirstName)
                cmd.Parameters.AddWithValue("@LastName", emp.LastName)
                cmd.Parameters.AddWithValue("@Email", emp.Email)
                cmd.Parameters.AddWithValue("@IsActive", emp.IsActive)
                cmd.Parameters.AddWithValue("@DepartmentId", emp.DepartmentId)
                cmd.ExecuteNonQuery()
            End Using
        End Sub

        Public Sub Delete(id As Integer) Implements IEmployeeRepository.Delete
            Using conn = DbHelper.GetConnection()
                conn.Open()
                Dim cmd = New SqlCommand("DELETE FROM Employees WHERE EmployeeId = @id", conn)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()
            End Using
        End Sub

        Public Function GetAll() As IEnumerable(Of Employee) Implements IEmployeeRepository.GetAll
            Dim list As New List(Of Employee)
            Using conn = DbHelper.GetConnection()
                conn.Open()
                Dim cmd = New SqlCommand("
    SELECT e.EmployeeId, e.FirstName, e.LastName, e.Email, e.IsActive, e.DepartmentId, d.DepartmentName AS DepartmentName
    FROM Employees e
    LEFT JOIN Departments d ON e.DepartmentId = d.DepartmentId", conn)


                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        list.Add(New Employee With {
     .EmployeeId = reader("EmployeeId"),
     .FirstName = reader("FirstName").ToString(),
     .LastName = reader("LastName").ToString(),
     .Email = reader("Email").ToString(),
     .IsActive = Convert.ToBoolean(reader("IsActive")),
     .DepartmentId = If(IsDBNull(reader("DepartmentId")), Nothing, Convert.ToInt32(reader("DepartmentId"))),
     .DepartmentName = reader("DepartmentName").ToString()
 })

                    End While
                End Using
            End Using
            Return list
        End Function

        Public Function GetById(id As Integer) As Employee Implements IEmployeeRepository.GetById
            Using conn = DbHelper.GetConnection()
                conn.Open()
                Dim cmd = New SqlCommand("SELECT * FROM Employees WHERE EmployeeId = @id", conn)
                cmd.Parameters.AddWithValue("@id", id)
                Using reader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Return New Employee With {
                            .EmployeeId = reader("EmployeeId"),
                            .FirstName = reader("FirstName").ToString(),
                            .LastName = reader("LastName").ToString(),
                            .Email = reader("Email").ToString(),
                            .IsActive = Convert.ToBoolean(reader("IsActive")),
                            .DepartmentId = If(IsDBNull(reader("DepartmentId")), Nothing, Convert.ToInt32(reader("DepartmentId")))
                        }
                    End If
                End Using
            End Using
            Return Nothing
        End Function

        Public Sub Update(emp As Employee) Implements IEmployeeRepository.Update
            Using conn = DbHelper.GetConnection()
                conn.Open()
                Dim cmd = New SqlCommand("UPDATE Employees SET FirstName = @FirstName, LastName = @LastName, Email = @Email, IsActive = @IsActive, DepartmentId = @DepartmentId WHERE EmployeeId = @EmployeeId", conn)
                cmd.Parameters.AddWithValue("@EmployeeId", emp.EmployeeId)
                cmd.Parameters.AddWithValue("@FirstName", emp.FirstName)
                cmd.Parameters.AddWithValue("@LastName", emp.LastName)
                cmd.Parameters.AddWithValue("@Email", emp.Email)
                cmd.Parameters.AddWithValue("@IsActive", emp.IsActive)
                cmd.Parameters.AddWithValue("@DepartmentId", emp.DepartmentId)
                cmd.ExecuteNonQuery()
            End Using
        End Sub

    End Class

End Namespace
