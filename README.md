# Sistema de Gestión de Clínica

Aplicación de escritorio para registrar pacientes, citas, historias clínicas, recetas y comprobantes de una clínica ficticia, «Clínica Salud Integral S.A.C.».

**VB.NET · Windows Forms · .NET Framework 4.7.2 · SQL Server · ADO.NET**

> Proyecto académico grupal de 5.º ciclo de Ingeniería de Sistemas (2026), desarrollado principalmente por mí. Después lo revisé para corregir errores y mejorar la seguridad, sin cambiar la tecnología original. Todos los pacientes, médicos y empleados son datos ficticios.

![Pantalla principal](docs/capturas/principal.png)

**[Instalación](#instalación)** · **[Documentación técnica y proceso](docs/DOCUMENTACION.md)** · **[Pruebas](#pruebas)** · **[Limitaciones](#limitaciones-conocidas)**

## El problema

Cuando una clínica guarda pacientes, citas, recetas y pagos en registros separados, es difícil encontrar la información y mantenerla coherente. El sistema la reúne en una sola base de datos relacional y conserva un historial de cambios.

## Funciones

| Módulo | Qué permite registrar |
|---|---|
| Movimiento | Pacientes, citas, historias clínicas, recetas, facturas, boletas y farmacia |
| Servicios | Médicos, especialidades, consultorios, medicamentos, laboratorios de receta y distribuidoras |
| Mantenimiento | Empleados, categorías de receta y detalles de factura y boleta |
| Seguridad | Usuarios y su relación con empleados y médicos |

- Cada módulo permite agregar, editar, eliminar y recuperar registros. La eliminación es lógica: cambia el estado y no borra la fila.
- Los triggers guardan en tablas de historial qué cambió, cuándo y con qué usuario de SQL Server.
- La base impide dos citas activas del mismo médico en la misma fecha y hora.
- Solo el rol Administrador ve las pantallas de gestión de usuarios.

### Capturas

| Inicio de sesión | Citas |
|---|---|
| ![Inicio de sesión](docs/capturas/login.png) | ![Citas](docs/capturas/citas.png) |
| **Recetas** | **Usuarios** |
| ![Recetas](docs/capturas/recetas.png) | ![Usuarios](docs/capturas/usuarios.png) |

## Arquitectura

```mermaid
flowchart LR
    F["Formularios WinForms"] --> L["Logica/<br/>claves, permisos y reglas"]
    F -->|"ADO.NET con parámetros"| P["Procedimientos almacenados"]
    P --> T["Tablas<br/>Atenciones y Seguridad"]
    T -->|"triggers"| H["Tablas de historial"]
```

- Los formularios llaman directamente a los procedimientos almacenados; no hay una capa de datos separada.
- `Logica/` contiene las reglas que se pueden probar sin abrir la interfaz.
- Las claves se guardan con PBKDF2-HMAC-SHA512, 210 000 iteraciones y una sal aleatoria por usuario. No se muestran en pantalla ni se copian al historial.

```text
ProyectoVS/WinClinicaSaludIntegral/
├── WinClinicaSaludIntegral/   Aplicación
│   ├── Formularios/           Pantallas por módulo
│   └── Logica/                Claves, permisos y reglas
└── PruebasClinica/            Pruebas automáticas (MSTest)
ScriptDBClinica/               Script completo de la base de datos
Informe/                       Informe académico original
docs/                          Documentación técnica y capturas
```

### Diagrama entidad-relación

Se muestran las 20 tablas principales con sus claves. Cada una tiene además una tabla de historial.

```mermaid
erDiagram
    Pacientes ||--o| HistoriaClinica : tiene
    Pacientes ||--o{ Citas : solicita
    Pacientes ||--o{ Factura : recibe
    Pacientes ||--o{ Boleta : recibe
    Especialidades ||--o{ Medicos : agrupa
    Consultorios ||--o{ Medicos : asigna
    Consultorios ||--o{ Citas : ocupa
    Medicos ||--o{ Citas : atiende
    Medicos ||--o{ Receta : emite
    HistoriaClinica ||--o{ Receta : contiene
    RecetaCategorias ||--o{ Receta : clasifica
    Receta ||--o{ RecetaLaboratorios : incluye
    Receta ||--o{ Farmacia : genera
    Medicamentos ||--o{ Farmacia : entrega
    Distribuidoras ||--o{ Medicamentos : provee
    Empleados ||--o{ Factura : registra
    Empleados ||--o{ Boleta : registra
    Factura ||--o{ FacturaDetalle : detalla
    Boleta ||--o{ BoletaDetalle : detalla
    Usuarios ||--o| UsuariosEmpleados : vincula
    Empleados ||--o| UsuariosEmpleados : vincula
    Usuarios ||--o| UsuariosMedicos : vincula
    Medicos ||--o| UsuariosMedicos : vincula

    Pacientes { nchar PacientesCodigo PK }
    HistoriaClinica { nchar HistoriaClinicaCodigo PK
        nchar PacientesCodigo FK }
    Citas { nchar CitasCodigo PK
        nchar PacientesCodigo FK
        nchar MedicosCodigo FK
        nchar ConsultoriosCodigo FK }
    Medicos { nchar MedicosCodigo PK
        nchar EspecialidadesCodigo FK
        nchar ConsultoriosCodigo FK }
    Especialidades { nchar EspecialidadesCodigo PK }
    Consultorios { nchar ConsultoriosCodigo PK }
    Receta { nchar RecetaCodigo PK
        nchar HistoriaClinicaCodigo FK
        nchar MedicosCodigo FK
        nchar RecetaCategoriasCodigo FK }
    RecetaCategorias { nchar RecetaCategoriasCodigo PK }
    RecetaLaboratorios { nchar RecetaLaboratoriosCodigo PK
        nchar RecetaCodigo FK }
    Farmacia { nchar FarmaciaCodigo PK
        nchar RecetaCodigo FK
        nchar MedicamentosCodigo FK }
    Medicamentos { nchar MedicamentosCodigo PK
        nchar DistribuidorasCodigo FK }
    Distribuidoras { nchar DistribuidorasCodigo PK }
    Empleados { nchar EmpleadosCodigo PK }
    Factura { nchar FacturaCodigo PK
        nchar PacientesCodigo FK
        nchar EmpleadosCodigo FK }
    FacturaDetalle { nchar FacturaDetalleCodigo PK
        nchar FacturaCodigo FK }
    Boleta { nchar BoletaCodigo PK
        nchar PacientesCodigo FK
        nchar EmpleadosCodigo FK }
    BoletaDetalle { nchar BoletaDetalleCodigo PK
        nchar BoletaCodigo FK }
    Usuarios { nchar UsuariosCodigo PK }
    UsuariosEmpleados { nchar UsuariosEmpleadosCodigo PK
        nchar UsuariosCodigo FK
        nchar EmpleadosCodigo FK }
    UsuariosMedicos { nchar UsuariosMedicosCodigo PK
        nchar UsuariosCodigo FK
        nchar MedicosCodigo FK }
```

## Instalación

Funciona solo en Windows. Elige el caso que corresponda:

- **[A. Con Visual Studio](#a-con-visual-studio):** para ver, ejecutar o modificar el código.
- **[B. Sin Visual Studio](#b-en-una-pc-sin-visual-studio):** para usar el programa ya compilado en otra PC.

### A. Con Visual Studio

**1. Instala los requisitos**

- Visual Studio 2022 actualizado o posterior, con la carga de trabajo **Desarrollo de escritorio de .NET**.
- En la pestaña **Componentes individuales** del instalador, marca **Paquete de compatibilidad de .NET Framework 4.7.2** y **SQL Server Express LocalDB**.
- Si ya tienes SQL Server 2016 SP1 o posterior, puedes usarlo en lugar de LocalDB.
- Para crear la base necesitas [SQL Server Management Studio](https://learn.microsoft.com/es-es/ssms/install/install) (SSMS) o la herramienta `sqlcmd`.

**2. Descarga el proyecto** en una ruta corta. Algunos nombres de archivo son largos y Windows puede rechazarlos en carpetas muy profundas.

```powershell
git clone https://github.com/GiovanniSilva14/DatosProyectoFinal_SistemaGestionClinica.git C:\clinica
```

**3. Crea la base de datos** con una de estas opciones:

- **SSMS:** conéctate a `(localdb)\MSSQLLocalDB` o a tu servidor, abre el archivo `.sql` de la carpeta `ScriptDBClinica` y pulsa **Ejecutar**.
- **PowerShell:** cambia el valor de `-S` si no usas LocalDB.

  ```powershell
  sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -f 65001 -i (Get-Item C:\clinica\ScriptDBClinica\*.sql).FullName
  ```

Al terminar debe aparecer «instalada correctamente». Si `BDClinica` ya existe, el script avisa y no la modifica.

**4. Configura la conexión.** Con LocalDB no hay que cambiar nada. En otro caso, edita solo `Data Source` en [App.config](ProyectoVS/WinClinicaSaludIntegral/WinClinicaSaludIntegral/App.config):

| Dónde está SQL Server | `Data Source` |
|---|---|
| LocalDB | `(localdb)\MSSQLLocalDB` |
| SQL Server Express en esta PC | `.\SQLEXPRESS` |
| Instancia predeterminada en esta PC | `.` |
| Otra PC de la red | `NOMBRE-PC\INSTANCIA` |

**5. Ejecuta el programa.** Abre `C:\clinica\ProyectoVS\WinClinicaSaludIntegral\WinClinicaSaludIntegral.slnx`. En el Explorador de soluciones, haz clic derecho en `WinClinicaSaludIntegral`, elige **Establecer como proyecto de inicio** y pulsa <kbd>F5</kbd>. Si tu Visual Studio no abre `.slnx`, abre el archivo `WinClinicaSaludIntegral.vbproj`.

**6. Comprueba la instalación.** Ingresa con el usuario `admin` de la [tabla de abajo](#usuarios-de-demostración) y abre **Pacientes**. Debe aparecer una lista con datos.

### B. En una PC sin Visual Studio

1. En la PC de desarrollo, selecciona **Release** y compila la solución.
2. Copia a la otra PC toda la carpeta `ProyectoVS\WinClinicaSaludIntegral\WinClinicaSaludIntegral\bin\Release`.
3. La otra PC necesita .NET Framework 4.7.2 o posterior. Windows 11 ya lo incluye.
4. Instala SQL Server Express o LocalDB en esa PC y crea la base como en el paso A.3. También puedes conectarla a un SQL Server de la red.
5. Edita `Data Source` en `WinClinicaSaludIntegral.exe.config`, que está junto al programa.
6. Abre `WinClinicaSaludIntegral.exe`.

<details>
<summary><strong>Usar un SQL Server compartido en la red</strong></summary>

En el servidor, habilita TCP/IP en SQL Server Configuration Manager, permite la conexión en el firewall e inicia SQL Server Browser si usas una instancia con nombre.

La aplicación usa la cuenta de Windows (`Integrated Security=True`). Esa cuenta necesita acceso a la base. Cambia `DOMINIO\usuario` y ejecuta en el servidor:

```sql
create login [DOMINIO\usuario] from windows;
use BDClinica;
create user [DOMINIO\usuario] for login [DOMINIO\usuario];
grant execute on schema::Atenciones to [DOMINIO\usuario];
grant execute on schema::Seguridad to [DOMINIO\usuario];
```

Si las PC no comparten un dominio, crea un usuario de SQL Server con los mismos permisos. Luego reemplaza `Integrated Security=True` por `User ID=...;Password=...` en la configuración de esa PC. No subas ese archivo a GitHub.

</details>

### Problemas frecuentes

| Mensaje o síntoma | Solución |
|---|---|
| No se pudo validar el usuario o no se encuentra el servidor | Revisa `Data Source` y que SQL Server esté iniciado |
| No se puede abrir la base `BDClinica` | Ejecuta el script en el mismo servidor que indica `Data Source` |
| `BDClinica ya existe` | La base ya está creada. Para reinstalarla, haz una copia si la necesitas, elimínala y repite el script |
| El usuario de demostración no funciona | La base puede ser de una versión anterior, que usaba otro formato de claves. Hay que crearla de nuevo |
| `sqlcmd` no se reconoce | Usa SSMS o instala [sqlcmd](https://learn.microsoft.com/es-es/sql/tools/sqlcmd/sqlcmd-utility) |
| Faltan los ensamblados de referencia de .NET Framework 4.7.2 | Instala el paquete de compatibilidad indicado en el paso A.1 |
| `Filename too long` al clonar | Usa una ruta corta, como `C:\clinica` |

La instalación se comprobó desde un clon limpio en Windows 11 con SQL Server 2025 LocalDB. El uso en red y otras versiones de SQL Server no se han probado.

### Usuarios de demostración

| Usuario | Clave | Acceso |
|---|---|---|
| `admin` | `Admin@123` | Todas las pantallas |
| `recepcion1` | `Rec@123` | Todas, excepto la gestión de usuarios |

Son credenciales públicas de prueba. Si vas a usar el sistema con datos propios, cámbialas en **Seguridad > Usuarios** y elimina las cuentas que no necesites.

## Pruebas

Se ejecutan desde el Explorador de pruebas de Visual Studio o desde la raíz del repositorio. La primera vez se necesita Internet para descargar los paquetes:

```powershell
dotnet test ProyectoVS/WinClinicaSaludIntegral/PruebasClinica/PruebasClinica.vbproj
```

Cubren el hash de claves, los permisos, la lectura de horas y los importes. También comprueban que todo procedimiento llamado por el código exista en el script y que cada comprobante de prueba coincida con sus detalles.

Cinco pruebas necesitan una base instalada y se omiten si no se define su conexión. Cada una revierte sus cambios:

```powershell
$env:CLINICA_PRUEBAS_CN = "Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=BDClinica;Integrated Security=True"
```

## Limitaciones conocidas

- Aparte de la gestión de usuarios, todos los roles ven las mismas pantallas. La restricción está en la aplicación, no en los permisos de SQL Server.
- Farmacia no descuenta ni verifica el stock de medicamentos.
- El total de una factura o boleta no se recalcula al cambiar sus detalles.
- El límite de intentos de inicio de sesión se reinicia al cerrar la aplicación.
- El [informe académico](Informe/DatosProyectoFinal_SistemaGestionClinica.docx) describe el diseño propuesto e incluye funciones que no se implementaron, como la verificación de stock y los permisos por cada rol.

## Qué haría distinto hoy

- **Separar el acceso a datos de los formularios.** Hoy cada pantalla repite la conexión, los parámetros y la recarga de listas.
- **Unificar pantallas casi iguales**, como facturas y boletas.
- **Elegir pacientes y médicos por nombre** en una lista, en lugar de escribir sus códigos.
- **Calcular los totales en la base**, a partir de los detalles y en una transacción.
- **Definir permisos por rol desde el diseño** y aplicarlos también en SQL Server.
- **Escribir las pruebas durante el desarrollo.** Una simple comparación entre el código y el script habría detectado antes que las recetas no se podían guardar.
