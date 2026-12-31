Imports System.Globalization
Imports System.Security.Cryptography

''' <summary>
''' Genera y verifica claves con PBKDF2-HMAC-SHA512 y una sal aleatoria por usuario.
''' Formato guardado: PBKDF2-SHA512$iteraciones$sal$hash (sal y hash en Base64).
''' </summary>
Public Module ServicioClaves

    Public Const LongitudMinima As Integer = 8

    Private Const Prefijo As String = "PBKDF2-SHA512"
    Private Const Iteraciones As Integer = 210000
    Private Const IteracionesMaximas As Integer = 2000000
    Private Const BytesSal As Integer = 16
    Private Const BytesHash As Integer = 32

    Public Function CrearHash(clave As String) As String
        If String.IsNullOrEmpty(clave) Then
            Throw New ArgumentException("La clave no puede estar vacía.", NameOf(clave))
        End If

        Dim sal(BytesSal - 1) As Byte
        Using generador As RandomNumberGenerator = RandomNumberGenerator.Create()
            generador.GetBytes(sal)
        End Using

        Return String.Join("$", Prefijo,
                           Iteraciones.ToString(CultureInfo.InvariantCulture),
                           Convert.ToBase64String(sal),
                           Convert.ToBase64String(Derivar(clave, sal, Iteraciones)))
    End Function

    ''' <summary>Devuelve False si la clave no coincide o si el valor guardado no tiene el formato esperado.</summary>
    Public Function Verificar(clave As String, almacenado As String) As Boolean
        If String.IsNullOrEmpty(clave) OrElse String.IsNullOrEmpty(almacenado) Then Return False

        Dim partes As String() = almacenado.Trim().Split("$"c)
        If partes.Length <> 4 OrElse partes(0) <> Prefijo Then Return False

        Dim vueltas As Integer
        If Not Integer.TryParse(partes(1), NumberStyles.None, CultureInfo.InvariantCulture, vueltas) OrElse
           vueltas < 1 OrElse vueltas > IteracionesMaximas Then Return False

        Dim sal As Byte()
        Dim esperado As Byte()
        Try
            sal = Convert.FromBase64String(partes(2))
            esperado = Convert.FromBase64String(partes(3))
        Catch ex As FormatException
            Return False
        End Try

        If sal.Length <> BytesSal OrElse esperado.Length <> BytesHash Then Return False

        Return SonIguales(esperado, Derivar(clave, sal, vueltas))
    End Function

    Private Function Derivar(clave As String, sal As Byte(), vueltas As Integer) As Byte()
        Using pbkdf2 As New Rfc2898DeriveBytes(clave, sal, vueltas, HashAlgorithmName.SHA512)
            Return pbkdf2.GetBytes(BytesHash)
        End Using
    End Function

    ' Recorre siempre todos los bytes para no revelar en qué posición difieren.
    Private Function SonIguales(a As Byte(), b As Byte()) As Boolean
        Dim diferencia As Integer = a.Length Xor b.Length
        For i As Integer = 0 To Math.Min(a.Length, b.Length) - 1
            diferencia = diferencia Or (a(i) Xor b(i))
        Next
        Return diferencia = 0
    End Function

End Module
