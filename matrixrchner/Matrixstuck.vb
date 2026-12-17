' ============================================================
'  Klasse MatrixStack
'  Eigener Stapel (LIFO: Last In, First Out) mit einem Array
'  Push = oben drauflegen, Pop = oben wegnehmen, Peek = oben ansehen
' ============================================================
Public Class MatrixStack

    Private m_Elemente(9) As Matrix   ' Platz für 10, wird bei Bedarf größer
    Private m_Anzahl As Integer

    Public Sub New()
        m_Anzahl = 0
    End Sub

    Public ReadOnly Property Anzahl() As Integer
        Get
            Return m_Anzahl
        End Get
    End Property

    Public Function IstLeer() As Boolean
        Return m_Anzahl = 0
    End Function

    ' Push: neue Matrix oben drauflegen
    Public Sub Push(element As Matrix)
        If m_Anzahl = m_Elemente.Length Then
            ReDim Preserve m_Elemente(m_Elemente.Length * 2 - 1)
        End If
        m_Elemente(m_Anzahl) = element
        m_Anzahl = m_Anzahl + 1
    End Sub

    ' Pop: oberste Matrix wegnehmen und zurückgeben
    Public Function Pop() As Matrix
        Dim oben As Matrix = Nothing
        If m_Anzahl > 0 Then
            m_Anzahl = m_Anzahl - 1
            oben = m_Elemente(m_Anzahl)
            m_Elemente(m_Anzahl) = Nothing
        End If
        Return oben
    End Function

    ' Peek: oberste Matrix ansehen (bleibt im Stack)
    Public Function Peek() As Matrix
        If m_Anzahl = 0 Then
            Return Nothing
        End If
        Return m_Elemente(m_Anzahl - 1)
    End Function

    ' Matrix an Position index (0 = unten, Anzahl-1 = oben)
    Public Function HoleElement(index As Integer) As Matrix
        Return m_Elemente(index)
    End Function

    Public Sub Leeren()
        Dim i As Integer
        For i = 0 To m_Anzahl - 1
            m_Elemente(i) = Nothing
        Next
        m_Anzahl = 0
    End Sub

End Class