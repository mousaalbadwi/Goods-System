Imports Domain.Domain.Entities

Namespace Domain.Interfaces

    Public Interface IDepartmentRepository
        Function GetAll() As IEnumerable(Of Department)
        Function GetById(id As Integer) As Department
        Sub Add(dept As Department)
        Sub Update(dept As Department)
        Sub Delete(id As Integer)
    End Interface

End Namespace
