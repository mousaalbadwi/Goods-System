Imports Domain.Domain.Entities

Namespace Domain.Interfaces

    Public Interface IEmployeeRepository
        Function GetAll() As IEnumerable(Of Employee)
        Function GetById(id As Integer) As Employee
        Sub Add(emp As Employee)
        Sub Update(emp As Employee)
        Sub Delete(id As Integer)
    End Interface

End Namespace
