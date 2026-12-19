# Fase 3 Hub+Windows (HW-F03) - Fuente y primera sync

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M1-01, RF-M1-02, RF-M1-03

## 1. Decisión de arquitectura

- La fuente del proveedor se configura y sincroniza únicamente en el Hub (art. 4). Windows solo consume estado ya sincronizado. Descartado: sincronizar desde el cliente (multiplicaría credenciales y trabajo por dispositivo).
- Sync por generaciones con lotes: el catálogo visible cambia solo al cerrar una generación completa; nunca se muestra una sync a medias. Razón: patrón probado del puente (SyncCatalogHandler).
- Panel mínimo de esta fase: solo gestión de la fuente. El panel completo llega en HW-F18.

## 2. Contratos congelados antes de programar

- `POST /api/v1/source` (panel, sesión de navegador) guarda tipo Xtream, URL y credenciales cifradas en el Hub; respuesta sin secretos.
- `POST /api/v1/sync/run` y `GET /api/v1/sync/status` devuelven `{ generation, phase, percent, message, action }` con el sobre de error único.
- `GET /api/v1/catalog/state` devuelve `{ generation, lastSyncUtc, accountState, pendingChanges }` para clientes.
- BD: `sources(id, kind, url, credentials_enc, created_at)`, `sync_generations(id, source_id, started_at, finished_at, status, counts_json)`, `catalog_items` cruda de esta fase: `provider_item_id, source_id, kind, title_raw, year_raw, container_raw, external_url_ref`. Índices: PK y `catalog_items(source_id, provider_item_id)` único (nunca dos filas por identidad, decisión 5A).

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub.Core/Sync/`, `Data/Networking/Xtream*`, `Data/Persistence/`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/Services/CatalogState*`

## 4. Comandos exactos

```powershell
dotnet ef migrations add Phase3SourceSync --project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj --startup-project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet test 01_mextream_windows\tests\MeXtream.Windows.Tests\MeXtream.Windows.Tests.csproj
dotnet format --verify-no-changes 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Piezas de la sección 1: clientes Xtream, reglas de fuentes (identidad SHA-256, errores HTTP tipados) y patrón de ciclo de sync. Toda pieza portada con cita `Ported from ViuStream Pro: <ruta>` en código y tarea.

## 6. Resultado ejecutable y checklist manual

Resultado: el Hub sincroniza la fuente y Windows muestra el estado del catálogo.

- [ ] Configurar la fuente en el Hub y lanzar la sync viendo fases y porcentaje reales
- [ ] Windows muestra generación, última sync y estado de la cuenta, sin pedir credenciales
- [ ] Un fallo HTTP del proveedor se explica con causa y acción posible
- [ ] Buscar en el repositorio: ninguna credencial fuera del Hub (0 coincidencias)

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M1-01 | Panel mínimo de fuente y cifrado en el Hub |
| RF-M1-02 | SyncCatalog por generaciones y lotes |
| RF-M1-03 | `GET /api/v1/catalog/state` consumido por Windows |
