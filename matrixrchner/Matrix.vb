' ============================================================
'  Klasse Matrix
'  Eine Matrix mit Name, Zeilen, Spalten und einem 2D-Array
'  Alle Rechenmethoden sind selbst geschrieben (nur Schleifen)
' ============================================================
Public Class Matrix

    ' ---------- Eigenschaften ----------
    Private m_Name As String
    Public Property Name() As String
        Get
            Return m_Name
        End Get
        Set(value As String)
            m_Name = value
        End Set
    End Property

    Private m_Zeilen As Integer
    Public ReadOnly Property Zeilen() As Integer
        Get
            Return m_Zeilen
        End Get
    End Property

    Private m_Spalten As Integer
    Public ReadOnly Property Spalten() As Integer
        Get
            Return m_Spalten
        End Get
    End Property

    ' Das Array mit den Zahlen
    Private m_Werte(,) As Double

    ' ---------- Konstruktor ----------
    Public Sub New(name As String, zeilen As Integer, spalten As Integer)
        m_Name = name
        m_Zeilen = zeilen
        m_Spalten = spalten
        ReDim m_Werte(zeilen - 1, spalten - 1)   ' alle Werte = 0
    End Sub

    ' ---------- Werte lesen / schreiben ----------
    Public Sub SetzeWert(zeile As Integer, spalte As Integer, wert As Double)
        m_Werte(zeile, spalte) = wert
    End Sub

    Public Function HoleWert(zeile As Integer, spalte As Integer) As Double
        Return m_Werte(zeile, spalte)
    End Function

    ' ---------- Prüfungen ----------
    Public Function IstQuadratisch() As Boolean
        Return m_Zeilen = m_Spalten
    End Function

    Public Function GleicheGroesse(b As Matrix) As Boolean
        Return m_Zeilen = b.Zeilen And m_Spalten = b.Spalten
    End Function

    Public Function KannMultiplizieren(b As Matrix) As Boolean
        Return m_Spalten = b.Zeilen
    End Function

    ' ---------- Rechenmethoden ----------

    ' A + B
    Public Function Addieren(b As Matrix) As Matrix
        Dim ergebnis As Matrix = New Matrix("(" & m_Name & "+" & b.Name & ")", m_Zeilen, m_Spalten)
        Dim z As Integer
        Dim s As Integer
        For z = 0 To m_Zeilen - 1
            For s = 0 To m_Spalten - 1
                ergebnis.SetzeWert(z, s, m_Werte(z, s) + b.HoleWert(z, s))
            Next
        Next
        Return ergebnis
    End Function

    ' A - B
    Public Function Subtrahieren(b As Matrix) As Matrix
        Dim ergebnis As Matrix = New Matrix("(" & m_Name & "-" & b.Name & ")", m_Zeilen, m_Spalten)
        Dim z As Integer
        Dim s As Integer
        For z = 0 To m_Zeilen - 1
            For s = 0 To m_Spalten - 1
                ergebnis.SetzeWert(z, s, m_Werte(z, s) - b.HoleWert(z, s))
            Next
        Next
        Return ergebnis
    End Function

    ' Faktor · A
    Public Function MalZahl(faktor As Double) As Matrix
        Dim ergebnis As Matrix = New Matrix(faktor & "·" & m_Name, m_Zeilen, m_Spalten)
        Dim z As Integer
        Dim s As Integer
        For z = 0 To m_Zeilen - 1
            For s = 0 To m_Spalten - 1
                ergebnis.SetzeWert(z, s, faktor * m_Werte(z, s))
            Next
        Next
        Return ergebnis
    End Function

    ' A · B  (Zeile mal Spalte)
    Public Function Multiplizieren(b As Matrix) As Matrix
        Dim ergebnis As Matrix = New Matrix("(" & m_Name & "·" & b.Name & ")", m_Zeilen, b.Spalten)
        Dim z As Integer
        Dim s As Integer
        Dim k As Integer
        Dim summe As Double
        For z = 0 To m_Zeilen - 1
            For s = 0 To b.Spalten - 1
                summe = 0
                For k = 0 To m_Spalten - 1
                    summe = summe + m_Werte(z, k) * b.HoleWert(k, s)
                Next
                ergebnis.SetzeWert(z, s, summe)
            Next
        Next
        Return ergebnis
    End Function

    ' Aᵀ  (Zeilen werden Spalten)
    Public Function Transponieren() As Matrix
        Dim ergebnis As Matrix = New Matrix(m_Name & "ᵀ", m_Spalten, m_Zeilen)
        Dim z As Integer
        Dim s As Integer
        For z = 0 To m_Zeilen - 1
            For s = 0 To m_Spalten - 1
                ergebnis.SetzeWert(s, z, m_Werte(z, s))
            Next
        Next
        Return ergebnis
    End Function

    ' Matrix ohne eine Zeile und eine Spalte
    Public Function Untermatrix(ohneZeile As Integer, ohneSpalte As Integer) As Matrix
        Dim ergebnis As Matrix = New Matrix("U", m_Zeilen - 1, m_Spalten - 1)
        Dim z As Integer
        Dim s As Integer
        Dim neueZeile As Integer = 0
        Dim neueSpalte As Integer
        For z = 0 To m_Zeilen - 1
            If z <> ohneZeile Then
                neueSpalte = 0
                For s = 0 To m_Spalten - 1
                    If s <> ohneSpalte Then
                        ergebnis.SetzeWert(neueZeile, neueSpalte, m_Werte(z, s))
                        neueSpalte = neueSpalte + 1
                    End If
                Next
                neueZeile = neueZeile + 1
            End If
        Next
        Return ergebnis
    End Function

    ' +1 oder -1 (Schachbrett-Muster)
    Private Function Vorzeichen(z As Integer, s As Integer) As Double
        If (z + s) Mod 2 = 0 Then
            Return 1
        Else
            Return -1
        End If
    End Function

    ' ---------- Eigenschaft Determinante (nur lesen) ----------
    ' Wird bei jedem Lesen neu berechnet, ist also immer aktuell.
    ' Nur für quadratische Matrizen sinnvoll (vorher IstQuadratisch prüfen).
    Public ReadOnly Property Determinante() As Double
        Get
            Return BerechneDeterminante()
        End Get
    End Property

    ' det(A): Entwicklung nach der ersten Zeile
    Private Function BerechneDeterminante() As Double
        Dim s As Integer
        Dim summe As Double = 0

        If m_Zeilen = 1 Then
            Return m_Werte(0, 0)
        End If

        If m_Zeilen = 2 Then
            Return m_Werte(0, 0) * m_Werte(1, 1) - m_Werte(0, 1) * m_Werte(1, 0)
        End If

        For s = 0 To m_Spalten - 1
            summe = summe + Vorzeichen(0, s) * m_Werte(0, s) * Untermatrix(0, s).Determinante
        Next
        Return summe
    End Function

    ' A⁻¹ = Adjunkte / det(A)
    Public Function Inverse() As Matrix
        Dim ergebnis As Matrix = New Matrix(m_Name & "⁻¹", m_Zeilen, m_Spalten)
        Dim det As Double = Determinante
        Dim z As Integer
        Dim s As Integer

        If m_Zeilen = 1 Then
            ergebnis.SetzeWert(0, 0, 1 / m_Werte(0, 0))
            Return ergebnis
        End If

        For z = 0 To m_Zeilen - 1
            For s = 0 To m_Spalten - 1
                ' Achtung: Zeile und Spalte vertauscht (transponiert)
                ergebnis.SetzeWert(s, z, Vorzeichen(z, s) * Untermatrix(z, s).Determinante / det)
            Next
        Next
        Return ergebnis
    End Function

End Class
