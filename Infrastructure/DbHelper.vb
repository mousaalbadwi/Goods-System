Imports System.Data.SqlClient
Imports System.Configuration
Namespace Infrastructure.Data

    Public Class DbHelper
        Private Shared ReadOnly connectionString As String = System.Configuration.ConfigurationManager.ConnectionStrings("mousaDB").ConnectionString

        Public Shared Function GetConnection() As SqlConnection
            Return New SqlConnection(connectionString)
        End Function

    End Class

End Namespace
