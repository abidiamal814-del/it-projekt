<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Das Formular überschreibt den Löschvorgang, um die Komponentenliste zu bereinigen.
    <System.Diagnostics.DebuggerNonUserCode()> _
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

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.grpEingabe = New System.Windows.Forms.GroupBox()
        Me.lblName = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblZeilen = New System.Windows.Forms.Label()
        Me.numZeilen = New System.Windows.Forms.NumericUpDown()
        Me.lblSpalten = New System.Windows.Forms.Label()
        Me.numSpalten = New System.Windows.Forms.NumericUpDown()
        Me.dgvEingabe = New System.Windows.Forms.DataGridView()
        Me.btnPush = New System.Windows.Forms.Button()
        Me.grpAnzeige = New System.Windows.Forms.GroupBox()
        Me.lblAnzeige = New System.Windows.Forms.Label()
        Me.dgvAnzeige = New System.Windows.Forms.DataGridView()
        Me.lblDeterminante = New System.Windows.Forms.Label()
        Me.grpStack = New System.Windows.Forms.GroupBox()
        Me.lstStack = New System.Windows.Forms.ListBox()
        Me.btnPop = New System.Windows.Forms.Button()
        Me.btnLeeren = New System.Windows.Forms.Button()
        Me.lblHinweis = New System.Windows.Forms.Label()
        Me.grpOperationen = New System.Windows.Forms.GroupBox()
        Me.btnAddieren = New System.Windows.Forms.Button()
        Me.btnSubtrahieren = New System.Windows.Forms.Button()
        Me.btnMultiplizieren = New System.Windows.Forms.Button()
        Me.lblFaktor = New System.Windows.Forms.Label()
        Me.txtFaktor = New System.Windows.Forms.TextBox()
        Me.btnMalZahl = New System.Windows.Forms.Button()
        Me.btnTransponieren = New System.Windows.Forms.Button()
        Me.btnInvertieren = New System.Windows.Forms.Button()
        Me.grpEingabe.SuspendLayout()
        Me.grpAnzeige.SuspendLayout()
        Me.grpStack.SuspendLayout()
        Me.grpOperationen.SuspendLayout()
        CType(Me.numZeilen, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numSpalten, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvEingabe, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvAnzeige, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grpEingabe
        '
        Me.grpEingabe.Controls.Add(Me.lblName)
        Me.grpEingabe.Controls.Add(Me.txtName)
        Me.grpEingabe.Controls.Add(Me.lblZeilen)
        Me.grpEingabe.Controls.Add(Me.numZeilen)
        Me.grpEingabe.Controls.Add(Me.lblSpalten)
        Me.grpEingabe.Controls.Add(Me.numSpalten)
        Me.grpEingabe.Controls.Add(Me.dgvEingabe)
        Me.grpEingabe.Controls.Add(Me.btnPush)
        Me.grpEingabe.Location = New System.Drawing.Point(20, 20)
        Me.grpEingabe.Name = "grpEingabe"
        Me.grpEingabe.Size = New System.Drawing.Size(380, 305)
        Me.grpEingabe.TabIndex = 0
        Me.grpEingabe.TabStop = False
        Me.grpEingabe.Text = "Eingabe (neue Matrix)"
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Location = New System.Drawing.Point(15, 32)
        Me.lblName.Name = "lblName"
        Me.lblName.Text = "Name"
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(80, 28)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(90, 23)
        Me.txtName.TabIndex = 0
        Me.txtName.Text = "M1"
        '
        'lblZeilen
        '
        Me.lblZeilen.AutoSize = True
        Me.lblZeilen.Location = New System.Drawing.Point(15, 67)
        Me.lblZeilen.Name = "lblZeilen"
        Me.lblZeilen.Text = "Zeilen"
        '
        'numZeilen
        '
        Me.numZeilen.Location = New System.Drawing.Point(80, 63)
        Me.numZeilen.Maximum = New Decimal(New Integer() {6, 0, 0, 0})
        Me.numZeilen.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numZeilen.Name = "numZeilen"
        Me.numZeilen.Size = New System.Drawing.Size(55, 23)
        Me.numZeilen.TabIndex = 1
        Me.numZeilen.Value = New Decimal(New Integer() {2, 0, 0, 0})
        '
        'lblSpalten
        '
        Me.lblSpalten.AutoSize = True
        Me.lblSpalten.Location = New System.Drawing.Point(165, 67)
        Me.lblSpalten.Name = "lblSpalten"
        Me.lblSpalten.Text = "Spalten"
        '
        'numSpalten
        '
        Me.numSpalten.Location = New System.Drawing.Point(230, 63)
        Me.numSpalten.Maximum = New Decimal(New Integer() {6, 0, 0, 0})
        Me.numSpalten.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numSpalten.Name = "numSpalten"
        Me.numSpalten.Size = New System.Drawing.Size(55, 23)
        Me.numSpalten.TabIndex = 2
        Me.numSpalten.Value = New Decimal(New Integer() {2, 0, 0, 0})
        '
        'dgvEingabe
        '
        Me.dgvEingabe.AllowUserToAddRows = False
        Me.dgvEingabe.AllowUserToDeleteRows = False
        Me.dgvEingabe.AllowUserToResizeRows = False
        Me.dgvEingabe.BackgroundColor = System.Drawing.Color.White
        Me.dgvEingabe.Location = New System.Drawing.Point(15, 100)
        Me.dgvEingabe.Name = "dgvEingabe"
        Me.dgvEingabe.RowHeadersWidth = 45
        Me.dgvEingabe.Size = New System.Drawing.Size(350, 150)
        Me.dgvEingabe.TabIndex = 3
        '
        'btnPush
        '
        Me.btnPush.Location = New System.Drawing.Point(215, 260)
        Me.btnPush.Name = "btnPush"
        Me.btnPush.Size = New System.Drawing.Size(150, 35)
        Me.btnPush.TabIndex = 4
        Me.btnPush.Text = "Push  →"
        Me.btnPush.UseVisualStyleBackColor = True
        Me.btnPush.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        '
        'grpAnzeige
        '
        Me.grpAnzeige.Controls.Add(Me.lblAnzeige)
        Me.grpAnzeige.Controls.Add(Me.dgvAnzeige)
        Me.grpAnzeige.Controls.Add(Me.lblDeterminante)
        Me.grpAnzeige.Location = New System.Drawing.Point(20, 335)
        Me.grpAnzeige.Name = "grpAnzeige"
        Me.grpAnzeige.Size = New System.Drawing.Size(380, 255)
        Me.grpAnzeige.TabIndex = 1
        Me.grpAnzeige.TabStop = False
        Me.grpAnzeige.Text = "Anzeige"
        '
        'lblAnzeige
        '
        Me.lblAnzeige.AutoSize = True
        Me.lblAnzeige.Location = New System.Drawing.Point(15, 25)
        Me.lblAnzeige.Name = "lblAnzeige"
        Me.lblAnzeige.Text = "–"
        Me.lblAnzeige.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        '
        'dgvAnzeige
        '
        Me.dgvAnzeige.AllowUserToAddRows = False
        Me.dgvAnzeige.AllowUserToDeleteRows = False
        Me.dgvAnzeige.AllowUserToResizeRows = False
        Me.dgvAnzeige.BackgroundColor = System.Drawing.Color.White
        Me.dgvAnzeige.Location = New System.Drawing.Point(15, 52)
        Me.dgvAnzeige.Name = "dgvAnzeige"
        Me.dgvAnzeige.RowHeadersWidth = 45
        Me.dgvAnzeige.Size = New System.Drawing.Size(350, 150)
        Me.dgvAnzeige.TabIndex = 5
        Me.dgvAnzeige.ReadOnly = True
        '
        'lblDeterminante
        '
        Me.lblDeterminante.AutoSize = True
        Me.lblDeterminante.Location = New System.Drawing.Point(15, 215)
        Me.lblDeterminante.Name = "lblDeterminante"
        Me.lblDeterminante.Text = ""
        Me.lblDeterminante.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        '
        'grpStack
        '
        Me.grpStack.Controls.Add(Me.lstStack)
        Me.grpStack.Controls.Add(Me.btnPop)
        Me.grpStack.Controls.Add(Me.btnLeeren)
        Me.grpStack.Controls.Add(Me.lblHinweis)
        Me.grpStack.Location = New System.Drawing.Point(420, 20)
        Me.grpStack.Name = "grpStack"
        Me.grpStack.Size = New System.Drawing.Size(300, 570)
        Me.grpStack.TabIndex = 2
        Me.grpStack.TabStop = False
        Me.grpStack.Text = "Stack (0)"
        '
        'lstStack
        '
        Me.lstStack.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lstStack.FormattingEnabled = True
        Me.lstStack.ItemHeight = 17
        Me.lstStack.Location = New System.Drawing.Point(15, 25)
        Me.lstStack.Name = "lstStack"
        Me.lstStack.Size = New System.Drawing.Size(270, 446)
        Me.lstStack.TabIndex = 6
        '
        'btnPop
        '
        Me.btnPop.Location = New System.Drawing.Point(15, 485)
        Me.btnPop.Name = "btnPop"
        Me.btnPop.Size = New System.Drawing.Size(130, 35)
        Me.btnPop.TabIndex = 7
        Me.btnPop.Text = "Pop"
        Me.btnPop.UseVisualStyleBackColor = True
        '
        'btnLeeren
        '
        Me.btnLeeren.Location = New System.Drawing.Point(155, 485)
        Me.btnLeeren.Name = "btnLeeren"
        Me.btnLeeren.Size = New System.Drawing.Size(130, 35)
        Me.btnLeeren.TabIndex = 8
        Me.btnLeeren.Text = "Stack leeren"
        Me.btnLeeren.UseVisualStyleBackColor = True
        '
        'lblHinweis
        '
        Me.lblHinweis.AutoSize = True
        Me.lblHinweis.Location = New System.Drawing.Point(15, 535)
        Me.lblHinweis.Name = "lblHinweis"
        Me.lblHinweis.Text = "oben = B,  darunter = A"
        '
        'grpOperationen
        '
        Me.grpOperationen.Controls.Add(Me.btnAddieren)
        Me.grpOperationen.Controls.Add(Me.btnSubtrahieren)
        Me.grpOperationen.Controls.Add(Me.btnMultiplizieren)
        Me.grpOperationen.Controls.Add(Me.lblFaktor)
        Me.grpOperationen.Controls.Add(Me.txtFaktor)
        Me.grpOperationen.Controls.Add(Me.btnMalZahl)
        Me.grpOperationen.Controls.Add(Me.btnTransponieren)
        Me.grpOperationen.Controls.Add(Me.btnInvertieren)
        Me.grpOperationen.Location = New System.Drawing.Point(740, 20)
        Me.grpOperationen.Name = "grpOperationen"
        Me.grpOperationen.Size = New System.Drawing.Size(240, 570)
        Me.grpOperationen.TabIndex = 3
        Me.grpOperationen.TabStop = False
        Me.grpOperationen.Text = "Operationen"
        '
        'btnAddieren
        '
        Me.btnAddieren.Location = New System.Drawing.Point(20, 30)
        Me.btnAddieren.Name = "btnAddieren"
        Me.btnAddieren.Size = New System.Drawing.Size(200, 40)
        Me.btnAddieren.TabIndex = 9
        Me.btnAddieren.Text = "A + B"
        Me.btnAddieren.UseVisualStyleBackColor = True
        Me.btnAddieren.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        '
        'btnSubtrahieren
        '
        Me.btnSubtrahieren.Location = New System.Drawing.Point(20, 80)
        Me.btnSubtrahieren.Name = "btnSubtrahieren"
        Me.btnSubtrahieren.Size = New System.Drawing.Size(200, 40)
        Me.btnSubtrahieren.TabIndex = 10
        Me.btnSubtrahieren.Text = "A − B"
        Me.btnSubtrahieren.UseVisualStyleBackColor = True
        Me.btnSubtrahieren.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        '
        'btnMultiplizieren
        '
        Me.btnMultiplizieren.Location = New System.Drawing.Point(20, 130)
        Me.btnMultiplizieren.Name = "btnMultiplizieren"
        Me.btnMultiplizieren.Size = New System.Drawing.Size(200, 40)
        Me.btnMultiplizieren.TabIndex = 11
        Me.btnMultiplizieren.Text = "A × B"
        Me.btnMultiplizieren.UseVisualStyleBackColor = True
        Me.btnMultiplizieren.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        '
        'lblFaktor
        '
        Me.lblFaktor.AutoSize = True
        Me.lblFaktor.Location = New System.Drawing.Point(20, 190)
        Me.lblFaktor.Name = "lblFaktor"
        Me.lblFaktor.Text = "Faktor k"
        '
        'txtFaktor
        '
        Me.txtFaktor.Location = New System.Drawing.Point(20, 210)
        Me.txtFaktor.Name = "txtFaktor"
        Me.txtFaktor.Size = New System.Drawing.Size(200, 23)
        Me.txtFaktor.TabIndex = 12
        Me.txtFaktor.Text = "2"
        '
        'btnMalZahl
        '
        Me.btnMalZahl.Location = New System.Drawing.Point(20, 240)
        Me.btnMalZahl.Name = "btnMalZahl"
        Me.btnMalZahl.Size = New System.Drawing.Size(200, 40)
        Me.btnMalZahl.TabIndex = 13
        Me.btnMalZahl.Text = "k · B"
        Me.btnMalZahl.UseVisualStyleBackColor = True
        Me.btnMalZahl.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        '
        'btnTransponieren
        '
        Me.btnTransponieren.Location = New System.Drawing.Point(20, 305)
        Me.btnTransponieren.Name = "btnTransponieren"
        Me.btnTransponieren.Size = New System.Drawing.Size(200, 40)
        Me.btnTransponieren.TabIndex = 14
        Me.btnTransponieren.Text = "Bᵀ   (Transponieren)"
        Me.btnTransponieren.UseVisualStyleBackColor = True
        '
        'btnInvertieren
        '
        Me.btnInvertieren.Location = New System.Drawing.Point(20, 355)
        Me.btnInvertieren.Name = "btnInvertieren"
        Me.btnInvertieren.Size = New System.Drawing.Size(200, 40)
        Me.btnInvertieren.TabIndex = 15
        Me.btnInvertieren.Text = "B⁻¹   (Inverse)"
        Me.btnInvertieren.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AcceptButton = Me.btnPush
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1000, 610)
        Me.Controls.Add(Me.grpEingabe)
        Me.Controls.Add(Me.grpAnzeige)
        Me.Controls.Add(Me.grpStack)
        Me.Controls.Add(Me.grpOperationen)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Stack-Rechner für Matrizen"
        CType(Me.numZeilen, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numSpalten, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvEingabe, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvAnzeige, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpEingabe.ResumeLayout(False)
        Me.grpEingabe.PerformLayout()
        Me.grpAnzeige.ResumeLayout(False)
        Me.grpAnzeige.PerformLayout()
        Me.grpStack.ResumeLayout(False)
        Me.grpStack.PerformLayout()
        Me.grpOperationen.ResumeLayout(False)
        Me.grpOperationen.PerformLayout()
        Me.ResumeLayout(False)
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
