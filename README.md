# Challenge Técnico .NET — Sistema de Documentación de Obra Pública

## Interpretación del Requerimiento

El sistema administra obras públicas y cada obra tiene documentación asociada. Algunos tipos de documento (pólizas, certificados, habilitaciones) tienen una naturaleza temporal y requieren fecha de vencimiento obligatoria, mientras que otros (planos, actas) son permanentes y no la necesitan.

Se necesita:

1. Que el sistema distinga qué tipos de documento requieren fecha de vencimiento
2. Que la fecha de vencimiento sea obligatoria **solo** para esos tipos
3. Que los documentos vencidos se identifiquen visualmente en la interfaz
4. Que solo usuarios con rol Administrador u Operador puedan cargar/editar documentos
5. Que el comportamiento existente para documentos sin vencimiento **no se altere**

---

## Definición y Diseño de Componentes

### Modelo de Datos

| Entidad | Campos clave | Propósito |
|---------|-------------|-----------|
| `Obra` | Id, Nombre, Ubicacion | Obra pública a la que se asocian documentos |
| `TipoDocumento` | Id, Nombre, **RequiereFechaVencimiento** | Define si un tipo exige fecha de vencimiento |
| `Documento` | Id, ObraId, TipoDocumentoId, Nombre, FechaCarga, **FechaVencimiento**, UsuarioCargaId | Documento asociado a una obra |
| `Usuario` | Id, NombreUsuario, Clave, NombreCompleto, **Rol** | Usuario del sistema con rol asignado |

### Roles

| Rol | Puede ver | Puede crear/editar | Puede eliminar |
|-----|-----------|-------------------|----------------|
| Administrador | Sí | Sí | Sí |
| Operador | Sí | Sí | No |
| Consultor | Sí | No | No |

### Backend

- **DocumentoController**: CRUD de documentos con validación server-side de vencimiento según tipo, endpoint AJAX para consultar si un tipo requiere vencimiento
- **CuentaController**: Autenticación por cookie con claims (NameIdentifier, Name, Role)
- **AutorizarRolAttribute**: Filtro de acción que valida el rol del usuario autenticado contra los roles permitidos

### Frontend

- **Vista Index**: Tabla de documentos con resaltado visual de vencidos (fila roja + badge), filtro por obra
- **Vistas Crear/Editar**: Formulario con indicador dinámico de campo requerido según tipo seleccionado
- **JavaScript**: Usa el diccionario `tiposConVencimiento` inyectado desde el servidor para mostrar/ocultar el indicador de obligatoriedad sin llamadas AJAX adicionales

---

## Propuesta de Solución Técnica

La regla de negocio ("este tipo requiere vencimiento") vive en la tabla `TipoDocumento` como un flag booleano `RequiereFechaVencimiento`. Esto permite:

- **Extensibilidad**: Agregar nuevos tipos con o sin vencimiento sin modificar código
- **Seguridad**: Validar server-side consultando el tipo en base de datos (no confiar en datos del cliente)
- **Compatibilidad**: Mantener el campo `FechaVencimiento` nullable en `Documento` para no forzar valores en tipos que no lo requieren

La autorización se resuelve con un filtro de acción personalizado (`AutorizarRolAttribute`) que lee el claim de rol del usuario autenticado y lo compara contra los roles permitidos por cada acción.

La propiedad calculada `EstaVencido` en el modelo `Documento` centraliza la lógica de vencimiento:
```csharp
public bool EstaVencido =>
    FechaVencimiento.HasValue && FechaVencimiento.Value.Date < DateTime.Today;
```

### Flujo de Creación de Documento

```
Usuario selecciona tipo → JS muestra/oculta indicador de obligatoriedad
     ↓
POST al servidor → Controller consulta TipoDocumento en BD
     ↓
¿RequiereFechaVencimiento && FechaVencimiento == null? → Error de validación
     ↓
Todo válido → Se persiste el documento
```

---

## Validaciones y Casos Borde

