''' <summary>Reglas de importes compartidas por facturas y boletas.</summary>
Public Module ReglasComprobantes

    Public Function TotalEsCorrecto(subtotal As Decimal, igv As Decimal, total As Decimal) As Boolean
        Return Math.Round(total, 2) = Math.Round(subtotal + igv, 2)
    End Function

    Public Function ImporteEsCorrecto(cantidad As Decimal, precio As Decimal, importe As Decimal) As Boolean
        Return Math.Round(importe, 2) = Math.Round(cantidad * precio, 2)
    End Function

End Module
