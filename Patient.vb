Module Patient
    Public Structure Patients
        Dim code As Integer
        Dim nom As String
        Dim prenom As String
        Dim age As Integer
    End Structure
    Private nb As Integer = 0
    Public listePatients As New List(Of Patients)
    Public Sub ajouterPatient(p As Patients)
        p.code = nb
        nb = nb + 1
        listePatients.Add(p)
    End Sub


End Module
