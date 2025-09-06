Imports Domain.Domain.Entities
Imports Domain.Domain.Interfaces

Namespace Application.Services

    Public Class DepartmentService
        Private ReadOnly _repo As IDepartmentRepository

        Public Sub New(repo As IDepartmentRepository)
            _repo = repo
        End Sub

        Public Function GetAllDepartments() As IEnumerable(Of Department)
            Return _repo.GetAll()
        End Function

        Public Function GetDepartmentById(id As Integer) As Department
            Return _repo.GetById(id)
        End Function

        Public Sub AddDepartment(dept As Department)
            _repo.Add(dept)
        End Sub

        Public Sub UpdateDepartment(dept As Department)
            _repo.Update(dept)
        End Sub

        Public Sub DeleteDepartment(id As Integer)
            _repo.Delete(id)
        End Sub
    End Class

End Namespace
