Imports System.Data
Imports System.Data.SqlClient
Imports Microsoft.VisualStudio.TestTools.UnitTesting

''' <summary>
''' Pruebas opcionales contra una BDClinica instalada. Defina la variable de entorno
''' CLINICA_PRUEBAS_CN con la cadena de conexión. Cada prueba revierte sus cambios.
''' </summary>
<TestClass>
Public Class BaseDatosPruebas

    Private cn As SqlConnection
    Private tx As SqlTransaction

    <TestInitialize>
    Public Sub Abrir()
        Dim cadena As String = Environment.GetEnvironmentVariable("CLINICA_PRUEBAS_CN")
        If String.IsNullOrWhiteSpace(cadena) Then Assert.Inconclusive("CLINICA_PRUEBAS_CN no está definida.")

        cn = New SqlConnection(cadena)
        cn.Open()
        tx = cn.BeginTransaction()
    End Sub

    <TestCleanup>
    Public Sub Revertir()
        If tx IsNot Nothing AndAlso tx.Connection IsNot Nothing Then tx.Rollback()
        If cn IsNot Nothing Then cn.Dispose()
    End Sub

    Private Function Procedimiento(nombre As String, ParamArray valores As Object()) As SqlCommand
        Dim co As New SqlCommand(nombre, cn, tx) With {.CommandType = CommandType.StoredProcedure}
        For i As Integer = 0 To valores.Length - 1 Step 2
            co.Parameters.AddWithValue(CStr(valores(i)), valores(i + 1))
        Next
        Return co
    End Function

    Private Function Escalar(sql As String) As Object
        Using co As New SqlCommand(sql, cn, tx)
            Return co.ExecuteScalar()
        End Using
    End Function

    <TestMethod>
    Public Sub Recetas_SePuedenRegistrarYEditar()
        Procedimiento("Atenciones.spRecetaInsertarRegistro",
                      "@RecetaCodigo", "REC9999", "@HistoriaClinicaCodigo", "HCL0001", "@MedicosCodigo", "MED0001",
                      "@RecetaCategoriasCodigo", "RCA0001", "@RecetaFecha", Date.Today, "@RecetaDiagnostico", "Prueba",
                      "@RecetaIndicaciones", "Prueba", "@RecetaObservaciones", "", "@RecetaEstado", "A").ExecuteNonQuery()
        Procedimiento("Atenciones.spRecetaEditarRegistro",
                      "@RecetaCodigo", "REC9999", "@HistoriaClinicaCodigo", "HCL0001", "@MedicosCodigo", "MED0001",
                      "@RecetaCategoriasCodigo", "RCA0001", "@RecetaFecha", Date.Today, "@RecetaDiagnostico", "Editada",
                      "@RecetaIndicaciones", "Prueba", "@RecetaObservaciones", "").ExecuteNonQuery()

        Assert.AreEqual("Editada", Escalar("select RecetaDiagnostico from Atenciones.Receta where RecetaCodigo = 'REC9999'"))
    End Sub

    <TestMethod>
    Public Sub Citas_NoPermitenDosActivasParaElMismoMedicoYHora()
        Dim insertar = Function(codigo As String) Procedimiento("Atenciones.spCitasInsertarRegistro",
                "@CitasCodigo", codigo, "@PacientesCodigo", "PAC0001", "@MedicosCodigo", "MED0001",
                "@ConsultoriosCodigo", "CON0001", "@CitasFecha", New Date(2099, 1, 1), "@CitasHora", New TimeSpan(8, 30, 0),
                "@CitasMotivo", "Prueba", "@CitasCondiciones", "Ninguna", "@CitasEstado", "A").ExecuteNonQuery()

        insertar("CIT9998")
        Procedimiento("Atenciones.spCitasEliminarRegistro", "@CitasCodigo", "CIT9998").ExecuteNonQuery()
        insertar("CIT9999") ' La cancelada libera el horario.

        Dim ex As SqlException = Assert.ThrowsException(Of SqlException)(
            Sub() Procedimiento("Atenciones.spCitasRecuperarRegistro", "@CitasCodigo", "CIT9998").ExecuteNonQuery())
        StringAssert.Contains(ex.Message, "CitasMedicoFechaHoraUQ")
    End Sub

    <TestMethod>
    Public Sub Usuarios_EditarSinClaveConservaLaActual()
        Const consulta As String = "select UsuariosClave from Seguridad.Usuarios where UsuariosCodigo = 'USU0002'"
        Dim antes As Object = Escalar(consulta)

        Procedimiento("Seguridad.spUsuariosEditarRegistro", "@UsuariosCodigo", "USU0002", "@UsuariosNombre", "recepcion1",
                      "@UsuariosClave", DBNull.Value, "@UsuariosRol", "Recepcionista",
                      "@UsuariosUltimoAcceso", Date.Now).ExecuteNonQuery()

        Assert.AreEqual(antes, Escalar(consulta))
    End Sub

    <TestMethod>
    Public Sub Usuarios_LaBaseRechazaClavesEnTextoPlano()
        Assert.ThrowsException(Of SqlException)(
            Sub() Procedimiento("Seguridad.spUsuariosInsertarRegistro", "@UsuariosCodigo", "USU9999", "@UsuariosNombre", "prueba",
                                "@UsuariosClave", "Clave@123", "@UsuariosRol", "Usuario",
                                "@UsuariosUltimoAcceso", Date.Now, "@UsuariosEstado", "A").ExecuteNonQuery())
    End Sub

    <TestMethod>
    Public Sub Claves_NoApareceEnListadosNiEnElHistorial()
        For Each nombre As String In {"Seguridad.spUsuariosListaSinBorrados", "Seguridad.spUsuariosListaBorrados"}
            Using lector As SqlDataReader = Procedimiento(nombre).ExecuteReader()
                For i As Integer = 0 To lector.FieldCount - 1
                    Assert.AreNotEqual("UsuariosClave", lector.GetName(i), nombre)
                Next
            End Using
        Next

        Assert.AreEqual(0, CInt(Escalar("select count(*) from sys.columns where name = 'UsuariosClave' " &
                                        "and object_id = object_id('Seguridad.UsuariosHistorial')")))
    End Sub

End Class
