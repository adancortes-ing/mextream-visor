# Fase 1 Hub+Windows (HW-F01) - Tareas de cimientos

- **Cubre:** RF-M0-01, RF-M0-02
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo en esta fase
- **Prerrequisito:** HW-F00 cerrada. El Hub corre en Ubuntu Server 24 (servicio systemd); el cliente corre en Windows 11. Son sistemas operativos distintos

## Backend

- [x] **T-BE-01:** Crear solución del Hub (ASP.NET Core + Core + Tests) para Ubuntu Server 24, publicada como `linux-x64` y ejecutada por la unidad `mextream-hub` de HW-F00 con recuperación automática. | Cubre: RF-M0-01, RF-M0-02 | Archivo: `01_mextream_hub/src/MeXtream.Hub/` | Hecho cuando: el servicio arranca solo tras reiniciar el servidor Ubuntu y `dotnet test` del Hub pasa en verde en desarrollo
- [x] **T-BE-02:** Endpoint `GET /api/v1/health` público y sobre de error único `{code,message,action,traceId}`. | Cubre: RF-M0-02 | Archivo: `01_mextream_hub/src/MeXtream.Hub/Controllers/HealthController.cs` y middleware de errores | Hecho cuando: una petición externa recibe el sobre de error con causa y acción, sin textos técnicos crudos
- [x] **T-BE-03:** PostgreSQL con EF Core sobre la base preparada en HW-F00 (loopback en el servidor), migración inicial `schema_migrations` aplicada al arrancar el servicio y configuración solo en `/etc/mextream/mextream.env`. | Cubre: RF-M0-02 | Archivo: `01_mextream_hub/src/MeXtream.Hub/Migrations/` | Hecho cuando: la migración aplica en la base vacía del servidor y ninguna cadena de conexión existe en el proyecto Windows 11

## Frontend

- [x] **T-FE-01:** Proyecto WPF + MVVM con ventana principal vacía, ThemeTokens oscuros y recursos solo en español. | Cubre: RF-M0-01, RF-M0-02 | Archivo: `01_mextream_windows/src/MeXtream.Windows/` | Hecho cuando: la ventana abre en oscuro y el formateo de fechas sigue la región del sistema
- [x] **T-FE-02:** Base de navegación MVVM (ViewModels pequeños por pantalla, sin monolitos) lista para las 5 pestañas. | Cubre: RF-M0-01 | Archivo: `01_mextream_windows/src/MeXtream.Windows/ViewModels/` | Hecho cuando: `dotnet build` de Windows pasa y no existe ningún ViewModel mayor de una responsabilidad

## Integración

- [x] **T-INT-01:** El cliente Windows 11 muestra el estado de conexión al Hub Ubuntu desde `GET /api/v1/health`, verificando la huella del certificado fijada en HW-F00. | Cubre: RF-M0-02 | Hecho cuando: con el servicio del Hub detenido en Ubuntu la ventana lo explica con acción posible, sin pantalla rota
