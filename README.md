# Sistema de Gestión de Clínica

Aplicación de escritorio para registrar pacientes, citas, historias clínicas, recetas y comprobantes de una clínica ficticia, «Clínica Salud Integral S.A.C.».

**VB.NET · Windows Forms · .NET Framework 4.7.2 · SQL Server · ADO.NET**

> Proyecto académico grupal de 5.º ciclo de Ingeniería de Sistemas (2026). Después lo revisé para corregir errores y mejorar la seguridad, sin cambiar la tecnología original. Todos los pacientes, médicos y empleados son datos ficticios.

![Pantalla principal](docs/capturas/principal.png)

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

**Requisitos:** Windows, Visual Studio con la carga de trabajo «Desarrollo de escritorio de .NET», el paquete de compatibilidad de .NET Framework 4.7.2 y SQL Server 2016 SP1 o posterior. También sirve LocalDB.

1. Clona el repositorio en una ruta corta, por ejemplo `C:\repos`. Algunos nombres de archivo son largos y Windows puede rechazarlos en carpetas muy profundas.
2. Crea la base de datos. Abre el archivo de `ScriptDBClinica` en SQL Server Management Studio y ejecútalo completo, o usa PowerShell desde la raíz del repositorio:

   ```powershell
   sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i (Get-Item ScriptDBClinica\*.sql).FullName
   ```

   Al terminar debe aparecer «instalada correctamente». Si `BDClinica` ya existe, el script se detiene sin modificarla.
3. Si no usas LocalDB, cambia `Data Source` en [App.config](ProyectoVS/WinClinicaSaludIntegral/WinClinicaSaludIntegral/App.config). El archivo incluye ejemplos para SQL Server Express y para otro equipo.
4. Abre `ProyectoVS/WinClinicaSaludIntegral/WinClinicaSaludIntegral.slnx` y ejecuta el proyecto `WinClinicaSaludIntegral`. Si tu versión de Visual Studio no admite `.slnx`, abre directamente el `.vbproj`.

> Las bases creadas con la versión anterior no son compatibles, porque usaban otro formato de claves. Hay que volver a crearlas con el script.

### Usuarios de demostración

| Usuario | Clave | Acceso |
|---|---|---|
| `admin` | `Admin@123` | Todas las pantallas |
| `recepcion1` | `Rec@123` | Todas, excepto la gestión de usuarios |

Son credenciales públicas de prueba. No las uses en una instalación real.

## Pruebas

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
