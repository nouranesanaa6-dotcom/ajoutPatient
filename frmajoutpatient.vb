Public Class frmajoutpatient

    Private Sub frm1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lbldate.Text = Date.Today.ToLongDateString()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim p As Patients
        Dim nom As String
        Dim prenom As String
        Dim age As Integer
        If String.IsNullOrWhiteSpace(Txtnom.Text) Then
            ErrorProvider1.SetError(Txtnom, "nom invalide")

            Return

        End If
        If String.IsNullOrWhiteSpace(txtprenom.Text) Then
            ErrorProvider1.SetError(txtprenom, "nom invalide")

            Return

        End If
        age = CInt(txtage.Text)
        p.nom = Txtnom.Text
        p.prenom = txtprenom.Text
        p.age = txtage.Text
        ajouterPatient(p)
        init()
        maj_div()
    End Sub
    Private Sub init()
        txtage.ResetText()
        Txtnom.ResetText()
        txtprenom.ResetText()

    End Sub
    Private Sub maj_div()
        Dgv1.Rows.Clear()
        For Each p As Patients In listePatients
            Dgv1.Rows.Add(p.code, p.nom, p.prenom, p.age)
        Next
    End Sub

End Class
