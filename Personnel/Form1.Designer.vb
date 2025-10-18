<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ENREGISTREMENT
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtNom = New System.Windows.Forms.TextBox()
        Me.rbtnM = New System.Windows.Forms.RadioButton()
        Me.rbtnF = New System.Windows.Forms.RadioButton()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.mdp = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.mdpc = New System.Windows.Forms.TextBox()
        Me.btnEnvoyer = New System.Windows.Forms.Button()
        Me.btnAnnuler = New System.Windows.Forms.Button()
        Me.lblNat = New System.Windows.Forms.Label()
        Me.cmbNat = New System.Windows.Forms.ComboBox()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.btnModifier = New System.Windows.Forms.Button()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Modern No. 20", 16.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(58, 76)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(93, 34)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Name"
        '
        'txtNom
        '
        Me.txtNom.Location = New System.Drawing.Point(383, 84)
        Me.txtNom.Name = "txtNom"
        Me.txtNom.Size = New System.Drawing.Size(370, 26)
        Me.txtNom.TabIndex = 1
        '
        'rbtnM
        '
        Me.rbtnM.AutoSize = True
        Me.rbtnM.Font = New System.Drawing.Font("Modern No. 20", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbtnM.Location = New System.Drawing.Point(383, 184)
        Me.rbtnM.Name = "rbtnM"
        Me.rbtnM.Size = New System.Drawing.Size(112, 29)
        Me.rbtnM.TabIndex = 2
        Me.rbtnM.TabStop = True
        Me.rbtnM.Text = "MALE"
        Me.rbtnM.UseVisualStyleBackColor = True
        '
        'rbtnF
        '
        Me.rbtnF.AutoSize = True
        Me.rbtnF.Font = New System.Drawing.Font("Modern No. 20", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbtnF.Location = New System.Drawing.Point(653, 184)
        Me.rbtnF.Name = "rbtnF"
        Me.rbtnF.Size = New System.Drawing.Size(146, 29)
        Me.rbtnF.TabIndex = 3
        Me.rbtnF.TabStop = True
        Me.rbtnF.Text = "FEMALE"
        Me.rbtnF.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.rbtnF.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Modern No. 20", 16.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(58, 174)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(115, 34)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Gender"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Modern No. 20", 16.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(58, 250)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(101, 34)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Email"
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(383, 250)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(370, 26)
        Me.txtEmail.TabIndex = 6
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Modern No. 20", 16.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(52, 394)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(145, 34)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Password"
        '
        'mdp
        '
        Me.mdp.Location = New System.Drawing.Point(383, 400)
        Me.mdp.Name = "mdp"
        Me.mdp.Size = New System.Drawing.Size(370, 26)
        Me.mdp.TabIndex = 8
        Me.mdp.UseSystemPasswordChar = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Modern No. 20", 16.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(52, 451)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(264, 34)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Confirm password" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'mdpc
        '
        Me.mdpc.Location = New System.Drawing.Point(383, 451)
        Me.mdpc.Name = "mdpc"
        Me.mdpc.Size = New System.Drawing.Size(370, 26)
        Me.mdpc.TabIndex = 10
        Me.mdpc.UseSystemPasswordChar = True
        '
        'btnEnvoyer
        '
        Me.btnEnvoyer.BackColor = System.Drawing.Color.Silver
        Me.btnEnvoyer.Font = New System.Drawing.Font("Mistral", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEnvoyer.Location = New System.Drawing.Point(600, 523)
        Me.btnEnvoyer.Name = "btnEnvoyer"
        Me.btnEnvoyer.Size = New System.Drawing.Size(153, 51)
        Me.btnEnvoyer.TabIndex = 12
        Me.btnEnvoyer.Text = "SAVE"
        Me.btnEnvoyer.UseVisualStyleBackColor = False
        '
        'btnAnnuler
        '
        Me.btnAnnuler.BackColor = System.Drawing.Color.Maroon
        Me.btnAnnuler.Font = New System.Drawing.Font("Mistral", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.btnAnnuler.Location = New System.Drawing.Point(383, 523)
        Me.btnAnnuler.Name = "btnAnnuler"
        Me.btnAnnuler.Size = New System.Drawing.Size(153, 51)
        Me.btnAnnuler.TabIndex = 13
        Me.btnAnnuler.Text = "RESET"
        Me.btnAnnuler.UseVisualStyleBackColor = False
        '
        'lblNat
        '
        Me.lblNat.AutoSize = True
        Me.lblNat.Font = New System.Drawing.Font("Modern No. 20", 16.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNat.Location = New System.Drawing.Point(58, 323)
        Me.lblNat.Name = "lblNat"
        Me.lblNat.Size = New System.Drawing.Size(173, 34)
        Me.lblNat.TabIndex = 14
        Me.lblNat.Text = "Nationality"
        '
        'cmbNat
        '
        Me.cmbNat.FormattingEnabled = True
        Me.cmbNat.Items.AddRange(New Object() {"CAMEROONIAN", "CONGOLESE", "NIGERIAN", "GABONESE"})
        Me.cmbNat.Location = New System.Drawing.Point(383, 328)
        Me.cmbNat.Name = "cmbNat"
        Me.cmbNat.Size = New System.Drawing.Size(370, 28)
        Me.cmbNat.TabIndex = 15
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(814, 84)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowTemplate.Height = 28
        Me.DataGridView1.Size = New System.Drawing.Size(1089, 490)
        Me.DataGridView1.TabIndex = 18
        '
        'btnModifier
        '
        Me.btnModifier.BackColor = System.Drawing.Color.Silver
        Me.btnModifier.Font = New System.Drawing.Font("Mistral", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.btnModifier.Location = New System.Drawing.Point(163, 523)
        Me.btnModifier.Name = "btnModifier"
        Me.btnModifier.Size = New System.Drawing.Size(153, 51)
        Me.btnModifier.TabIndex = 19
        Me.btnModifier.Text = "UPDATE"
        Me.btnModifier.UseVisualStyleBackColor = False
        '
        'ENREGISTREMENT
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkSalmon
        Me.ClientSize = New System.Drawing.Size(1108, 699)
        Me.Controls.Add(Me.btnModifier)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.cmbNat)
        Me.Controls.Add(Me.lblNat)
        Me.Controls.Add(Me.btnAnnuler)
        Me.Controls.Add(Me.btnEnvoyer)
        Me.Controls.Add(Me.mdpc)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.mdp)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtEmail)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.rbtnF)
        Me.Controls.Add(Me.rbtnM)
        Me.Controls.Add(Me.txtNom)
        Me.Controls.Add(Me.Label1)
        Me.Name = "ENREGISTREMENT"
        Me.Text = "ENREGISTREMENT"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtNom As TextBox
    Friend WithEvents rbtnM As RadioButton
    Friend WithEvents rbtnF As RadioButton
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents mdp As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents mdpc As TextBox
    Friend WithEvents btnEnvoyer As Button
    Friend WithEvents btnAnnuler As Button
    Friend WithEvents lblNat As Label
    Friend WithEvents cmbNat As ComboBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents btnModifier As Button
End Class
