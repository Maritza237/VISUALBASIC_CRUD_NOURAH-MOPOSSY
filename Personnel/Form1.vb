Imports System.Collections

Public Class ENREGISTREMENT
    Private Personnel As New ArrayList()
    Dim p As New Personne()

    Private Sub btnAnnuler_Click(sender As Object, e As EventArgs) Handles btnAnnuler.Click
        txtNom.Clear()
        txtEmail.Clear()
        cmbNat.SelectedIndex = -1
        rbtnF.Checked = False
        rbtnM.Checked = False
        mdp.Clear()
        mdpc.Clear()
    End Sub


    Private Sub btnEnvoyer_Click(sender As Object, e As EventArgs) Handles btnEnvoyer.Click
        If txtNom.Text = "" Or txtEmail.Text = "" Or cmbNat.SelectedItem = "" Or mdp.Text = "" Or mdpc.Text = "" Or rbtnF.Checked = False And rbtnM.Checked = False Then
            MsgBox("Erreur! Veuillez remplir tous les champs")
        ElseIf mdp.Text = mdpc.Text Then
            If rbtnF.Checked Then
                Dim p As New Personne()
                p.Name = txtNom.Text
                p.Female = rbtnF.Text
                p.Email = txtEmail.Text
                p.Nationality = cmbNat.SelectedItem
                p.Password = mdpc.Text
                Personnel.Add(p)
                DataGridView1.Rows.Add(p.Name, p.Female, p.Email, p.Nationality, p.Password)
                MsgBox($"Bonjour Mme/Mlle {txtNom.Text} , vous etes de nationalité {cmbNat.SelectedItem}, informations enregistrées avec succès !")
            End If
            If rbtnM.Checked Then

                p.Name = txtNom.Text
                p.Male = rbtnM.Text
                p.Email = txtEmail.Text
                p.Nationality = cmbNat.SelectedItem
                p.Password = mdpc.Text
                Personnel.Add(p)
                DataGridView1.Rows.Add(p.Name, p.Male, p.Email, p.Nationality, p.Password)
                MsgBox($"Bonjour M.{txtNom.Text} , vous etes de nationalité {cmbNat.SelectedItem}, informations enregistrées avec succès !")
            End If
        End If
        If mdp.Text <> mdpc.Text Then
            MsgBox("Erreur! Veuillez confirmer votre mot de passe")
        End If

    End Sub




    Private Sub ENREGISTREMENT_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DataGridView1.BorderStyle = BorderStyle.None

        DataGridView1.ColumnCount = 5
        DataGridView1.Columns(0).Name = "Name"
        DataGridView1.Columns(1).Name = "Gender"
        DataGridView1.Columns(2).Name = "Email"
        DataGridView1.Columns(3).Name = "Nationality"
        DataGridView1.Columns(4).Name = "Password"
        With DataGridView1
            Dim btnModifier As New DataGridViewButtonColumn()
            btnModifier.HeaderText = "Action"
            btnModifier.Text = "✏Editer"
            btnModifier.UseColumnTextForButtonValue = True
            .Columns.Add(btnModifier)
            Dim btnSupprimer As New DataGridViewButtonColumn()
            btnSupprimer.HeaderText = "Action"
            btnSupprimer.Text = "🧺Supprimer"
            btnSupprimer.UseColumnTextForButtonValue = True
            .Columns.Add(btnSupprimer)
        End With
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            txtNom.Text = row.Cells(0).Value.ToString()
            cmbNat.Text = row.Cells(1).Value.ToString()
            If row.Cells(2).Value.ToString() = "Female" Then
                rbtnF.Checked = True
            End If
            If row.Cells(2).Value.ToString() = "Male" Then
                rbtnM.Checked = True
            End If
            txtEmail.Text = row.Cells(3).Value.ToString()
                mdp.Text = row.Cells(4).Value.ToString()
            End If
    End Sub

    Private Sub btnModifier_Click(sender As Object, e As EventArgs) Handles btnModifier.Click

        If DataGridView1.CurrentRow IsNot Nothing Then
            Dim index As Integer = DataGridView1.CurrentRow.Index

            ' Met à jour la ligne dans le DataGridView
            DataGridView1.Rows(index).Cells(0).Value = txtNom.Text
            DataGridView1.Rows(index).Cells(1).Value = If(rbtnF.Checked, "Female", "Male")
            DataGridView1.Rows(index).Cells(2).Value = txtEmail.Text
            DataGridView1.Rows(index).Cells(3).Value = cmbNat.Text
            DataGridView1.Rows(index).Cells(4).Value = mdp.Text

            ' Met aussi à jour dans l’ArrayList
            Dim u As Personne = CType(Personnel(index), Personne)
            p.Name = txtNom.Text
            p.Gender = If(rbtnF.Checked, "Female", "Male")
            p.Nationality = cmbNat.Text
            p.Email = txtEmail.Text
            p.Password = mdp.Text

            MessageBox.Show("les informations ont été mis à jour")
        Else
            MessageBox.Show("Veuillez sélectionner une ligne à modifier.")
        End If
    End Sub



End Class

