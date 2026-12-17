' ============================================================
'  Form1 – Stackrechner für Matrizen (nur Oberfläche)
'
'  Aufbau (wie Skizze):
'   links  : Eingabe der neuen Matrix  → Push auf den Stack
'   mitte  : Stack (oben = B, darunter = A)
'   rechts : Operationen
'
'  Neue Operation später hinzufügen:
'   1) Methode in Matrix.vb schreiben
'   2) Button in grpOperationen + Click-Methode hier
' ============================================================
Imports System.Drawing.Drawing2D

Public Class Form1

    Private m_Stack As MatrixStack = New MatrixStack()
    Private m_Zaehler As Integer = 1        ' für die Namen M1, M2, M3 ...
    Private m_Geladen As Boolean = False    ' True, sobald das Fenster fertig ist

    ' ============================================================
    '  Start
    ' ============================================================
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        m_Geladen = True
        EingabeTabelleAnpassen()
        ZeigeMatrix(Nothing)
    End Sub

    ' ============================================================
    '  EINGABE
    ' ============================================================

    ' Größe geändert → Tabelle anpassen
    Private Sub numGroesse_ValueChanged(sender As Object, e As EventArgs) _
            Handles numZeilen.ValueChanged, numSpalten.ValueChanged
        EingabeTabelleAnpassen()
    End Sub

    ' Push: Eingabe lesen, Matrix erzeugen, auf den Stack legen
    Private Sub btnPush_Click(sender As Object, e As EventArgs) Handles btnPush.Click
        Dim neu As Matrix
        Dim z As Integer
        Dim s As Integer
        Dim wert As Object

        If txtName.Text = "" Then
            MessageBox.Show("Bitte einen Namen eingeben.")
            Exit Sub
        End If

        neu = New Matrix(txtName.Text, CInt(numZeilen.Value), CInt(numSpalten.Value))

        For z = 0 To neu.Zeilen - 1
            For s = 0 To neu.Spalten - 1
                wert = dgvEingabe.Rows(z).Cells(s).Value
                If Not IsNumeric(wert) Then
                    MessageBox.Show("Zeile " & (z + 1) & ", Spalte " & (s + 1) & " ist keine Zahl.")
                    Exit Sub
                End If
                neu.SetzeWert(z, s, CDbl(wert))
            Next
        Next

        AufStackLegen(neu)

        ' Nächster Name vorschlagen
        m_Zaehler = m_Zaehler + 1
        txtName.Text = "M" & m_Zaehler
    End Sub

    ' ============================================================
    '  STACK
    ' ============================================================

    Private Sub lstStack_SelectedIndexChanged(sender As Object, e As EventArgs) _
            Handles lstStack.SelectedIndexChanged
        If lstStack.SelectedIndex >= 0 Then
            ' Liste zeigt oben zuerst → Index umrechnen
            ZeigeMatrix(m_Stack.HoleElement(m_Stack.Anzahl - 1 - lstStack.SelectedIndex))
        End If
    End Sub

    Private Sub btnPop_Click(sender As Object, e As EventArgs) Handles btnPop.Click
        If Not MindestensMatrizen(1) Then Exit Sub
        m_Stack.Pop()
        ZeigeStack()
        ZeigeMatrix(m_Stack.Peek())
    End Sub

    Private Sub btnLeeren_Click(sender As Object, e As EventArgs) Handles btnLeeren.Click
        m_Stack.Leeren()
        ZeigeStack()
        ZeigeMatrix(Nothing)
    End Sub

    ' ============================================================
    '  OPERATIONEN  (A = zweitoberste, B = oberste Matrix)
    ' ============================================================

    Private Sub btnAddieren_Click(sender As Object, e As EventArgs) Handles btnAddieren.Click
        If Not MindestensMatrizen(2) Then Exit Sub
        If Not MatrixA().GleicheGroesse(MatrixB()) Then
            MessageBox.Show("A und B müssen gleich groß sein.")
            Exit Sub
        End If
        AufStackLegen(MatrixA().Addieren(MatrixB()))
    End Sub

    Private Sub btnSubtrahieren_Click(sender As Object, e As EventArgs) Handles btnSubtrahieren.Click
        If Not MindestensMatrizen(2) Then Exit Sub
        If Not MatrixA().GleicheGroesse(MatrixB()) Then
            MessageBox.Show("A und B müssen gleich groß sein.")
            Exit Sub
        End If
        AufStackLegen(MatrixA().Subtrahieren(MatrixB()))
    End Sub

    Private Sub btnMultiplizieren_Click(sender As Object, e As EventArgs) Handles btnMultiplizieren.Click
        If Not MindestensMatrizen(2) Then Exit Sub
        If Not MatrixA().KannMultiplizieren(MatrixB()) Then
            MessageBox.Show("Spalten von A müssen gleich Zeilen von B sein.")
            Exit Sub
        End If
        AufStackLegen(MatrixA().Multiplizieren(MatrixB()))
    End Sub

    Private Sub btnMalZahl_Click(sender As Object, e As EventArgs) Handles btnMalZahl.Click
        If Not MindestensMatrizen(1) Then Exit Sub
        If Not IsNumeric(txtFaktor.Text) Then
            MessageBox.Show("Bitte einen Faktor k eingeben.")
            Exit Sub
        End If
        AufStackLegen(MatrixB().MalZahl(CDbl(txtFaktor.Text)))
    End Sub

    Private Sub btnTransponieren_Click(sender As Object, e As EventArgs) Handles btnTransponieren.Click
        If Not MindestensMatrizen(1) Then Exit Sub
        AufStackLegen(MatrixB().Transponieren())
    End Sub

    Private Sub btnInvertieren_Click(sender As Object, e As EventArgs) Handles btnInvertieren.Click
        If Not MindestensMatrizen(1) Then Exit Sub
        If Not MatrixB().IstQuadratisch() Then
            MessageBox.Show("B muss quadratisch sein.")
            Exit Sub
        End If
        If MatrixB().Determinante = 0 Then
            MessageBox.Show("det(B) = 0, keine Inverse möglich.")
            Exit Sub
        End If
        AufStackLegen(MatrixB().Inverse())
    End Sub

    ' ============================================================
    '  HILFSMETHODEN
    ' ============================================================

    Private Function MatrixB() As Matrix
        Return m_Stack.Peek()
    End Function

    Private Function MatrixA() As Matrix
        Return m_Stack.HoleElement(m_Stack.Anzahl - 2)
    End Function

    ' Sind genug Matrizen im Stack?
    Private Function MindestensMatrizen(anzahl As Integer) As Boolean
        If m_Stack.Anzahl < anzahl Then
            MessageBox.Show("Es werden mindestens " & anzahl & " Matrizen im Stack gebraucht.")
            Return False
        End If
        Return True
    End Function

    ' Matrix pushen, Stack und Anzeige aktualisieren
    Private Sub AufStackLegen(neu As Matrix)
        m_Stack.Push(neu)
        ZeigeStack()
        ZeigeMatrix(neu)
    End Sub

    ' Eingabe-Tabelle auf Zeilen × Spalten bringen, leere Zellen = 0
    Private Sub EingabeTabelleAnpassen()
        Dim z As Integer
        Dim s As Integer

        If Not m_Geladen Then Exit Sub      ' Fenster wird noch aufgebaut

        dgvEingabe.ColumnCount = CInt(numSpalten.Value)
        dgvEingabe.RowCount = CInt(numZeilen.Value)

        For s = 0 To dgvEingabe.ColumnCount - 1
            dgvEingabe.Columns(s).HeaderText = (s + 1).ToString()
            dgvEingabe.Columns(s).Width = 55
        Next

        For z = 0 To dgvEingabe.RowCount - 1
            dgvEingabe.Rows(z).HeaderCell.Value = (z + 1).ToString()
            For s = 0 To dgvEingabe.ColumnCount - 1
                If dgvEingabe.Rows(z).Cells(s).Value Is Nothing Then
                    dgvEingabe.Rows(z).Cells(s).Value = "0"
                End If
            Next
        Next
    End Sub

    ' Stack in der Liste anzeigen (oben zuerst)
    Private Sub ZeigeStack()
        Dim i As Integer
        Dim m As Matrix
        Dim text As String

        lstStack.Items.Clear()
        For i = m_Stack.Anzahl - 1 To 0 Step -1
            m = m_Stack.HoleElement(i)
            text = m.Name & "   (" & m.Zeilen & "×" & m.Spalten & ")"
            If i = m_Stack.Anzahl - 1 Then
                text = text & "   ← B"
            ElseIf i = m_Stack.Anzahl - 2 Then
                text = text & "   ← A"
            End If
            lstStack.Items.Add(text)
        Next
        grpStack.Text = "Stack (" & m_Stack.Anzahl & ")"
    End Sub

    ' Matrix in der Anzeige-Tabelle zeigen (nur lesen)
    Private Sub ZeigeMatrix(m As Matrix)
        Dim z As Integer
        Dim s As Integer

        lblDeterminante.Text = ""

        If m Is Nothing Then
            lblAnzeige.Text = "–"
            dgvAnzeige.ColumnCount = 0
            Exit Sub
        End If

        lblAnzeige.Text = m.Name & "   (" & m.Zeilen & "×" & m.Spalten & ")"

        ' Eigenschaft Determinante direkt anzeigen
        If m.IstQuadratisch() Then
            lblDeterminante.Text = "det(" & m.Name & ") = " & m.Determinante.ToString("0.###")
        Else
            lblDeterminante.Text = "det: nur bei quadratischer Matrix"
        End If
        dgvAnzeige.ColumnCount = m.Spalten
        dgvAnzeige.RowCount = m.Zeilen

        For s = 0 To m.Spalten - 1
            dgvAnzeige.Columns(s).HeaderText = (s + 1).ToString()
            dgvAnzeige.Columns(s).Width = 55
        Next

        For z = 0 To m.Zeilen - 1
            dgvAnzeige.Rows(z).HeaderCell.Value = (z + 1).ToString()
            For s = 0 To m.Spalten - 1
                dgvAnzeige.Rows(z).Cells(s).Value = m.HoleWert(z, s).ToString("0.###")
            Next
        Next
    End Sub

End Class
