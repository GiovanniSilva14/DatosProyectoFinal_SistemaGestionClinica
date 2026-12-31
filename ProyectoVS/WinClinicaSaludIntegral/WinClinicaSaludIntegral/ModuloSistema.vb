Module ModuloSistema
    ' Cadena de conexión: se define en App.config (connectionStrings, "BDClinica")
    Public ReadOnly Property cnClinica As String
        Get
            Dim conexion = System.Configuration.ConfigurationManager.ConnectionStrings("BDClinica")
            If conexion Is Nothing OrElse String.IsNullOrWhiteSpace(conexion.ConnectionString) Then
                Throw New System.Configuration.ConfigurationErrorsException(
                    "Falta la cadena de conexión ""BDClinica"" en el archivo de configuración.")
            End If
            Return conexion.ConnectionString
        End Get
    End Property

    ' Rol del usuario que inició sesión
    Public vUsuarioRol As String = ""

    ' Variable para recuperación de Pacientes 
    Public vPacienteRecuperado As Integer = 0

    ' Variable para recuperación de Citas
    Public vCitaRecuperada As Integer = 0

    ' Variable para recuperación de Historia Clinica
    Public vHistoriaClinicaRecuperada As Integer = 0

    ' Variable para recuperación de Receta
    Public vRecetaRecuperada As Integer = 0

    ' Variable para recuperación de Factura 
    Public vFacturaRecuperada As Integer = 0

    ' Variable para recuperación de Boleta
    Public vBoletaRecuperada As Integer = 0

    ' Variable para recuperación de Farmacia
    Public vFarmaciaRecuperada As Integer = 0

    ' Variable para recuperación de Medico
    Public vMedicoRecuperado As Integer = 0

    ' Variable para recuperación de Especialidad
    Public vEspecialidadRecuperada As Integer = 0

    ' Variable para recuperación de Consultorio
    Public vConsultorioRecuperado As Integer = 0

    ' Variable para recuperación de Medicamento
    Public vMedicamentoRecuperado As Integer = 0

    ' Variable para recuperación de Receta Laboratorio
    Public vRecetaLaboratorioRecuperado As Integer = 0

    ' Variable para recuperación de Distribuidora
    Public vDistribuidoraRecuperada As Integer = 0

    ' Variable para recuperación de Empleado
    Public vEmpleadoRecuperado As Integer = 0

    ' Variable para recuperación de Receta Categoria
    Public vRecetaCategoriaRecuperada As Integer = 0

    ' Variable para recuperación de Factura Detalle
    Public vFacturaDetalleRecuperado As Integer = 0

    ' Variable para recuperación de Boleta Detalle
    Public vBoletaDetalleRecuperado As Integer = 0

    ' Variable para recuperación de Usuario
    Public vUsuarioRecuperado As Integer = 0

    ' Variable para recuperación de Usuario Empleado
    Public vUsuarioEmpleadoRecuperado As Integer = 0

    ' Variable para recuperación de Usuario Medico
    Public vUsuarioMedicoRecuperado As Integer = 0

End Module
