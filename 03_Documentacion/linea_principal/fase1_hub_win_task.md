# Fase 1 Hub+Windows (HW-F01) - Tareas de cimientos

- **Cubre:** RF-M0-01, RF-M0-02
- **Rama:** `main` (Hub y Windows mergean a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo en esta fase

## Backend

- [ ] **T-BE-01:** Crear solución del Hub (ASP.NET Core + Core + Tests) con arranque de servicio residente y recuperación automática. | Cubre: RF-M0-01, RF-M0-02 | Archivo: `01_mextream_hub/src/MeXtream.Hub/` | Hecho cuando: el servicio arranca solo tras reiniciar la máquina y `dotnet test` del Hub pasa en verde
- [ ] **T-BE-02:** Endpoint `GET /api/v1/health` público y sobre de error único `{code,message,action,traceId}`. | Cubre: RF-M0-02 | Archivo: `01_mextream_hub/src/MeXtream.Hub/Controllers/HealthController.cs` y middleware de errores | Hecho cuando: una petición externa recibe el sobre de error con causa y acción, sin textos técnicos crudos
- [ ] **T-BE-03:** PostgreSQL con EF Core, migración inicial `schema_migrations` y configuración solo del lado del servidor. | Cubre: RF-M0-02 | Archivo: `01_mextream_hub/src/MeXtream.Hub/Migrations/` | Hecho cuando: la migración aplica en una base vacía y ninguna cadena de conexión existe en el proyecto Windows

## Frontend

- [ ] **T-FE-01:** Proyecto WPF + MVVM con ventana principal vacía, ThemeTokens oscuros y recursos solo en español. | Cubre: RF-M0-01, RF-M0-02 | Archivo: `01_mextream_windows/src/MeXtream.Windows/` | Hecho cuando: la ventana abre en oscuro y el formateo de fechas sigue la región del sistema
- [ ] **T-FE-02:** Base de navegación MVVM (ViewModels pequeños por pantalla, sin monolitos) lista para las 5 pestañas. | Cubre: RF-M0-01 | Archivo: `01_mextream_windows/src/MeXtream.Windows/ViewModels/` | Hecho cuando: `dotnet build` de Windows pasa y no existe ningún ViewModel mayor de una responsabilidad

## Integración

- [ ] **T-INT-01:** Windows muestra estado de conexión al Hub desde `GET /api/v1/health`. | Cubre: RF-M0-02 | Hecho cuando: con el Hub apagado la ventana lo explica con acción posible, sin pantalla rota