| Caso | Comportamiento |
|------|---------------|
| Tipo requiere vencimiento + fecha no cargada | Error de validación server-side |
| Tipo no requiere vencimiento + sin fecha | Se permite, campo queda null |
| Tipo no requiere vencimiento + con fecha | Se permite, se guarda la fecha |
| Documento con fecha vencimiento = hoy | **No** se considera vencido |
| Documento con fecha vencimiento = ayer | Se marca como vencido |
| Usuario Consultor intenta crear/editar | Acceso denegado (403) |
| Usuario Consultor lista documentos | Puede ver pero sin botones de acción |
| Cambio de tipo en edición | Se re-valida la obligatoriedad de vencimiento |
| Tipo de documento inexistente en request | Controller devuelve NotFound |

---

## Pruebas Mínimas

Incluidas en `tests/ObraPublica.Tests/DocumentoTests.cs`:

| Test | Verifica |
|------|----------|
| `Documento_ConFechaVencimientoPasada_EstaVencido` | Propiedad calculada con fecha pasada |
| `Documento_ConFechaVencimientoFutura_NoEstaVencido` | Propiedad calculada con fecha futura |
| `Documento_SinFechaVencimiento_NoEstaVencido` | Propiedad calculada con null |
| `Documento_ConFechaVencimientoHoy_NoEstaVencido` | Caso borde: hoy no es vencido |
| `Crear_TipoRequiereVencimientoSinFecha_RetornaVistaConError` | Validación server-side obligatoria |
| `Crear_TipoNoRequiereVencimientoSinFecha_CreaDocumento` | No se altera comportamiento sin vencimiento |
| `Crear_TipoRequiereVencimientoConFecha_CreaDocumento` | Creación exitosa con vencimiento |

---

## Ejecución

```bash
cd src/ObraPublica.Web
dotnet run
```

La aplicación usa base de datos en memoria (EF Core InMemory) con datos precargados.

### Usuarios de Prueba

| Usuario | Clave | Rol |
|---------|-------|-----|
| admin | admin123 | Administrador |
| operador | oper123 | Operador |
| consultor | cons123 | Consultor |

### Ejecutar Tests

```bash
cd tests/ObraPublica.Tests
dotnet test
```

---

## Estructura del Proyecto

```
legacy-net/
├── README.md
├── Scripts/
│   └── BaseDatos.sql
├── src/
│   └── ObraPublica.Web/
│       ├── Controllers/
│       │   ├── CuentaController.cs
│       │   ├── DocumentoController.cs
│       │   └── HomeController.cs
│       ├── Data/
│       │   ├── AppDbContext.cs
│       │   └── SeedDatos.cs
│       ├── Filters/
│       │   └── AutorizarRolAttribute.cs
│       ├── Models/
│       │   ├── Entidades/
│       │   │   ├── Documento.cs
│       │   │   ├── Obra.cs
│       │   │   ├── TipoDocumento.cs
│       │   │   └── Usuario.cs
│       │   ├── Enums/
│       │   │   └── RolUsuario.cs
│       │   └── ViewModels/
│       │       ├── DocumentoFormViewModel.cs
│       │       └── LoginViewModel.cs
│       ├── Views/
│       │   ├── Cuenta/Login.cshtml
│       │   ├── Documento/
│       │   │   ├── Crear.cshtml
│       │   │   ├── Editar.cshtml
│       │   │   └── Index.cshtml
│       │   └── Shared/_Layout.cshtml
│       ├── wwwroot/
│       │   ├── css/site.css
│       │   └── js/documento.js
│       ├── Program.cs
│       └── appsettings.json
└── tests/
    └── ObraPublica.Tests/
        ├── DocumentoTests.cs
        └── ObraPublica.Tests.csproj
```

---

## Notas Técnicas

- Las claves de usuario están en texto plano para este demo. En producción se usaría hashing (BCrypt/PBKDF2).
- Se usa EF Core InMemory para simplificar la ejecución. El script SQL en `Scripts/BaseDatos.sql` representa el esquema para SQL Server.
- La autenticación usa cookies con claims, patrón estándar de ASP.NET Core sin Identity.
