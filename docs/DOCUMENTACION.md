# Documentación del proyecto

Este documento explica cómo se planteó, diseñó, construyó y revisó el Sistema de Gestión de Clínica. Para instalarlo, sigue el [README](../README.md#instalación).

**Contenido:** [Contexto](#1-contexto-y-objetivo) · [Proceso](#2-proceso-de-desarrollo) · [Tecnologías](#3-tecnologías) · [Arquitectura](#4-arquitectura) · [Base de datos](#5-base-de-datos) · [Seguridad](#6-seguridad) · [Reglas de negocio](#7-reglas-de-negocio) · [Pruebas](#8-pruebas) · [Decisiones](#9-decisiones-y-sus-costos) · [Pendientes](#10-pendientes) · [Cómo ampliarlo](#11-cómo-agregar-un-módulo)

## 1. Contexto y objetivo

El proyecto nació como trabajo académico grupal de 5.º ciclo de Ingeniería de Sistemas, en 2026, y fue desarrollado principalmente por mí. El caso de estudio es una clínica ficticia, «Clínica Salud Integral S.A.C.».

El [informe](../Informe/DatosProyectoFinal_SistemaGestionClinica.docx) parte de esta pregunta: ¿cómo puede el diseño de una base de datos ayudar a gestionar la información y mejorar la atención en una clínica? Por eso la base de datos es la parte central, y la aplicación de escritorio permite operarla.

## 2. Proceso de desarrollo

### Etapa académica

| Etapa | Resultado |
|---|---|
| 1. Análisis del negocio | Descripción del proceso, diagrama Ericsson-Penker y diagramas de actividad |
| 2. Requisitos | Requisitos funcionales y no funcionales, y casos de uso |
| 3. Diseño | Diagrama de clases, diagramas de secuencia y diccionario de datos |
| 4. Base de datos | Script con tablas, datos ficticios, índices, procedimientos y triggers |
| 5. Aplicación | Formularios de Windows conectados a los procedimientos almacenados |

Los diagramas de las tres primeras etapas están en el informe. Este describe el diseño propuesto, y no todo llegó a implementarse. Las diferencias están en [Pendientes](#10-pendientes).

El flujo de atención que guio el diseño es:

```mermaid
flowchart LR
    A["Registrar<br/>paciente"] --> B["Abrir historia<br/>clínica"]
    B --> C["Programar<br/>cita"]
    C --> D["Atender y<br/>recetar"]
    D --> E["Registrar entrega<br/>en farmacia"]
    D --> F["Emitir factura<br/>o boleta"]
```

La aplicación registra cada paso en su propia pantalla. No obliga a seguir este orden, salvo por las relaciones entre tablas. Por ejemplo, una receta necesita una historia clínica.

### Revisión posterior

Después revisé el proyecto en tres pasos: compilar e instalar la versión original en un entorno limpio, reproducir los fallos y corregirlos sin cambiar de tecnología.

| Problema encontrado | Solución |
|---|---|
| Las claves aparecían en texto plano en pantalla y en el historial, y se guardaban con MD5 | PBKDF2 con sal; se quitaron de listados, pantallas e historial |
| Una clave con ñ no permitía iniciar sesión | El hash se calcula en la aplicación con UTF-8 |
| Cualquier usuario podía administrar usuarios | Esas pantallas solo aparecen para el rol Administrador |
| Las recetas no se podían guardar: se llamaba a un procedimiento inexistente | Nombres corregidos y una prueba que los compara con el script |
| Se aceptaban dos citas del mismo médico a la misma hora | Índice único en la base y mensaje claro en pantalla |
| Una hora mal escrita provocaba un error | Validación antes de guardar |
| 100 de 100 facturas y 149 de 150 boletas de prueba no cuadraban con sus detalles | Totales recalculados |
| La conexión y las rutas de archivos solo servían en un equipo | `App.config` y rutas por defecto de SQL Server |
| Al repetir el script aparecían errores, pero terminaba con mensaje de éxito | Se detiene sin modificar una base existente |
| Los iconos incrustados hacían pesados el repositorio y el ejecutable | Archivos del proyecto: de 91,6 a 13 MB. Ejecutable: de 28,8 a 5,1 MB |

## 3. Tecnologías

| Tecnología | Uso |
|---|---|
| VB.NET y .NET Framework 4.7.2 | Lenguaje y plataforma de la aplicación |
| Windows Forms | Interfaz de escritorio |
| ADO.NET (`System.Data.SqlClient`) | Conexión y ejecución de procedimientos |
| SQL Server y T-SQL | Tablas, restricciones, índices, procedimientos y triggers |
| MSTest | Pruebas automáticas |
| Visual Studio y MSBuild | Desarrollo y compilación |
| Git y GitHub | Control de versiones |

La aplicación no usa paquetes NuGet. Solo los necesita el proyecto de pruebas.

## 4. Arquitectura

Es una aplicación cliente-servidor de dos capas: el programa de escritorio se conecta directamente a SQL Server. No hay una API intermedia.

```mermaid
flowchart TB
    subgraph PC["Equipo del usuario"]
        F["Formularios/<br/>pantallas y validaciones"]
        L["Logica/<br/>claves, permisos, horas e importes"]
        C["App.config<br/>cadena de conexión"]
        F --> L
        F --> C
    end
    subgraph DB["SQL Server: BDClinica"]
        P["Procedimientos almacenados"]
        T["Tablas principales"]
        H["Tablas de historial"]
        P --> T
        T -->|"triggers"| H
    end
    F -->|"ADO.NET con parámetros"| P
```

### Componentes

| Componente | Responsabilidad |
|---|---|
| `Formularios/Login` | Iniciar sesión, con un máximo de 5 intentos |
| `Formularios/Principal` | Menú principal y visibilidad según el rol |
| `Formularios/Movimiento` | Pacientes, citas, historias, recetas, facturas, boletas y farmacia |
| `Formularios/Servicios` | Médicos, especialidades, consultorios, medicamentos, laboratorios y distribuidoras |
| `Formularios/Mantenimiento` | Empleados, categorías de receta y detalles de comprobantes |
| `Formularios/Seguridad` | Usuarios y su relación con empleados y médicos |
| `Formularios/Eliminados` | Una pantalla de recuperación por cada tabla principal |
| `Logica/` | Reglas sin interfaz ni base de datos, para poder probarlas |
| `ModuloSistema.vb` | Lectura de la conexión y datos compartidos de la sesión |

### Qué ocurre al guardar una cita

```mermaid
sequenceDiagram
    actor U as Usuario
    participant F as frmCitas
    participant R as ReglasCitas
    participant S as SQL Server
    U->>F: Completa los datos y guarda
    F->>R: ¿La hora es válida?
    R-->>F: Sí
    F->>S: spCitasInsertarRegistro
    alt Horario libre
        S->>S: Guarda la cita y el trigger escribe el historial
        S-->>F: Correcto
        F-->>U: Cita registrada
    else El médico ya tiene una cita activa
        S-->>F: Error de CitasMedicoFechaHoraUQ
        F-->>U: Horario ocupado
    end
```

El horario se controla en la base y no solo en pantalla. Así, dos usuarios que guardan a la vez tampoco pueden duplicarlo.

## 5. Base de datos

`BDClinica` tiene 40 tablas: 20 principales y 20 de historial. El [diagrama entidad-relación](../README.md#diagrama-entidad-relación) está en el README.

| Esquema | Tablas principales |
|---|---|
| `Atenciones` | Pacientes, HistoriaClinica, Citas, Medicos, Especialidades, Consultorios, Receta, RecetaCategorias, RecetaLaboratorios, Farmacia, Medicamentos, Distribuidoras, Empleados, Factura, FacturaDetalle, Boleta, BoletaDetalle |
| `Seguridad` | Usuarios, UsuariosEmpleados, UsuariosMedicos |

| Objeto | Cantidad | Uso |
|---|---|---|
| Claves foráneas | 23 | Relacionar las tablas principales |
| Procedimientos almacenados | 122 | Seis por tabla y dos para el inicio de sesión |
| Triggers | 66 | 60 de historial y 6 que impiden borrar varias filas a la vez |

### Convenciones

- **Códigos:** siete caracteres, con tres letras y cuatro números. Por ejemplo, `PAC0001`.
- **Procedimientos:** `sp` + tabla + acción. Las acciones son `ListaSinBorrados`, `ListaBorrados`, `InsertarRegistro`, `EditarRegistro`, `EliminarRegistro` y `RecuperarRegistro`.
- **Eliminación lógica:** el estado pasa de `A` (activo) a `E` (eliminado). La fila se conserva y se puede recuperar.
- **Historial:** cada inserción, edición o borrado guarda los datos, la acción, el equipo, la fecha, el usuario de SQL Server y la aplicación. En una edición se guardan los valores nuevos y los anteriores.

El historial identifica al usuario de SQL Server, no al que inició sesión en la aplicación. La columna del equipo guarda el nombre del servidor.

### Orden del script

Base y esquemas → tablas → datos ficticios → índices → procedimientos → historial y triggers → comprobación final de cantidades.

## 6. Seguridad

```mermaid
sequenceDiagram
    actor U as Usuario
    participant A as Aplicación
    participant S as SQL Server
    U->>A: Usuario y clave
    A->>S: spUsuariosObtenerCredencial
    S-->>A: Código, rol y hash guardado
    A->>A: Calcula PBKDF2 y compara
    A->>S: spUsuariosRegistrarAcceso
    A-->>U: Menú según el rol
```

- **Claves:** PBKDF2-HMAC-SHA512, 210 000 iteraciones, sal aleatoria de 16 bytes y hash de 32 bytes. Se guardan como `PBKDF2-SHA512$iteraciones$sal$hash`.
- **Restricción en la base:** la tabla `Usuarios` rechaza un valor que no tenga ese formato.
- **Consultas:** los valores se envían como parámetros a procedimientos almacenados. No se arma SQL con texto del usuario.
- **Mensajes:** el inicio de sesión no indica si falló el usuario o la clave.
- **Límite importante:** los permisos por rol se aplican en la aplicación. Quien tenga acceso directo a SQL Server no pasa por ese control.

## 7. Reglas de negocio

| Regla | Dónde se aplica |
|---|---|
| Un paciente tiene como máximo una historia clínica | Base de datos |
| Un médico no puede tener dos citas activas en la misma fecha y hora | Base de datos |
| DNI, correo, RUC y CMP no se repiten en sus tablas | Base de datos |
| La hora de una cita usa formato de 24 horas | Aplicación |
| Total = subtotal + IGV | Aplicación |
| Importe del detalle = cantidad × precio | Aplicación |
| La clave de un usuario tiene al menos 8 caracteres | Aplicación |
| Solo Administrador gestiona usuarios | Aplicación |

## 8. Pruebas

El proyecto `PruebasClinica` tiene 33 casos. De ellos, 28 no necesitan base de datos y 5 usan una instalada.

| Grupo | Qué comprueba |
|---|---|
| Claves | Clave correcta e incorrecta, ñ y tildes, sal distinta y formatos inválidos |
| Reglas | Horas, importes, totales y permisos |
| Script | Procedimientos llamados por el código, hashes de demostración y cuadre de comprobantes |
| Base de datos | Recetas, citas duplicadas, edición sin cambiar la clave y claves fuera del historial |

También se instaló desde un clon limpio en SQL Server 2025 LocalDB y se recorrió la aplicación con un programa automático: inicio de sesión, permisos, recetas, citas, usuarios, eliminación y recuperación.

**No se ha probado** en otro equipo físico, con un servidor en red ni con versiones anteriores de SQL Server. No hay pruebas automáticas de la interfaz en el repositorio.

## 9. Decisiones y sus costos

| Decisión | Ventaja | Costo |
|---|---|---|
| Procedimientos almacenados para todo el acceso | Consultas con parámetros y permisos de SQL más simples | Muchos procedimientos parecidos que mantener |
| Eliminación lógica | Se pueden recuperar registros | Todas las consultas deben filtrar por estado |
| Historial con triggers | Registra los cambios aunque no vengan de la aplicación | Duplica tablas y no conoce al usuario de la aplicación |
| Formularios con acceso directo a datos | Fácil de seguir en un proyecto académico | Código repetido y difícil de probar |
| Mantener .NET Framework y WinForms en la revisión | Mejora el proyecto real sin reescribirlo | Solo funciona en Windows |

## 10. Pendientes

- Permisos específicos para cada rol, también en SQL Server.
- Verificación y descuento de stock en farmacia.
- Cálculo automático de totales a partir de los detalles.
- Listas para elegir pacientes y médicos, en lugar de escribir códigos.
- Bloqueo de intentos que se conserve al cerrar la aplicación.
- «Cerrar sesión» debería volver al inicio de sesión; hoy cierra la aplicación.
- Reportes, mencionados en el informe pero no implementados.
- Capa de acceso a datos y unificación de pantallas repetidas.

## 11. Cómo agregar un módulo

1. Crea la tabla en el script, con su estado `A`/`E`, claves y restricciones.
2. Agrega sus seis procedimientos con la convención de nombres.
3. Crea la tabla de historial y sus tres triggers.
4. Actualiza las cantidades de la comprobación final del script.
5. Copia el patrón de un formulario existente, como `frmEspecialidades`, y su pantalla de eliminados.
6. Pon las reglas que no dependan de la pantalla en `Logica/` y agrega sus pruebas.
7. Ejecuta las pruebas. Si un procedimiento no existe en el script, una de ellas fallará.
