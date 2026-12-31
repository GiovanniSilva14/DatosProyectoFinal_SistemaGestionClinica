Imports System.Data
Imports System.Data.SqlClient

Public Class frmLogin

    Private Const MAXIMO_INTENTOS As Integer = 5
    Private intentosFallidos As Integer = 0

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtUsuario.Clear()
        txtClave.Clear()

        ' Oculta la contraseña mientras el usuario la escribe.
        txtClave.UseSystemPasswordChar = True

        ' Permite aceptar con Enter y cancelar con Escape.
        Me.AcceptButton = cmdAceptar
        Me.CancelButton = cmdCancelar

        txtUsuario.Focus()
    End Sub

    Private Sub IngresoAlSistema(sender As Object, e As EventArgs) Handles cmdAceptar.Click

        Dim nombreUsuario As String = txtUsuario.Text.Trim()
        Dim claveIngresada As String = txtClave.Text

        If String.IsNullOrWhiteSpace(nombreUsuario) Then
            MessageBox.Show("Falta ingresar el usuario.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtUsuario.Focus()
            Exit Sub
        End If

        If nombreUsuario.Length > 50 Then
            MessageBox.Show("El usuario no puede superar 50 caracteres.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtUsuario.Focus()
            Exit Sub
        End If

        If String.IsNullOrEmpty(claveIngresada) Then
            MessageBox.Show("Falta ingresar la contraseña.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtClave.Focus()
            Exit Sub
        End If

        Try
            Dim rol As String = Nothing
            Me.UseWaitCursor = True

            If ValidarCredenciales(nombreUsuario, claveIngresada, rol) Then
                intentosFallidos = 0
                vUsuarioRol = rol
                txtClave.Clear()
                Me.DialogResult = DialogResult.OK
                Me.Close()
            Else
                RegistrarIntentoIncorrecto()
            End If

        Catch ex As SqlException
            MessageBox.Show("No se pudo validar el usuario." & vbCrLf &
                            "Verifique la conexión con SQL Server." & vbCrLf & vbCrLf &
                            ex.Message,
                            "Error de conexión",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As System.Configuration.ConfigurationErrorsException
            MessageBox.Show(ex.Message, "Error de configuración",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Me.UseWaitCursor = False
        End Try
    End Sub

    ' El hash se compara en la aplicación: la clave escrita nunca se envía a la base de datos.
    Private Function ValidarCredenciales(nombre As String, clave As String, ByRef rol As String) As Boolean
        Using cn As New SqlConnection(cnClinica)
            cn.Open()

            Dim codigo As String
            Dim hashGuardado As String

            Using coCredencial As New SqlCommand("Seguridad.spUsuariosObtenerCredencial", cn)
                coCredencial.CommandType = CommandType.StoredProcedure
                coCredencial.Parameters.Add("@UsuariosNombre", SqlDbType.NVarChar, 50).Value = nombre

                Using lector As SqlDataReader = coCredencial.ExecuteReader()
                    If Not lector.Read() Then Return False
                    codigo = lector("UsuariosCodigo").ToString()
                    hashGuardado = lector("UsuariosClave").ToString()
                    rol = lector("UsuariosRol").ToString().Trim()
                End Using
            End Using

            If Not ServicioClaves.Verificar(clave, hashGuardado) Then Return False

            Using coAcceso As New SqlCommand("Seguridad.spUsuariosRegistrarAcceso", cn)
                coAcceso.CommandType = CommandType.StoredProcedure
                coAcceso.Parameters.Add("@UsuariosCodigo", SqlDbType.NChar, 7).Value = codigo
                coAcceso.ExecuteNonQuery()
            End Using

            Return True
        End Using
    End Function

    Private Sub RegistrarIntentoIncorrecto()
        intentosFallidos += 1
        txtClave.Clear()

        If intentosFallidos >= MAXIMO_INTENTOS Then
            MessageBox.Show("Se alcanzó el máximo de intentos permitidos.",
                            "Acceso bloqueado",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)

            cmdAceptar.Enabled = False
            txtUsuario.Enabled = False
            txtClave.Enabled = False
        Else
            Dim intentosRestantes As Integer = MAXIMO_INTENTOS - intentosFallidos

            ' No se informa cuál de los dos datos es incorrecto.
            MessageBox.Show("Usuario o contraseña incorrectos." & vbCrLf &
                            "Intentos restantes: " & intentosRestantes.ToString(),
                            "Acceso denegado",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)

            txtClave.Focus()
        End If
    End Sub

    Private Sub Cancelar(sender As Object, e As EventArgs) Handles cmdCancelar.Click
        txtClave.Clear()
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
