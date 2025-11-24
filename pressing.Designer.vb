<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class pressing
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        grVetement = New GroupBox()
        rdChemise = New RadioButton()
        rdPantallon = New RadioButton()
        rdRobe = New RadioButton()
        grType = New GroupBox()
        rdNettoyage = New RadioButton()
        rdLavage = New RadioButton()
        rdRepassage = New RadioButton()
        grSupp = New GroupBox()
        chkantitache = New CheckBox()
        chkDefroissage = New CheckBox()
        Label1 = New Label()
        txtnombre = New NumericUpDown()
        btn_ajouter = New Button()
        btn_annuler = New Button()
        dgvpressing = New DataGridView()
        Code = New DataGridViewTextBoxColumn()
        Vetement = New DataGridViewTextBoxColumn()
        Type = New DataGridViewTextBoxColumn()
        supplement = New DataGridViewTextBoxColumn()
        Quantite = New DataGridViewTextBoxColumn()
        ErrorProvider1 = New ErrorProvider(components)
        Label2 = New Label()
        grVetement.SuspendLayout()
        grType.SuspendLayout()
        grSupp.SuspendLayout()
        CType(txtnombre, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvpressing, ComponentModel.ISupportInitialize).BeginInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' grVetement
        ' 
        grVetement.BackColor = Color.MediumPurple
        grVetement.Controls.Add(rdChemise)
        grVetement.Controls.Add(rdPantallon)
        grVetement.Controls.Add(rdRobe)
        grVetement.Font = New Font("Century Schoolbook", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        grVetement.ForeColor = SystemColors.ButtonFace
        grVetement.Location = New Point(12, 112)
        grVetement.Name = "grVetement"
        grVetement.Size = New Size(250, 178)
        grVetement.TabIndex = 0
        grVetement.TabStop = False
        grVetement.Text = "Choix vetement"
        ' 
        ' rdChemise
        ' 
        rdChemise.AutoSize = True
        rdChemise.Location = New Point(29, 122)
        rdChemise.Name = "rdChemise"
        rdChemise.Size = New Size(126, 32)
        rdChemise.TabIndex = 2
        rdChemise.TabStop = True
        rdChemise.Text = "Chemise"
        rdChemise.UseVisualStyleBackColor = True
        ' 
        ' rdPantallon
        ' 
        rdPantallon.AutoSize = True
        rdPantallon.Location = New Point(29, 77)
        rdPantallon.Name = "rdPantallon"
        rdPantallon.Size = New Size(137, 32)
        rdPantallon.TabIndex = 1
        rdPantallon.TabStop = True
        rdPantallon.Text = "Pantallon"
        rdPantallon.UseVisualStyleBackColor = True
        ' 
        ' rdRobe
        ' 
        rdRobe.AutoSize = True
        rdRobe.Location = New Point(29, 36)
        rdRobe.Name = "rdRobe"
        rdRobe.Size = New Size(87, 32)
        rdRobe.TabIndex = 0
        rdRobe.TabStop = True
        rdRobe.Text = "Robe"
        rdRobe.UseVisualStyleBackColor = True
        ' 
        ' grType
        ' 
        grType.Controls.Add(rdNettoyage)
        grType.Controls.Add(rdLavage)
        grType.Controls.Add(rdRepassage)
        grType.Font = New Font("Century Schoolbook", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        grType.ForeColor = SystemColors.ButtonFace
        grType.Location = New Point(279, 112)
        grType.Name = "grType"
        grType.Size = New Size(250, 178)
        grType.TabIndex = 1
        grType.TabStop = False
        grType.Text = "Type de Nettoyage"
        ' 
        ' rdNettoyage
        ' 
        rdNettoyage.AutoSize = True
        rdNettoyage.Location = New Point(15, 36)
        rdNettoyage.Name = "rdNettoyage"
        rdNettoyage.Size = New Size(201, 32)
        rdNettoyage.TabIndex = 3
        rdNettoyage.TabStop = True
        rdNettoyage.Text = "Nettoyage à sec"
        rdNettoyage.UseVisualStyleBackColor = True
        ' 
        ' rdLavage
        ' 
        rdLavage.AutoSize = True
        rdLavage.Location = New Point(15, 77)
        rdLavage.Name = "rdLavage"
        rdLavage.Size = New Size(102, 32)
        rdLavage.TabIndex = 4
        rdLavage.TabStop = True
        rdLavage.Text = "lavage"
        rdLavage.UseVisualStyleBackColor = True
        ' 
        ' rdRepassage
        ' 
        rdRepassage.AutoSize = True
        rdRepassage.Location = New Point(15, 122)
        rdRepassage.Name = "rdRepassage"
        rdRepassage.Size = New Size(147, 32)
        rdRepassage.TabIndex = 5
        rdRepassage.TabStop = True
        rdRepassage.Text = "Repassage"
        rdRepassage.UseVisualStyleBackColor = True
        ' 
        ' grSupp
        ' 
        grSupp.Controls.Add(chkantitache)
        grSupp.Controls.Add(chkDefroissage)
        grSupp.Font = New Font("Century Schoolbook", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        grSupp.ForeColor = Color.White
        grSupp.Location = New Point(12, 331)
        grSupp.Name = "grSupp"
        grSupp.Size = New Size(517, 87)
        grSupp.TabIndex = 1
        grSupp.TabStop = False
        grSupp.Text = "Suppléments"
        ' 
        ' chkantitache
        ' 
        chkantitache.AutoSize = True
        chkantitache.Location = New Point(282, 49)
        chkantitache.Name = "chkantitache"
        chkantitache.Size = New Size(151, 32)
        chkantitache.TabIndex = 7
        chkantitache.Text = "Anti Tache"
        chkantitache.UseVisualStyleBackColor = True
        ' 
        ' chkDefroissage
        ' 
        chkDefroissage.AutoSize = True
        chkDefroissage.Location = New Point(29, 49)
        chkDefroissage.Name = "chkDefroissage"
        chkDefroissage.Size = New Size(160, 32)
        chkDefroissage.TabIndex = 6
        chkDefroissage.Text = "Défroissage"
        chkDefroissage.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Century Schoolbook", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.GhostWhite
        Label1.Location = New Point(550, 152)
        Label1.Name = "Label1"
        Label1.Size = New Size(190, 28)
        Label1.TabIndex = 8
        Label1.Text = "Nombre d'article"
        ' 
        ' txtnombre
        ' 
        txtnombre.Location = New Point(550, 196)
        txtnombre.Name = "txtnombre"
        txtnombre.Size = New Size(150, 27)
        txtnombre.TabIndex = 9
        ' 
        ' btn_ajouter
        ' 
        btn_ajouter.Font = New Font("Wide Latin", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btn_ajouter.ForeColor = Color.DarkViolet
        btn_ajouter.Location = New Point(774, 141)
        btn_ajouter.Name = "btn_ajouter"
        btn_ajouter.Size = New Size(177, 52)
        btn_ajouter.TabIndex = 10
        btn_ajouter.Text = "Ajouter"
        btn_ajouter.UseVisualStyleBackColor = True
        ' 
        ' btn_annuler
        ' 
        btn_annuler.Font = New Font("Wide Latin", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btn_annuler.ForeColor = Color.DarkOrchid
        btn_annuler.Location = New Point(774, 205)
        btn_annuler.Name = "btn_annuler"
        btn_annuler.Size = New Size(177, 52)
        btn_annuler.TabIndex = 11
        btn_annuler.Text = "annuler"
        btn_annuler.UseVisualStyleBackColor = True
        ' 
        ' dgvpressing
        ' 
        dgvpressing.BackgroundColor = Color.Thistle
        dgvpressing.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvpressing.Columns.AddRange(New DataGridViewColumn() {Code, Vetement, Type, supplement, Quantite})
        dgvpressing.GridColor = Color.Thistle
        dgvpressing.Location = New Point(535, 263)
        dgvpressing.Name = "dgvpressing"
        dgvpressing.RowHeadersWidth = 51
        dgvpressing.Size = New Size(688, 175)
        dgvpressing.TabIndex = 8
        ' 
        ' Code
        ' 
        Code.HeaderText = "Code"
        Code.MinimumWidth = 6
        Code.Name = "Code"
        Code.Width = 125
        ' 
        ' Vetement
        ' 
        Vetement.HeaderText = "Vetement"
        Vetement.MinimumWidth = 6
        Vetement.Name = "Vetement"
        Vetement.Width = 125
        ' 
        ' Type
        ' 
        Type.HeaderText = "Type de nettoyage"
        Type.MinimumWidth = 6
        Type.Name = "Type"
        Type.Width = 125
        ' 
        ' supplement
        ' 
        supplement.HeaderText = "supplement"
        supplement.MinimumWidth = 6
        supplement.Name = "supplement"
        supplement.Width = 125
        ' 
        ' Quantite
        ' 
        Quantite.HeaderText = "Quantité"
        Quantite.MinimumWidth = 6
        Quantite.Name = "Quantite"
        Quantite.Width = 125
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.MediumPurple
        Label2.Font = New Font("Stencil", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Indigo
        Label2.Location = New Point(508, 33)
        Label2.Name = "Label2"
        Label2.Size = New Size(178, 40)
        Label2.TabIndex = 12
        Label2.Text = "Pressing"
        ' 
        ' pressing
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.MediumPurple
        ClientSize = New Size(1245, 450)
        Controls.Add(Label2)
        Controls.Add(dgvpressing)
        Controls.Add(btn_annuler)
        Controls.Add(btn_ajouter)
        Controls.Add(txtnombre)
        Controls.Add(Label1)
        Controls.Add(grType)
        Controls.Add(grSupp)
        Controls.Add(grVetement)
        Name = "pressing"
        Text = "pressing"
        grVetement.ResumeLayout(False)
        grVetement.PerformLayout()
        grType.ResumeLayout(False)
        grType.PerformLayout()
        grSupp.ResumeLayout(False)
        grSupp.PerformLayout()
        CType(txtnombre, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvpressing, ComponentModel.ISupportInitialize).EndInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents grVetement As GroupBox
    Friend WithEvents rdChemise As RadioButton
    Friend WithEvents rdPantallon As RadioButton
    Friend WithEvents rdRobe As RadioButton
    Friend WithEvents grType As GroupBox
    Friend WithEvents rdNettoyage As RadioButton
    Friend WithEvents rdLavage As RadioButton
    Friend WithEvents rdRepassage As RadioButton
    Friend WithEvents grSupp As GroupBox
    Friend WithEvents chkantitache As CheckBox
    Friend WithEvents chkDefroissage As CheckBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtnombre As NumericUpDown
    Friend WithEvents btn_ajouter As Button
    Friend WithEvents btn_annuler As Button
    Friend WithEvents dgvpressing As DataGridView
    Friend WithEvents Code As DataGridViewTextBoxColumn
    Friend WithEvents Vetement As DataGridViewTextBoxColumn
    Friend WithEvents Type As DataGridViewTextBoxColumn
    Friend WithEvents supplement As DataGridViewTextBoxColumn
    Friend WithEvents Quantite As DataGridViewTextBoxColumn
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents Label2 As Label

End Class
