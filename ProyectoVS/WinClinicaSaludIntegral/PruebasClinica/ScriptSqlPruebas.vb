Imports System.IO
Imports System.Text.RegularExpressions
Imports Microsoft.VisualStudio.TestTools.UnitTesting

''' <summary>Comprueba que el código y el script SQL sean coherentes, sin necesitar una base de datos.</summary>
<TestClass>
Public Class ScriptSqlPruebas

    Private Shared raiz As String
    Private Shared script As String

    <ClassInitialize>
    Public Shared Sub Preparar(contexto As TestContext)
        Dim carpeta As New DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory)
        While carpeta IsNot Nothing AndAlso Not Directory.Exists(Path.Combine(carpeta.FullName, "ScriptDBClinica"))
            carpeta = carpeta.Parent
        End While

        Assert.IsNotNull(carpeta, "No se encontró la carpeta ScriptDBClinica.")
        raiz = carpeta.FullName
        script = File.ReadAllText(Directory.GetFiles(Path.Combine(raiz, "ScriptDBClinica"), "*.sql").Single())
    End Sub

    ' Recetas no se podía guardar porque llamaba a un procedimiento inexistente.
    <TestMethod>
    Public Sub TodoProcedimientoLlamado_ExisteEnElScript()
        Dim definidos As New HashSet(Of String)(
            Regex.Matches(script, "create or alter procedure\s+(\w+\.\w+)", RegexOptions.IgnoreCase).
                Cast(Of Match)().Select(Function(m) m.Groups(1).Value), StringComparer.OrdinalIgnoreCase)

        Dim formularios As String = Path.Combine(raiz, "ProyectoVS", "WinClinicaSaludIntegral",
                                                 "WinClinicaSaludIntegral", "Formularios")
        Dim llamadas As Integer = 0
        Dim faltantes As New List(Of String)

        For Each archivo As String In Directory.GetFiles(formularios, "*.vb", SearchOption.AllDirectories)
            For Each m As Match In Regex.Matches(File.ReadAllText(archivo), """((?:Atenciones|Seguridad)\.sp\w+)""")
                llamadas += 1
                If Not definidos.Contains(m.Groups(1).Value) Then
                    faltantes.Add(Path.GetFileName(archivo) & " -> " & m.Groups(1).Value)
                End If
            Next
        Next

        Assert.IsTrue(llamadas > 100, "Se esperaban más llamadas: " & llamadas)
        Assert.AreEqual(0, faltantes.Count, String.Join("; ", faltantes))
    End Sub

    <TestMethod>
    Public Sub UsuariosDeDemostracion_TienenHashYSalPropios()
        Dim claves As List(Of String) =
            Regex.Matches(script, "\('USU\d{4}','\w+','([^']+)'").Cast(Of Match)().
                Select(Function(m) m.Groups(1).Value).ToList()

        Assert.AreEqual(40, claves.Count)
        Assert.IsTrue(claves.All(Function(c) c.StartsWith("PBKDF2-SHA512$", StringComparison.Ordinal)))
        Assert.AreEqual(40, claves.Select(Function(c) c.Split("$"c)(2)).Distinct().Count())
        Assert.IsTrue(ServicioClaves.Verificar("Admin@123", claves(0)))
    End Sub

    <DataTestMethod>
    <DataRow("FAC", "FAD", 100)>
    <DataRow("BOL", "BOD", 150)>
    Public Sub Comprobantes_CuadranConSusDetalles(cabecera As String, detalle As String, esperados As Integer)
        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture
        Dim sumas As New Dictionary(Of String, Decimal)

        For Each m As Match In Regex.Matches(script, "\('" & detalle & "\d{4}','(\w+)','[^']*',(\d+),([\d.]+),([\d.]+),")
            Dim importe As Decimal = Decimal.Parse(m.Groups(4).Value, inv)
            Assert.IsTrue(ReglasComprobantes.ImporteEsCorrecto(Decimal.Parse(m.Groups(2).Value, inv),
                                                               Decimal.Parse(m.Groups(3).Value, inv), importe), m.Value)
            Dim previa As Decimal = 0D
            sumas.TryGetValue(m.Groups(1).Value, previa)
            sumas(m.Groups(1).Value) = previa + importe
        Next

        Dim filas As MatchCollection =
            Regex.Matches(script, "\('(" & cabecera & "\d{4})','PAC\d{4}','EMP\d{4}','[^']*',([\d.]+),([\d.]+),([\d.]+),")
        Assert.AreEqual(esperados, filas.Count)

        For Each m As Match In filas
            Dim subtotal As Decimal = Decimal.Parse(m.Groups(2).Value, inv)
            Assert.AreEqual(sumas(m.Groups(1).Value), subtotal, m.Value)
            Assert.IsTrue(ReglasComprobantes.TotalEsCorrecto(subtotal, Decimal.Parse(m.Groups(3).Value, inv),
                                                             Decimal.Parse(m.Groups(4).Value, inv)), m.Value)
        Next
    End Sub

End Class
