# Fase 20 Hub+Windows (HW-F20) - Caché offline de Windows

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M10-02, RF-M10-03

## 1. Decisión de arquitectura

- Caché local del cliente Windows en SQLite + FTS5 (constitución art. 2): último estado del Hub completo para navegar sin red, con cola de cambios offline de lista cerrada (favoritos, me gusta, ver después, progreso, visto, historiales y filas ocultas).
- Al volver el Hub, la conciliación la decide la hora de guardado del servidor; el reloj del cliente nunca manda (decisión M10).
- Caché de imágenes por dispositivo con límite de espacio configurable.

## 2. Contratos congelados antes de programar

- `GET /api/v1/sync/client-delta?since=` devuelve cambios del servidor posteriores a la marca guardada.
- `POST /api/v1/sync/client-changes` recibe la cola offline con su hora de cliente solo como dato adjunto; el servidor estampa la suya.
- BD local Windows: `cache_items`, `image_cache`, `pending_changes` según esta fase. BD del Hub: sin cambios.

## 3. Archivos afectados

- Backend: sin cambios en el Hub salvo el endpoint delta
- Frontend: `01_mextream_windows/src/MeXtream.Windows/Data/Cache/`, `Services/SyncClient*`

## 4. Comandos exactos

```powershell
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Debug
dotnet test 01_mextream_windows\tests\MeXtream.Windows.Tests\MeXtream.Windows.Tests.csproj
dotnet format --verify-no-changes 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj
```
Sin migraciones del Hub en esta fase.

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sin piezas de la sección 1 en esta fase.

## 6. Resultado ejecutable y checklist manual

Resultado: Windows autónomo sin Hub y conciliación limpia al volver.

- [ ] Detener el Hub: el catálogo cacheado se navega completo
- [ ] Hacer cambios offline de la lista cerrada y reconciliar al volver el Hub
- [ ] Un cambio más reciente en el servidor gana sobre el offline según su hora de guardado
- [ ] La caché de imágenes respeta el límite y limpia las más viejas

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M10-02 | Caché offline y conciliación por hora del servidor |
| RF-M10-03 | Caché de imágenes por dispositivo |
