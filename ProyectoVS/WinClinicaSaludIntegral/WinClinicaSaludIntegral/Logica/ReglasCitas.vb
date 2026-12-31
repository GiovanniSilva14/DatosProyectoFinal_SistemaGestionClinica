Imports System.Globalization

Public Module ReglasCitas

    Private ReadOnly FormatosHora As String() = {"h\:mm", "hh\:mm", "h\:mm\:ss", "hh\:mm\:ss"}

    ''' <summary>Acepta horas de 24 h, por ejemplo 8:30, 08:30 o 08:30:00.</summary>
    Public Function IntentarLeerHora(texto As String, ByRef hora As TimeSpan) As Boolean
        If texto Is Nothing Then Return False
        Return TimeSpan.TryParseExact(texto.Trim(), FormatosHora, CultureInfo.InvariantCulture, hora)
    End Function

End Module
