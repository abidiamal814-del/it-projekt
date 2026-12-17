<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Das Formular überschreibt den Löschvorgang, um die Komponentenliste zu bereinigen.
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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        grpEingabe = New GroupBox()
        lblName = New Label()
        txtName = New TextBox()
        lblZeilen = New Label()
        numZeilen = New NumericUpDown()
        lblSpalten = New Label()
        numSpalten = New NumericUpDown()
        dgvEingabe = New DataGridView()
        btnPush = New Button()
        grpAnzeige = New GroupBox()
        lblAnzeige = New Label()
        dgvAnzeige = New DataGridView()
        lblDeterminante = New Label()
        grpStack = New GroupBox()
        lstStack = New ListBox()
        btnPop = New Button()
        btnLeeren = New Button()
        lblHinweis = New Label()
        grpOperationen = New GroupBox()
        btnAddieren = New Button()
        btnSubtrahieren = New Button()
        btnMultiplizieren = New Button()
        lblFaktor = New Label()
        txtFaktor = New TextBox()
        btnMalZahl = New Button()
        btnTransponieren = New Button()
        btnInvertieren = New Button()
        grpEingabe.SuspendLayout()
        CType(numZeilen, ComponentModel.ISupportInitialize).BeginInit()
        CType(numSpalten, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvEingabe, ComponentModel.ISupportInitialize).BeginInit()
        grpAnzeige.SuspendLayout()
        CType(dgvAnzeige, ComponentModel.ISupportInitialize).BeginInit()
        grpStack.SuspendLayout()
        grpOperationen.SuspendLayout()
        SuspendLayout()
        ' 
        ' grpEingabe
        ' 
        grpEingabe.Controls.Add(lblName)
        grpEingabe.Controls.Add(txtName)
        grpEingabe.Controls.Add(lblZeilen)
        grpEingabe.Controls.Add(numZeilen)
        grpEingabe.Controls.Add(lblSpalten)
        grpEingabe.Controls.Add(numSpalten)
        grpEingabe.Controls.Add(dgvEingabe)
        grpEingabe.Controls.Add(btnPush)
        grpEingabe.Location = New Point(23, 27)
        grpEingabe.Margin = New Padding(3, 4, 3, 4)
        grpEingabe.Name = "grpEingabe"
        grpEingabe.Padding = New Padding(3, 4, 3, 4)
        grpEingabe.Size = New Size(434, 407)
        grpEingabe.TabIndex = 0
        grpEingabe.TabStop = False
        grpEingabe.Text = "Eingabe (neue Matrix)"
        ' 
        ' lblName
        ' 
        lblName.AutoSize = True
        lblName.Location = New Point(17, 43)
        lblName.Name = "lblName"
        lblName.Size = New Size(49, 20)
        lblName.TabIndex = 0
        lblName.Text = "Name"
        ' 
        ' txtName
        ' 
        txtName.Location = New Point(91, 37)
        txtName.Margin = New Padding(3, 4, 3, 4)
        txtName.Name = "txtName"
        txtName.Size = New Size(102, 27)
        txtName.TabIndex = 0
        txtName.Text = "M1"
        ' 
        ' lblZeilen
        ' 
        lblZeilen.AutoSize = True
        lblZeilen.Location = New Point(17, 89)
        lblZeilen.Name = "lblZeilen"
        lblZeilen.Size = New Size(50, 20)
        lblZeilen.TabIndex = 1
        lblZeilen.Text = "Zeilen"
        ' 
        ' numZeilen
        ' 
        numZeilen.Location = New Point(91, 84)
        numZeilen.Margin = New Padding(3, 4, 3, 4)
        numZeilen.Maximum = New Decimal(New Integer() {6, 0, 0, 0})
        numZeilen.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        numZeilen.Name = "numZeilen"
        numZeilen.Size = New Size(63, 27)
        numZeilen.TabIndex = 1
        numZeilen.Value = New Decimal(New Integer() {2, 0, 0, 0})
        ' 
        ' lblSpalten
        ' 
        lblSpalten.AutoSize = True
        lblSpalten.Location = New Point(189, 89)
        lblSpalten.Name = "lblSpalten"
        lblSpalten.Size = New Size(59, 20)
        lblSpalten.TabIndex = 2
        lblSpalten.Text = "Spalten"
        ' 
        ' numSpalten
        ' 
        numSpalten.Location = New Point(263, 84)
        numSpalten.Margin = New Padding(3, 4, 3, 4)
        numSpalten.Maximum = New Decimal(New Integer() {6, 0, 0, 0})
        numSpalten.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        numSpalten.Name = "numSpalten"
        numSpalten.Size = New Size(63, 27)
        numSpalten.TabIndex = 2
        numSpalten.Value = New Decimal(New Integer() {2, 0, 0, 0})
        ' 
        ' dgvEingabe
        ' 
        dgvEingabe.AllowUserToAddRows = False
        dgvEingabe.AllowUserToDeleteRows = False
        dgvEingabe.AllowUserToResizeRows = False
        dgvEingabe.BackgroundColor = Color.White
        dgvEingabe.ColumnHeadersHeight = 29
        dgvEingabe.Location = New Point(17, 133)
        dgvEingabe.Margin = New Padding(3, 4, 3, 4)
        dgvEingabe.Name = "dgvEingabe"
        dgvEingabe.RowHeadersWidth = 45
        dgvEingabe.Size = New Size(400, 200)
        dgvEingabe.TabIndex = 3
        ' 
        ' btnPush
        ' 
        btnPush.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnPush.Location = New Point(246, 347)
        btnPush.Margin = New Padding(3, 4, 3, 4)
        btnPush.Name = "btnPush"
        btnPush.Size = New Size(171, 47)
        btnPush.TabIndex = 4
        btnPush.Text = "Push  →"
        btnPush.UseVisualStyleBackColor = True
        ' 
        ' grpAnzeige
        ' 
        grpAnzeige.Controls.Add(lblAnzeige)
        grpAnzeige.Controls.Add(dgvAnzeige)
        grpAnzeige.Controls.Add(lblDeterminante)
        grpAnzeige.Location = New Point(23, 447)
        grpAnzeige.Margin = New Padding(3, 4, 3, 4)
        grpAnzeige.Name = "grpAnzeige"
        grpAnzeige.Padding = New Padding(3, 4, 3, 4)
        grpAnzeige.Size = New Size(434, 340)
        grpAnzeige.TabIndex = 1
        grpAnzeige.TabStop = False
        grpAnzeige.Text = "Anzeige"
        ' 
        ' lblAnzeige
        ' 
        lblAnzeige.AutoSize = True
        lblAnzeige.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        lblAnzeige.Location = New Point(17, 33)
        lblAnzeige.Name = "lblAnzeige"
        lblAnzeige.Size = New Size(19, 23)
        lblAnzeige.TabIndex = 0
        lblAnzeige.Text = "–"
        ' 
        ' dgvAnzeige
        ' 
        dgvAnzeige.AllowUserToAddRows = False
        dgvAnzeige.AllowUserToDeleteRows = False
        dgvAnzeige.AllowUserToResizeRows = False
        dgvAnzeige.BackgroundColor = Color.White
        dgvAnzeige.ColumnHeadersHeight = 29
        dgvAnzeige.Location = New Point(17, 69)
        dgvAnzeige.Margin = New Padding(3, 4, 3, 4)
        dgvAnzeige.Name = "dgvAnzeige"
        dgvAnzeige.ReadOnly = True
        dgvAnzeige.RowHeadersWidth = 45
        dgvAnzeige.Size = New Size(400, 200)
        dgvAnzeige.TabIndex = 5
        ' 
        ' lblDeterminante
        ' 
        lblDeterminante.AutoSize = True
        lblDeterminante.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        lblDeterminante.Location = New Point(17, 287)
        lblDeterminante.Name = "lblDeterminante"
        lblDeterminante.Size = New Size(0, 23)
        lblDeterminante.TabIndex = 6
        ' 
        ' grpStack
        ' 
        grpStack.Controls.Add(lstStack)
        grpStack.Controls.Add(btnPop)
        grpStack.Controls.Add(btnLeeren)
        grpStack.Controls.Add(lblHinweis)
        grpStack.Location = New Point(480, 27)
        grpStack.Margin = New Padding(3, 4, 3, 4)
        grpStack.Name = "grpStack"
        grpStack.Padding = New Padding(3, 4, 3, 4)
        grpStack.Size = New Size(343, 760)
        grpStack.TabIndex = 2
        grpStack.TabStop = False
        grpStack.Text = "Stack (0)"
        ' 
        ' lstStack
        ' 
        lstStack.Font = New Font("Segoe UI", 10F)
        lstStack.FormattingEnabled = True
        lstStack.Location = New Point(17, 33)
        lstStack.Margin = New Padding(3, 4, 3, 4)
        lstStack.Name = "lstStack"
        lstStack.Size = New Size(308, 579)
        lstStack.TabIndex = 6
        ' 
        ' btnPop
        ' 
        btnPop.Location = New Point(17, 647)
        btnPop.Margin = New Padding(3, 4, 3, 4)
        btnPop.Name = "btnPop"
        btnPop.Size = New Size(149, 47)
        btnPop.TabIndex = 7
        btnPop.Text = "Pop"
        btnPop.UseVisualStyleBackColor = True
        ' 
        ' btnLeeren
        ' 
        btnLeeren.Location = New Point(177, 647)
        btnLeeren.Margin = New Padding(3, 4, 3, 4)
        btnLeeren.Name = "btnLeeren"
        btnLeeren.Size = New Size(149, 47)
        btnLeeren.TabIndex = 8
        btnLeeren.Text = "Stack leeren"
        btnLeeren.UseVisualStyleBackColor = True
        ' 
        ' lblHinweis
        ' 
        lblHinweis.AutoSize = True
        lblHinweis.Location = New Point(17, 713)
        lblHinweis.Name = "lblHinweis"
        lblHinweis.Size = New Size(165, 20)
        lblHinweis.TabIndex = 9
        lblHinweis.Text = "oben = B,  darunter = A"
        ' 
        ' grpOperationen
        ' 
        grpOperationen.Controls.Add(btnAddieren)
        grpOperationen.Controls.Add(btnSubtrahieren)
        grpOperationen.Controls.Add(btnMultiplizieren)
        grpOperationen.Controls.Add(lblFaktor)
        grpOperationen.Controls.Add(txtFaktor)
        grpOperationen.Controls.Add(btnMalZahl)
        grpOperationen.Controls.Add(btnTransponieren)
        grpOperationen.Controls.Add(btnInvertieren)
        grpOperationen.Location = New Point(846, 27)
        grpOperationen.Margin = New Padding(3, 4, 3, 4)
        grpOperationen.Name = "grpOperationen"
        grpOperationen.Padding = New Padding(3, 4, 3, 4)
        grpOperationen.Size = New Size(274, 760)
        grpOperationen.TabIndex = 3
        grpOperationen.TabStop = False
        grpOperationen.Text = "Operationen"
        ' 
        ' btnAddieren
        ' 
        btnAddieren.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnAddieren.Location = New Point(23, 40)
        btnAddieren.Margin = New Padding(3, 4, 3, 4)
        btnAddieren.Name = "btnAddieren"
        btnAddieren.Size = New Size(229, 53)
        btnAddieren.TabIndex = 9
        btnAddieren.Text = "+ "
        btnAddieren.UseVisualStyleBackColor = True
        ' 
        ' btnSubtrahieren
        ' 
        btnSubtrahieren.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnSubtrahieren.Location = New Point(23, 107)
        btnSubtrahieren.Margin = New Padding(3, 4, 3, 4)
        btnSubtrahieren.Name = "btnSubtrahieren"
        btnSubtrahieren.Size = New Size(229, 53)
        btnSubtrahieren.TabIndex = 10
        btnSubtrahieren.Text = "− "
        btnSubtrahieren.UseVisualStyleBackColor = True
        ' 
        ' btnMultiplizieren
        ' 
        btnMultiplizieren.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnMultiplizieren.Location = New Point(23, 173)
        btnMultiplizieren.Margin = New Padding(3, 4, 3, 4)
        btnMultiplizieren.Name = "btnMultiplizieren"
        btnMultiplizieren.Size = New Size(229, 53)
        btnMultiplizieren.TabIndex = 11
        btnMultiplizieren.Text = "× "
        btnMultiplizieren.UseVisualStyleBackColor = True
        ' 
        ' lblFaktor
        ' 
        lblFaktor.AutoSize = True
        lblFaktor.Location = New Point(23, 253)
        lblFaktor.Name = "lblFaktor"
        lblFaktor.Size = New Size(60, 20)
        lblFaktor.TabIndex = 12
        lblFaktor.Text = "Faktor k"
        ' 
        ' txtFaktor
        ' 
        txtFaktor.Location = New Point(23, 280)
        txtFaktor.Margin = New Padding(3, 4, 3, 4)
        txtFaktor.Name = "txtFaktor"
        txtFaktor.Size = New Size(228, 27)
        txtFaktor.TabIndex = 12
        txtFaktor.Text = "2"
        ' 
        ' btnMalZahl
        ' 
        btnMalZahl.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnMalZahl.Location = New Point(23, 320)
        btnMalZahl.Margin = New Padding(3, 4, 3, 4)
        btnMalZahl.Name = "btnMalZahl"
        btnMalZahl.Size = New Size(229, 53)
        btnMalZahl.TabIndex = 13
        btnMalZahl.Text = "k · "
        btnMalZahl.UseVisualStyleBackColor = True
        ' 
        ' btnTransponieren
        ' 
        btnTransponieren.Location = New Point(23, 407)
        btnTransponieren.Margin = New Padding(3, 4, 3, 4)
        btnTransponieren.Name = "btnTransponieren"
        btnTransponieren.Size = New Size(229, 53)
        btnTransponieren.TabIndex = 14
        btnTransponieren.Text = "Bᵀ   (Transponieren)"
        btnTransponieren.UseVisualStyleBackColor = True
        ' 
        ' btnInvertieren
        ' 
        btnInvertieren.Location = New Point(23, 473)
        btnInvertieren.Margin = New Padding(3, 4, 3, 4)
        btnInvertieren.Name = "btnInvertieren"
        btnInvertieren.Size = New Size(229, 53)
        btnInvertieren.TabIndex = 15
        btnInvertieren.Text = "B⁻¹   (Inverse)"
        btnInvertieren.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AcceptButton = btnPush
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1143, 813)
        Controls.Add(grpEingabe)
        Controls.Add(grpAnzeige)
        Controls.Add(grpStack)
        Controls.Add(grpOperationen)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(3, 4, 3, 4)
        MaximizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Stack-Rechner für Matrizen"
        grpEingabe.ResumeLayout(False)
        grpEingabe.PerformLayout()
        CType(numZeilen, ComponentModel.ISupportInitialize).EndInit()
        CType(numSpalten, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvEingabe, ComponentModel.ISupportInitialize).EndInit()
        grpAnzeige.ResumeLayout(False)
        grpAnzeige.PerformLayout()
        CType(dgvAnzeige, ComponentModel.ISupportInitialize).EndInit()
        grpStack.ResumeLayout(False)
        grpStack.PerformLayout()
        grpOperationen.ResumeLayout(False)
        grpOperationen.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents grpEingabe As System.Windows.Forms.GroupBox
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents txtName As System.Windows.Forms.TextBox
    Friend WithEvents lblZeilen As System.Windows.Forms.Label
    Friend WithEvents numZeilen As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblSpalten As System.Windows.Forms.Label
    Friend WithEvents numSpalten As System.Windows.Forms.NumericUpDown
    Friend WithEvents dgvEingabe As System.Windows.Forms.DataGridView
    Friend WithEvents btnPush As System.Windows.Forms.Button
    Friend WithEvents grpAnzeige As System.Windows.Forms.GroupBox
    Friend WithEvents lblAnzeige As System.Windows.Forms.Label
    Friend WithEvents dgvAnzeige As System.Windows.Forms.DataGridView
    Friend WithEvents lblDeterminante As System.Windows.Forms.Label
    Friend WithEvents grpStack As System.Windows.Forms.GroupBox
    Friend WithEvents lstStack As System.Windows.Forms.ListBox
    Friend WithEvents btnPop As System.Windows.Forms.Button
    Friend WithEvents btnLeeren As System.Windows.Forms.Button
    Friend WithEvents lblHinweis As System.Windows.Forms.Label
    Friend WithEvents grpOperationen As System.Windows.Forms.GroupBox
    Friend WithEvents btnAddieren As System.Windows.Forms.Button
    Friend WithEvents btnSubtrahieren As System.Windows.Forms.Button
    Friend WithEvents btnMultiplizieren As System.Windows.Forms.Button
    Friend WithEvents lblFaktor As System.Windows.Forms.Label
    Friend WithEvents txtFaktor As System.Windows.Forms.TextBox
    Friend WithEvents btnMalZahl As System.Windows.Forms.Button
    Friend WithEvents btnTransponieren As System.Windows.Forms.Button
    Friend WithEvents btnInvertieren As System.Windows.Forms.Button
End Class