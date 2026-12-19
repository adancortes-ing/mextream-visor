# Fase 13 Hub+Windows (HW-F13) - Guía EPG en el Hub

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M4-04, RF-M4-03, RF-M4-05

## 1. Decisión de arquitectura

- El proveedor no entrega EPG: el Hub descubre guías con el algoritmo propio `guides-v5` y el parser XMLTV, portados con cita. Corre solo en el Hub; los clientes reciben la guía ya mapeada.
- Ranking de mapeo con prioridades heredadas 100/60/40/30/25 y conversión de zonas horarias en el Hub.
- Ajuste manual de mapeo solo desde el panel (HW-F18 consume el mismo contrato).

## 2. Contratos congelados antes de programar

- `GET /api/v1/epg/channels/{channelId}?date=YYYY-MM-DD` devuelve programas con inicio y fin en hora del servidor y título.
- `GET /api/v1/epg/now-next?channelIds=` devuelve el programa actual y el siguiente por canal.
- `PUT /api/v1/epg/mappings` (panel) guarda el mapeo manual canal a guía con su prioridad.
- BD: `epg_guides(id, url, priority)`, `epg_programs(channel_ref, guide_id, starts_at_utc, ends_at_utc, title)` con índice `(channel_ref, starts_at_utc)`, `epg_mappings(channel_ref, guide_id, manual)`.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub.Core/Epg/`, `Data/Networking/Xmltv*`
- Frontend: sin pantalla nueva en esta fase; el consumo llega en HW-F14

## 4. Comandos exactos

```powershell
dotnet ef migrations add Phase13Epg --project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj --startup-project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet format --verify-no-changes 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Piezas de la sección 1: descubrimiento de guías (`guides-v5`), parser XMLTV, ranking y conversión de zonas. Cita obligatoria en cada pieza.

## 6. Resultado ejecutable y checklist manual

Resultado: el Hub sirve la guía de hoy y mañana ya mapeada.

- [ ] La guía de un canal coincide con el programa real ahora
- [ ] Ahora y siguiente responden para una lista de canales en una sola llamada
- [ ] Un mapeo manual desde el contrato del panel corrige un canal mal emparejado
- [ ] Sin guía disponible, la respuesta explica el estado sin inventar programas

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M4-04 | Guía generada y servida por el Hub |
| RF-M4-03 | Ahora y siguiente por canal |
| RF-M4-05 | Mapeo manual solo en el panel |
