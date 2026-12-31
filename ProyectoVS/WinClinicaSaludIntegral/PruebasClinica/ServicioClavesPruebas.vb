Imports Microsoft.VisualStudio.TestTools.UnitTesting

<TestClass>
Public Class ServicioClavesPruebas

    <TestMethod>
    Public Sub ClaveCorrecta_SeAcepta_YLaIncorrectaNo()
        Dim hash As String = ServicioClaves.CrearHash("Clave@123")

        Assert.IsTrue(ServicioClaves.Verificar("Clave@123", hash))
        Assert.IsFalse(ServicioClaves.Verificar("clave@123", hash))
        Assert.IsFalse(ServicioClaves.Verificar("Clave@123 ", hash))
    End Sub

    ' Antes una clave con ñ o tilde no permitía iniciar sesión.
    <TestMethod>
    Public Sub ClaveConEnieYTilde_SeAcepta()
        Dim hash As String = ServicioClaves.CrearHash("Contraseñá1")
        Assert.IsTrue(ServicioClaves.Verificar("Contraseñá1", hash))
        Assert.IsFalse(ServicioClaves.Verificar("Contrasena1", hash))
    End Sub

    <TestMethod>
    Public Sub MismaClave_ProduceHashesDistintos_YCabeEnLaColumna()
        Dim uno As String = ServicioClaves.CrearHash("Clave@123")
        Dim dos As String = ServicioClaves.CrearHash("Clave@123")

        Assert.AreNotEqual(uno, dos)
        Assert.IsFalse(uno.Contains("Clave@123"))
        Assert.IsTrue(uno.Length <= 100, "UsuariosClave es nvarchar(100)")
    End Sub

    <DataTestMethod>
    <DataRow("")>
    <DataRow("Clave@123")>
    <DataRow("0e7517141fb53f21ee439b355b5a1d0a")>
    <DataRow("PBKDF2-SHA512$0$AAAA$AAAA")>
    <DataRow("PBKDF2-SHA512$210000$no-base64$AAAA")>
    <DataRow("PBKDF2-SHA512$210000$AAAA$")>
    Public Sub ValorGuardadoInvalido_SeRechaza(almacenado As String)
        Assert.IsFalse(ServicioClaves.Verificar("Clave@123", almacenado))
    End Sub

    <TestMethod>
    Public Sub ClaveVacia_NoSeAcepta()
        Assert.IsFalse(ServicioClaves.Verificar("", ServicioClaves.CrearHash("Clave@123")))
        Assert.ThrowsException(Of ArgumentException)(Sub() ServicioClaves.CrearHash(""))
    End Sub

End Class
