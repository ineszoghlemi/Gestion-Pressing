Imports Gestion_Pressing.Articles

Public Class pressing
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btn_ajouter.Click
        Dim article As Article
        Dim test As Boolean = False
        For Each ctrl In grVetement.Controls
            If ctrl.Checked Then
                article.vetement = ctrl.Text
                test = True
            End If
        Next
        If test = False Then
            ErrorProvider1.SetError(grVetement, "veuillez choisir un vetement!")
            Return
        End If
        test = False
        For Each ctrl In grType.Controls
            If ctrl.Checked Then
                article.typeNettoyage = ctrl.Text
                test = True
            End If
        Next
        If test = False Then
            ErrorProvider1.SetError(grType, "veuillez choisir un type!")
            Return
        End If
        Dim nb As Integer
        nb = CInt(txtnombre.Value)
        If nb = 0 Then
            ErrorProvider1.SetError(txtnombre, "veuillez donner un nombre > 0 !")
            Return
        End If
        article.nombre = nb
        article.initArticle()
        If chkDefroissage.Checked Then
            article.supplement(0) = True
        End If
        If chkantitache.Checked Then
            article.supplement(1) = True
        End If

        article.typeNettoyage = ""
        For Each ctrl In grType.Controls
            If ctrl.Checked Then
                article.typeNettoyage = ctrl.text

            End If

        Next

        ajouterArticle(article)
        'init()
        MAJ_DGV()
    End Sub
    'Private Sub init()
    'For Each ctrl In grType.Controls
    'ctrl.Checked = False
    'Next
    'For Each ctrl In grVetement.Controls
    'ctrl.Checked = False
    'Next
    'For Each ctrl In grSupp.Controls
    'ctrl.Checked = False
    'Next
    'txtnombre.ResetText()

    'End Sub
    Private Sub MAJ_DGV()
        dgvpressing.Rows.Clear()
        Dim chSupp As String = ""
        For Each i In listeArticles
            If i.supplement(0) = True Then
                chSupp = chSupp + "défroissage"
            End If
            If i.supplement(1) = True Then
                chSupp = chSupp + " " + "anti taches"
            End If
        Next
        For Each a As Article In listeArticles
            dgvpressing.Rows.Add(a.code, a.vetement, a.typeNettoyage, chSupp, a.nombre)
        Next

    End Sub

    Private Sub btn_annuler_Click(sender As Object, e As EventArgs) Handles btn_annuler.Click
        For Each ctrl In grType.Controls
            ctrl.Checked = False
        Next
        For Each ctrl In grVetement.Controls
            ctrl.Checked = False
        Next
        For Each ctrl In grSupp.Controls
            ctrl.Checked = False
        Next
        txtnombre.ResetText()

    End Sub
End Class
