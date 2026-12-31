Imports Microsoft.VisualStudio.TestTools.UnitTesting

<TestClass>
Public Class ReglasPruebas

    <DataTestMethod>
    <DataRow("8:30", 8, 30)>
    <DataRow("08:30", 8, 30)>
    <DataRow(" 23:59:00 ", 23, 59)>
    <DataRow("0:00", 0, 0)>
    Public Sub HoraValida_SeLee(texto As String, horas As Integer, minutos As Integer)
        Dim hora As TimeSpan
        Assert.IsTrue(ReglasCitas.IntentarLeerHora(texto, hora))
        Assert.AreEqual(New TimeSpan(horas, minutos, 0), hora)
    End Sub

    <DataTestMethod>
    <DataRow(Nothing)>
    <DataRow("")>
    <DataRow("abc")>
    <DataRow("10")>
    <DataRow("24:00")>
    <DataRow("08:60")>
    <DataRow("-08:30")>
    Public Sub HoraInvalida_SeRechaza(texto As String)
        Dim hora As TimeSpan
        Assert.IsFalse(ReglasCitas.IntentarLeerHora(texto, hora))
    End Sub

    <TestMethod>
    Public Sub TotalDelComprobante_EsSubtotalMasIgv()
        Assert.IsTrue(ReglasComprobantes.TotalEsCorrecto(100D, 18D, 118D))
        Assert.IsFalse(ReglasComprobantes.TotalEsCorrecto(100D, 18D, 118.01D))
    End Sub

    <TestMethod>
    Public Sub ImporteDelDetalle_EsCantidadPorPrecio()
        Assert.IsTrue(ReglasComprobantes.ImporteEsCorrecto(3D, 2.5D, 7.5D))
        Assert.IsFalse(ReglasComprobantes.ImporteEsCorrecto(3D, 2.5D, 7D))
    End Sub

    <TestMethod>
    Public Sub SoloElAdministrador_GestionaUsuarios()
        Assert.IsTrue(Permisos.PuedeAdministrarUsuarios("Administrador"))
        Assert.IsTrue(Permisos.PuedeAdministrarUsuarios(" administrador "))

        For Each rol As String In {"Medico", "Recepcionista", "TI", "Usuario", "", Nothing}
            Assert.IsFalse(Permisos.PuedeAdministrarUsuarios(rol), "Rol: " & rol)
        Next
    End Sub

End Class
