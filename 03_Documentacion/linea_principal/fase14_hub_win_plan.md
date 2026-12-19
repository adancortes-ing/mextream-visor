# Fase 14 Hub+Windows (HW-F14) - TV en vivo en Windows

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M4-01, RF-M4-02, RF-M4-06

## 1. Decisión de arquitectura

- Pantalla de TV de 3 zonas (lista, reproductor, guía) consumiendo la guía del Hub; sin pantalla dividida (queda fuera por diseño del puente, sección 2).
- El canal en vivo se reproduce directo desde el proveedor al cliente, con el mismo reproductor de HW-F11. Los límites de conexión del proveedor se respetan y el rechazo se reporta por la ruta de M9 (HW-F08).
- Favoritos e historial de canales: datos por perfil en el Hub.

## 2. Contratos congelados antes de programar

- `GET /api/v1/live/channels` devuelve canales con `now` y `next` ya resueltos por el Hub.
- `GET /api/v1/playback/live/{channelRef}/url` devuelve la URL jugable directa del proveedor.
- `PUT /api/v1/user-data/channels` guarda favoritos e historial por perfil con hora del servidor.
- BD: sin cambios en esta fase; favoritos e historial van a `user_data`.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub.Core/Live/`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/Views/LiveTv*`, `ViewModels/LiveTv*`

## 4. Comandos exactos

```powershell
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet test 01_mextream_windows\tests\MeXtream.Windows.Tests\MeXtream.Windows.Tests.csproj
dotnet format --verify-no-changes 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj
```
Sin migraciones nuevas en esta fase.

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sección 2 (solo lectura): pantalla de TV y enriquecimiento de canales, límites de conexión sin pantalla dividida. Sin porteo de código en esta fase.

## 6. Resultado ejecutable y checklist manual

Resultado: TV en vivo completa en Windows con guía del Hub.

- [ ] Cambiar de canal y ver el programa actual en la lista y en la guía
- [ ] Marcar un favorito y encontrarlo en su sección al volver
- [ ] Al salir de la pestaña TV el audio se detiene; al volver, el canal sigue en su sitio
- [ ] Un canal sin guía se muestra con estado explicado, sin romper la lista

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M4-01 | Pantalla de TV de 3 zonas |
| RF-M4-02 | Reproducción de canal en vivo y sus errores |
| RF-M4-06 | Favoritos e historial de canales por perfil |
