''' <summary>Reglas de acceso según el rol del usuario que inició sesión.</summary>
Public Module Permisos

    Public Const RolAdministrador As String = "Administrador"

    Public Function PuedeAdministrarUsuarios(rol As String) As Boolean
        Return rol IsNot Nothing AndAlso
               String.Equals(rol.Trim(), RolAdministrador, StringComparison.OrdinalIgnoreCase)
    End Function

End Module
