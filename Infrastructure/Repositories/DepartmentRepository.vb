Imports System.Data.SqlClient
Imports Domain.Domain.Entities
Imports Domain.Domain.Interfaces
Imports System.Configuration
Imports Infrastructure.Infrastructure.Data

Namespace Infrastructure.Repositories

    Public Class DepartmentRepository
        Implements IDepartmentRepository

        Private ReadOnly connectionString As String = ConfigurationManager.ConnectionStrings("mousaDB").ConnectionString

        Public Sub Add(dept As Department) Implements IDepartmentRepository.Add
            Using conn = DbHelper.GetConnection()
                conn.Open()
                Dim cmd = New SqlCommand("INSERT INTO Departments (DepartmentName, Description) VALUES (@DepartmentName, @Description)", conn)
                cmd.Parameters.AddWithValue("@DepartmentName", dept.DepartmentName)
                cmd.Parameters.AddWithValue("@Description", dept.Description)
                cmd.ExecuteNonQuery()
            End Using
        End Sub

        Public Sub Delete(id As Integer) Implements IDepartmentRepository.Delete
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' أولاً: حدث الموظفين المرتبطين بهذا القسم
                Dim updateCmd As New SqlCommand("UPDATE Employees SET DepartmentId = NULL WHERE DepartmentId = @id", conn)
                updateCmd.Parameters.AddWithValue("@id", id)
                updateCmd.ExecuteNonQuery()

                ' ثانياً: احذف القسم
                Dim deleteCmd As New SqlCommand("DELETE FROM Departments WHERE DepartmentId = @id", conn)
                deleteCmd.Parameters.AddWithValue("@id", id)
                deleteCmd.ExecuteNonQuery()
            End Using
        End Sub


        Public Function GetAll() As IEnumerable(Of Department) Implements IDepartmentRepository.GetAll
            Dim list As New List(Of Department)
            Using conn = DbHelper.GetConnection()
                conn.Open()
                Dim cmd = New SqlCommand("SELECT * FROM Departments", conn)
                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        list.Add(New Department With {
                            .DepartmentId = reader("DepartmentId"),
                            .DepartmentName = reader("DepartmentName").ToString(),
                            .Description = reader("Description").ToString()
                        })
                    End While
                End Using
            End Using
            Return list
        End Function

        Public Function GetById(id As Integer) As Department Implements IDepartmentRepository.GetById
            Using conn = DbHelper.GetConnection()
                conn.Open()
                Dim cmd = New SqlCommand("SELECT * FROM Departments WHERE DepartmentId = @id", conn)
                cmd.Parameters.AddWithValue("@id", id)
                Using reader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Return New Department With {
                            .DepartmentId = reader("DepartmentId"),
                            .DepartmentName = reader("DepartmentName").ToString(),
                            .Description = reader("Description").ToString()
                        }
                    End If
                End Using
            End Using
            Return Nothing
        End Function

        Public Sub Update(dept As Department) Implements IDepartmentRepository.Update
            Using conn = DbHelper.GetConnection()
                conn.Open()
                Dim cmd = New SqlCommand("UPDATE Departments SET DepartmentName = @DepartmentName, Description = @Description WHERE DepartmentId = @DepartmentId", conn)
                cmd.Parameters.AddWithValue("@DepartmentId", dept.DepartmentId)
                cmd.Parameters.AddWithValue("@DepartmentName", dept.DepartmentName)
                cmd.Parameters.AddWithValue("@Description", dept.Description)
                cmd.ExecuteNonQuery()
            End Using
        End Sub

    End Class

End Namespace
