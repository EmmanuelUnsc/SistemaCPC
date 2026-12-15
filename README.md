# SistemaCPC: sistema de gestión del Colegio de Profesionales en Comunicación de Santa Cruz

Proyecto integrador de Proyecto de Sistemas I, Ingeniería de Software y Programación Web III (Univalle, 2026).
Lleva los afiliados del Colegio, sus aportes mensuales, las defensas de grado en las que participan como tribunal
y los reportes del directorio.

| Dato | Valor |
|---|---|
| Versión de .NET | .NET 10 (ASP.NET Core 10, Entity Framework Core 10) |
| Base de datos | SQL Server (en desarrollo, SQL Server Express LocalDB) |
| Repositorio | https://github.com/EmmanuelUnsc/SistemaCPC |

## Integrantes

| Integrante | Usuario de GitHub |
|---|---|
| Gorostiaga Gonzales Diego Emmanuel | [EmmanuelUnsc](https://github.com/EmmanuelUnsc) |
| Colautti Rodriguez Nicolas | [Niko1099](https://github.com/Niko1099) |
| Yabeta Arias Alejandro | [aleyabeta](https://github.com/aleyabeta) |

## Estructura

| Proyecto | Qué es | Dirección |
|---|---|---|
| `SistemaCPC.Api` | Web API REST en ASP.NET Core con Entity Framework Core y SQL Server | http://localhost:5100 (Swagger en `/swagger`) |
| `SistemaCPC.Web` | Pantallas en ASP.NET Core MVC con Bootstrap; llama a la API | http://localhost:5210 |
| `SistemaCPC.Migracion` | Programa de consola que carga el Excel del Colegio (RF-21) y compara los saldos con el Excel (RNF-05). Escribe solo en la base `SistemaCPC_Real`: se niega a usar cualquier otra | — |
| `SistemaCPC.Pruebas` | Pruebas automáticas con xUnit: reglas de negocio y API completa | — |

Dentro de `SistemaCPC.Api`: `Models/` (entidades), `Dtos/` (datos de entrada y salida), `Data/` (contexto de EF Core,
datos de prueba y migraciones), `Controllers/`, `Servicios/` (estado de cuenta, registro de pagos y ajustes con bitácora),
`Reportes/` (reportes y exportación a Excel), `Validaciones/` (reglas para registrar una defensa), `Configuracion/`
(parámetros del sistema) y `Seguridad/` (token de acceso, roles y control de intentos de ingreso).

## Configuración local

### 1. Requisitos

- SDK de .NET 10.
- SQL Server. Lo más simple es **SQL Server Express LocalDB**, que se instala con Visual Studio
  (carga de trabajo «Desarrollo de ASP.NET y web» o «Almacenamiento y procesamiento de datos»).
  Para comprobar que está: `sqllocaldb info` debe mostrar `MSSQLLocalDB`.
- La herramienta de migraciones de EF Core, si se aplican a mano: `dotnet tool install --global dotnet-ef`.

### 2. Conexión a SQL Server

La cadena de conexión está en `SistemaCPC.Api/appsettings.json`, clave `ConnectionStrings:CpcConexion`.
Con LocalDB no lleva usuario ni contraseña, porque usa la cuenta de Windows:

```
Server=(localdb)\MSSQLLocalDB;Database=SistemaCPC;Trusted_Connection=True;TrustServerCertificate=True
```

Si se usa otra instancia de SQL Server, se cambia solo esa línea. Ejemplos (sin credenciales reales):

```
Server=localhost;Database=SistemaCPC;Trusted_Connection=True;TrustServerCertificate=True
Server=localhost,1433;Database=SistemaCPC;User Id=USUARIO;Password=CONTRASEÑA;TrustServerCertificate=True
```

### 3. Migraciones

La API aplica las migraciones sola al arrancar (crea la base `SistemaCPC` si no existe). Para aplicarlas a mano,
desde la carpeta que contiene `SistemaCPC.Api`:

```
dotnet ef database update --project SistemaCPC.Api
```

Las migraciones están en `SistemaCPC.Api/Data/Migrations`. Para crear una nueva después de cambiar el modelo:
`dotnet ef migrations add <Nombre> --project SistemaCPC.Api -o Data/Migrations`.

### 4. Datos de prueba

Se cargan solos la primera vez que arranca la API con la base vacía (`SistemaCPC.Api/Data/DatosIniciales.cs`):
los usuarios de la tabla de abajo, los parámetros (aporte de Bs 35, Bs 208 por defensa), un pago y dos defensas.
Para empezar de cero: `dotnet ef database drop --project SistemaCPC.Api` y volver a arrancar la API.

### 5. Ejecutar y abrir Swagger

Solo la API. Desde la terminal, en la carpeta que contiene `SistemaCPC.Api`:

```
dotnet run --project SistemaCPC.Api --launch-profile http
```

O con Visual Studio: abrir `SistemaCPC.Api/SistemaCPC.Api.csproj` y presionar Iniciar con el perfil **http**.

- Swagger: http://localhost:5100/swagger

Para levantar la API y la Web juntas: en Visual Studio, abrir `SistemaCPC.sln`,
elegir el perfil **API + Web** (archivo `SistemaCPC.slnLaunch`) y presionar Iniciar; o desde la terminal, en dos ventanas:

```
dotnet run --project SistemaCPC.Api --launch-profile http
dotnet run --project SistemaCPC.Web --launch-profile http
```

- Pantallas: http://localhost:5210

En Swagger, primero `POST /api/auth/login` con un usuario de prueba, copiar el `token` de la respuesta, presionar
**Authorize** y pegarlo. Desde ese momento se pueden probar las demás rutas con los permisos de ese usuario.

### 6. Datos reales del Colegio

El Excel del Colegio y la base `SistemaCPC_Real` nunca van al repositorio: quedan solo en la PC donde se hace la migración.

Para cargar los datos, desde la carpeta del repositorio:

```
dotnet run --project SistemaCPC.Migracion -- "<ruta del Excel>" "<contraseña del admin>"
```

- Borra y vuelve a crear `SistemaCPC_Real` en LocalDB y carga afiliados, pagos, ajustes del sistema antiguo y defensas.
- La contraseña es la del usuario `admin` de la base real. Los afiliados entran con su número de registro y su carnet
  sin la expedición (si no tienen carnet, con su número de registro).
- Al terminar muestra el resumen de la comparación con el Excel y deja los informes en la carpeta temporal de Windows
  (`%TEMP%\SistemaCPC-Migracion`). Opcionales: una tercera cadena de conexión y una cuarta carpeta para los informes,
  siempre fuera del repositorio.

Para usar el sistema con esos datos: en Visual Studio, abrir `SistemaCPC.sln`, elegir el perfil
**API + Web (datos reales)** y presionar Iniciar; o desde la terminal, en dos ventanas:

```
dotnet run --project SistemaCPC.Api --launch-profile http-real
dotnet run --project SistemaCPC.Web --launch-profile http
```

### 7. Demostración con datos ficticios

Para mostrar el sistema sin datos reales del Colegio: en Visual Studio, elegir el perfil
**API + Web (demostración)** y presionar Iniciar; o desde la terminal, en dos ventanas:

```
dotnet run --project SistemaCPC.Api --launch-profile http-demo
dotnet run --project SistemaCPC.Web --launch-profile http
```

- Usa la base `SistemaCPC_Demo` en LocalDB y la variable `DatosDemo=true`. La primera vez la API carga
  `SistemaCPC.Api/Data/DatosDemo.cs`: 40 afiliados inventados con sus pagos, ajustes, 8 tribunales, 15 defensas,
  avisos y bitácora; si la base ya tiene afiliados, no carga nada. Las fechas son relativas al día en que se carga.
- Sin `DatosDemo=true` la API arranca como siempre, con los datos de prueba.
- Los afiliados entran con su número de registro como contraseña.

| Registro | Contraseña | Caso |
|---|---|---|
| dir01 | dir123 | Directorio |
| admin | admin123 | Superadministrador |
| 7 | 7 | Afiliado activo, al día (con Bs 105 adelantados) |
| 14 | 14 | Afiliado inactivo (debe Bs 770, 22 meses) |
| 10 | 10 | Afiliado con saldo a favor (Bs 175) |
| 3 | 3 | Tribunal habilitado, sin deuda ni observación ni defensas por pagar (no da avisos RF-26) |
| 5 | 5 | Tribunal al que el Colegio le debe Bs 208 (una defensa por pagar) |
| 27 | 27 | Tribunal con deuda de aportes de Bs 70: el Colegio le debe Bs 138 (Bs 208 − Bs 70); aviso RF-26 por deuda |
| 18 | 18 | Tribunal activo con deuda de Bs 35 (1 mes): aviso RF-26 por deuda al registrarle una defensa |
| 33 | 33 | Tribunal con observación (acta pendiente): aviso RF-26 por la observación |
| 36 | 36 | Tribunal inactivo (debe Bs 245, 7 meses) y con observación: aviso RF-26 de inactivo y de la observación |

### 8. Pruebas automáticas

```
dotnet test SistemaCPC.sln
```

- **Unitarias**: deuda, estados, bajas, pagos, saldo del tribunal, validación de defensas, bitácora y reporte de
  defensas. Usan SQLite en memoria y no necesitan instalar nada.
- **De integración** (`Categoria=Integracion`): levantan la API completa contra una base temporal en LocalDB, que se borra
  al terminar. Comprueban permisos, códigos de respuesta, contraseñas, límite de intentos, foto y tribunales.
- Solo las unitarias: `dotnet test SistemaCPC.sln --filter "Categoria!=Integracion"`. Son las que corre GitHub Actions en
  cada push a `main` (`.github/workflows/compilar-y-probar.yml`).

## Despliegue

Los scripts de la carpeta `despliegue/` instalan el sistema en un equipo con Windows, .NET 10 y SQL Server Express
(instancia `.\SQLEXPRESS01`; otra se indica con `-Servidor`).

1. **Publicar** la API y la Web en `C:\SistemaCPC` (con los sitios detenidos):

   ```
   powershell -ExecutionPolicy Bypass -File despliegue\publicar.ps1
   ```

2. **Arrancar** un sitio. La Web queda en esa ventana y `Ctrl+C` detiene las dos partes:

   ```
   powershell -ExecutionPolicy Bypass -File despliegue\iniciar.ps1 -Sitio Demo
   ```

| Sitio | Base | API | Web | Uso |
|---|---|---|---|---|
| `Demo` | `SistemaCPC_Demo` (datos ficticios) | http://localhost:8100 | http://localhost:8200 | Demostración; es el único que se publica por internet |
| `Real` | `SistemaCPC_Real` (datos del Colegio) | http://localhost:8101 | http://localhost:8201 | Solo en el equipo del Colegio |

`iniciar.ps1` prepara las variables de producción; ninguna queda en el repositorio:

| Variable | Qué es |
|---|---|
| `ConnectionStrings__CpcConexion` | Cadena de conexión a SQL Server |
| `Token__Clave` | Clave que firma los tokens. El script genera una por sitio la primera vez; sin una clave propia la API no arranca |
| `AdminInicial__Contrasena` | Contraseña del superadministrador; solo hace falta si la base está vacía |
| `ApiUrl` | Dirección de la API que usa la Web |
| `ClavesDeSesion` | Carpeta con las claves que cifran la sesión: si la Web se reinicia, nadie pierde la suya |

En modo Producción no hay Swagger ni se cargan los usuarios de prueba, y el registro guarda solo advertencias y errores.

**Acceso por HTTPS y PWA en el celular**: con el sitio Demo en marcha, `cloudflared tunnel --url http://localhost:8200`
muestra una dirección `https://….trycloudflare.com`. Desde ahí el celular puede instalar la aplicación. La dirección cambia
cada vez que se abre el túnel.

**Monitoreo**: `/salud`, en la API y en la Web, responde `Healthy` sin pedir sesión. El de la API también comprueba la base
de datos y responde 503 si no está disponible.

## Usuarios de prueba

Son inventados. No cargar datos reales del Excel del Colegio.

| Registro | Contraseña | Rol |
|---|---|---|
| admin | admin123 | Superadministrador |
| dir01 | dir123 | Directorio |
| 0457 | 0457 | Afiliado (tribunal habilitado) |
| 0458 | 0458 | Afiliado |

## API

Todas las rutas, salvo el inicio de sesión, piden el token que devuelve `POST /api/auth/login`
(encabezado `Authorization: Bearer <token>`). El token dura 15 minutos y se renueva con `POST /api/auth/renovar`.
Un afiliado solo puede ver su propia información (RF-02).

Cuando una regla rechaza la solicitud, la respuesta es `{ "mensaje": "…", "campo": "NumeroOficio" }`; `campo` aparece solo
si el error es de un dato en particular. Los datos inválidos responden 400 con los errores por campo en `errors`.

| Método | Ruta | Caso de uso | Quién | Patrón |
|---|---|---|---|---|
| POST | `/api/auth/login` | CU-01 Iniciar sesión (devuelve el token; 429 por un minuto después de 5 intentos fallidos con el mismo registro) | Todos | |
| POST | `/api/auth/renovar` | Renovar el token antes de que venza | Con sesión | |
| PUT | `/api/auth/contrasena` | CU-01 Cambiar la contraseña (actual, nueva de 8 o más caracteres con letras y números, y confirmación) | Con sesión | |
| GET | `/api/parametros` | Parámetros de los cálculos | Con sesión | Singleton |
| PUT | `/api/parametros` | Cambiar los parámetros | Directorio | Singleton |
| GET | `/api/estado-cuenta/{registro}` | CU-02 Consultar estado de cuenta (meses adeudados por año) | El afiliado o el directorio | Facade |
| GET | `/api/estado-cuenta/{registro}/tribunal` | CU-03 Consultar saldo de tribunal | El afiliado o el directorio | Facade |
| GET | `/api/pagos/{registro}` | CU-05 Gestionar pagos (consulta) | El afiliado o el directorio | |
| POST | `/api/pagos/plataforma` | CU-04 Pagar aportes (simulado, del afiliado que inició sesión; monto = meses × aporte) | Afiliado | Factory Method |
| POST | `/api/pagos/oficina` | CU-05 Registrar el pago de un recibo físico (monto = meses × aporte; prefijo P- reservado; un afiliado con baja paga solo hasta su deuda) | Directorio | Factory Method |
| PUT | `/api/pagos/{numeroRecibo}` | CU-05 Corregir los meses de un pago: el monto se recalcula con el precio por mes del propio recibo y la bitácora guarda el antes y el después | Directorio | Decorator |
| GET | `/api/afiliados` | CU-06 Gestionar afiliados (lista con estado y deuda) | Directorio | |
| GET | `/api/afiliados/tribunales` | CU-07 Tribunales habilitados y sin baja, para registrar defensas | Directorio | |
| GET | `/api/afiliados/{registro}` | CU-06 Ver un afiliado | Directorio | |
| GET | `/api/afiliados/{registro}/pagos` | Pagos de un afiliado (recurso relacionado) | Directorio | |
| POST | `/api/afiliados` | CU-06 Registrar afiliado (con contraseña inicial; responde 201 con `Location`) | Directorio | |
| PUT | `/api/afiliados/{registro}` | CU-06 Actualizar afiliado | Directorio | |
| DELETE | `/api/afiliados/{registro}` | CU-06 Eliminar un afiliado cargado por error (204; 404 si no existe; 409 si tiene pagos, defensas o ajustes) | Directorio | |
| POST | `/api/afiliados/{registro}/baja` | CU-06 Registrar baja (RF-25) | Directorio | |
| PUT / GET | `/api/afiliados/{registro}/foto` | CU-06 Guardar y ver la foto (JPG o PNG comprobado por su contenido, hasta 2 MB) | Directorio | |
| GET | `/api/reportes/defensas?desde=&hasta=` | CU-09 Defensas del período (400 si `desde` es posterior a `hasta`; también en el Excel) | Directorio | Builder |
| GET | `/api/reportes/estados` | CU-09 Afiliados por estado | Directorio | Builder |
| GET | `/api/reportes/matriz` | CU-09 Matriz de afiliados | Directorio | Builder |
| GET | `/api/reportes/{tipo}/excel` | CU-09 Descargar en Excel (`defensas`, `estados`, `matriz`) | Directorio | Builder + Adapter |
| GET | `/api/defensas` | CU-07 Gestionar defensas (consulta) | Directorio | |
| GET | `/api/defensas/{id}` | CU-07 Ver una defensa (404 si no existe) | Directorio | |
| POST | `/api/defensas` | CU-07 Registrar defensa (universidad del catálogo; 409 si el oficio se repite; `advertencias` si el tribunal está inactivo, tiene deuda de aportes u observación, RF-26, o llegó al tope del mes, RF-34; no bloquea) | Directorio | Chain of Responsibility |
| PUT | `/api/defensas/{id}` | CU-07 Corregir defensa (RF-08; 409 si el oficio es de otra defensa o si está pagada y se cambia el tribunal) | Directorio | Chain of Responsibility |
| POST | `/api/defensas/{id}/pago` | CU-07 Pagar defensa con un recibo (RF-10; 404 si no existe, 409 si ya está pagada; queda en la bitácora) | Directorio | |
| GET | `/api/avisos` | Avisos, incluidos los vencidos (RF-22) | Directorio | |
| GET | `/api/avisos/vigentes` | Avisos que vencen hoy o después (RF-22) | Con sesión | |
| POST / PUT / DELETE | `/api/avisos`, `/api/avisos/{id}` | Publicar, editar y retirar avisos (RF-22) | Directorio | |
| GET | `/api/catalogos/universidades`, `/carreras`, `/modalidades` | Catálogos usados en las defensas (RF-27) | Con sesión | |
| POST / PUT / DELETE | `/api/catalogos/{catalogo}`, `/api/catalogos/{catalogo}/{id}` | Mantener los catálogos (409 si el nombre se repite o está en uso) | Directorio | |
| POST | `/api/ajustes` | CU-10 Registrar ajuste | Superadministrador | Decorator |
| GET | `/api/ajustes/bitacora` | Bitácora de ajustes y correcciones | Directorio | |

Se puede probar en http://localhost:5100/swagger: primero `POST /api/auth/login`, copiar el `token` de la respuesta
y pegarlo en el botón **Authorize**. También con `SistemaCPC.Api/SistemaCPC.Api.http`, que inicia sesión y usa el token solo.

La clave con la que se firman los tokens está en `SistemaCPC.Api/appsettings.json` (`Token:Clave`) y es solo para desarrollo.

## Patrones de diseño

Los patrones elegidos en las dinámicas de Ingeniería de Software. Cada clase está en la carpeta de su responsabilidad:

| Patrón | Archivo | Caso de uso |
|---|---|---|
| Singleton | `SistemaCPC.Api/Configuracion/ParametrosSistema.cs` (registrado con `AddSingleton`) | CU-02, CU-03, CU-07, CU-09 |
| Factory Method | `SistemaCPC.Api/Servicios/RegistroDePago.cs` | CU-04 y CU-05 |
| Builder | `SistemaCPC.Api/Reportes/ConstructorReporte.cs` | CU-09 |
| Facade | `SistemaCPC.Api/Servicios/EstadoDeCuenta.cs` (también la usan los reportes) | CU-02 y CU-03 |
| Proxy | `SistemaCPC.Web/Servicios/ServicioAutenticacion.cs` (inicio de sesión) y `SistemaCPC.Web/Servicios/ProxyApi.cs` (el resto: agrega el token y lo renueva) | CU-01 y cada caso de uso que la Web conecta a la API |
| Decorator | `SistemaCPC.Api/Servicios/ServicioAjustes.cs` (`ServicioConBitacora`) | CU-10 y la corrección de pagos de CU-05 |
| Adapter | `SistemaCPC.Api/Reportes/ExportadorExcel.cs` (ClosedXML) | CU-09 |
| Chain of Responsibility | `SistemaCPC.Api/Validaciones/ValidadorDefensa.cs` | CU-07 |
| Template Method | `RegistroDePago.Registrar` en `SistemaCPC.Api/Servicios/RegistroDePago.cs` (con la operación gancho `FechaDelPago`) | CU-04 y CU-05 |
| Iterator | `foreach` y LINQ de C# en los reportes (`SistemaCPC.Api/Reportes/ConstructorReporte.cs`) | CU-09 |

Cada patrón está marcado en el código con un comentario `// Patrón …`.

## Modelo de datos

| Tabla | Clave | Relación |
|---|---|---|
| `Usuarios` | `Id` (registro único) | Afiliados, miembros del directorio y superadministradores en una sola tabla (columna `Tipo`) |
| `Pagos` | `Id` (número de recibo único) | Cada pago es de un afiliado (`AfiliadoId`); un afiliado tiene muchos pagos |
| `Defensas` | `Id` | Cada defensa tiene un tribunal (`AfiliadoId`); un tribunal tiene muchas defensas |
| `Ajustes` | `Id` | Cada ajuste es de un afiliado y lo registra un superadministrador |
| `Bitacora` | `Id` | Registro de todo lo que mueve una deuda (ajustes, correcciones de pagos, bajas, inicio de cobro, parámetros y pagos de defensas), con los valores anterior y nuevo; sin claves foráneas y sin ruta para borrarla |
| `FotosAfiliados` | `AfiliadoId` | Una foto por afiliado (uno a uno) |
| `RecibosDefensas` | `Id` | El recibo con que se pagó una defensa (uno a cero o uno); un recibo físico que paga varias defensas repite su número en cada registro |
| `Avisos` | `Id` | Cada aviso lo publica un miembro del directorio (`MiembroDirectorioId`); vigente hasta su fecha de vencimiento |
| `Universidades` | `Id` (nombre único) | Catálogo con dirección, autoridad y cargo; cada defensa es de una universidad (`UniversidadId`) |
| `Carreras` | `Id` (nombre único) | Catálogo; una defensa puede indicar su carrera (`CarreraId`, opcional) |
| `Modalidades` | `Id` (nombre único) | Catálogo de modalidades de graduación; `ModalidadId` opcional en la defensa |
| `Parametros` | `Id` | Una sola fila: aporte mensual, monto por defensa, umbral de inactividad y tope de defensas |

La deuda se calcula en bolivianos, como en el Excel del Colegio: meses desde el inicio de cobro (hasta la baja, si hay) ×
aporte mensual − pagos − ajustes. Si es negativa, es saldo a favor. El afiliado está inactivo si la deuda supera el umbral
(4 cuotas, Bs 140).

Datos ampliados del Excel del Colegio (RF-32), todos opcionales: en la defensa (oficio de la universidad, fecha de
recepción, estudiante, carrera, modalidad, hora, dirección y aula), en el afiliado (género, teléfono, nacimiento, correo,
profesión, universidad de egreso, títulos, grado y documentación), en el tribunal (carrera, universidad, taller y
observación) y en el pago (detalle y universidad). El número de oficio de la defensa es único.

## Estado actual

- Funcionan de punta a punta (Web -> API -> SQL Server):
  - CU-01 Iniciar sesión, con token para la API y sesión que se cierra tras 15 minutos de inactividad (RNF-03).
  - Afiliado: Mi estado de cuenta (meses adeudados por año, total o saldo a favor e historial de pagos) y Pagar (pago simulado).
  - Directorio: Afiliados (registrar, editar, foto y baja) y Pagos (registrar un recibo de oficina y corregir un pago).
  - Directorio: Defensas (registrar, corregir y pagar con recibo), Reportes (defensas del período, afiliados por estado y
    matriz, con descarga en Excel) y Avisos (publicar, editar y retirar).
  - Superadministrador: Ajustes, con la bitácora.
  - Afiliado tribunal: Mis defensas, con el saldo de defensas, la deuda de aportes y el saldo neto (CU-03).
  - Afiliado: los avisos vigentes en Mi estado de cuenta.
  - Sprint 3: catálogos de universidades, carreras y modalidades (RF-27), datos ampliados (RF-32), buscador de
    afiliados (RF-24), matriz con contacto y profesión (RF-20), reporte de defensas con subtotales por tribunal en Excel
    (RF-13), aviso del tope mensual (RF-34) y cambio de contraseña para todos los roles.
  - Pagos: el monto se calcula con los meses y no se edita; un afiliado con baja paga solo hasta saldar su deuda.
  - Aplicación web instalable (RF-35): manifiesto, íconos y service worker con página sin conexión. En localhost se
    instala desde Chrome o Edge; en un celular real hace falta publicarla con HTTPS (ver Despliegue).
  - Sprint 4: cambio obligatorio de la contraseña inicial, límite de intentos de ingreso por usuario, bitácora en la misma
    transacción que el cambio, protección contra el doble envío, confirmación antes de las acciones que no se deshacen,
    errores junto al campo sin perder lo escrito, pruebas automáticas, integración continua y despliegue.
  - Directorio: Parámetros (aporte mensual, monto por defensa, umbral de inactividad y tope de defensas por mes); cada
    cambio rige de inmediato y queda en la bitácora.
