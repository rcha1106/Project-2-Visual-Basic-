Imports System.Data.SQLite

Module modShared
    Public ReadOnly connectionString As String = "Data Source=flyme2themoon.db;Version=3;"
    Public conn As SQLiteConnection

    Public Sub OpenDatabaseConnection()
        conn = New SQLiteConnection(connectionString)
        conn.Open()
    End Sub

    Public Sub CloseDatabaseConnection()
        If conn IsNot Nothing Then
            conn.Close()
            conn.Dispose()
        End If
    End Sub
End Module