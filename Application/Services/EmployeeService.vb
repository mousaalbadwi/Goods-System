Imports Domain.Domain.Entities
Imports Domain.Domain.Interfaces

Namespace Application.Services

    Public Class EmployeeService
        Private ReadOnly _repo As IEmployeeRepository

        Public Sub New(repo As IEmployeeRepository)
            _repo = repo
        End Sub

        Public Function GetAllEmployees() As IEnumerable(Of Employee)
            Return _repo.GetAll()
        End Function

        Public Function GetEmployeeById(id As Integer) As Employee
            Return _repo.GetById(id)
        End Function

        Public Sub AddEmployee(emp As Employee)
            _repo.Add(emp)
        End Sub

        Public Sub UpdateEmployee(emp As Employee)
            _repo.Update(emp)
        End Sub

        Public Sub DeleteEmployee(id As Integer)
            _repo.Delete(id)
        End Sub
    End Class

End Namespace
