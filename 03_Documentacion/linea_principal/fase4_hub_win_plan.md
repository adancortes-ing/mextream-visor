# Fase 4 Hub+Windows (HW-F04) - Fuentes M3U y novedades

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M1-04, RF-M1-05, RF-M1-06, RF-M1-07

## 1. Decisión de arquitectura

- Segunda vía de fuente: archivo M3U subido al Hub y RSS/URL M3U opcional, con la misma generación de sync de HW-F03. Una sola ruta de sync por comportamiento (defecto prohibido 3 del puente).
- Novedades: conjunto calculado al cerrar la generación (primera sync de cada fuente y syncs en vivo con cambios), ventana de 7 días. Descartado: recalcular novedades en cada lectura.
- Clientes ante el Hub (RF-M1-07): el contrato de comportamiento queda aquí; el consumo completo con caché llega en HW-F20.

## 2. Contratos congelados antes de programar

- `POST /api/v1/sync/run` acepta `{ sourceId }` para cualquier fuente; `GET /api/v1/catalog/novelties` devuelve ítems con `firstSeenGeneration`.
- `GET /api/v1/catalog/state` añade `lastChangeUtc`. Sin fuente accesible responde el sobre de error con acción "revisar la fuente en el Hub".
- BD: `catalog_items` añade `first_seen_generation`, `last_seen_generation`. Sin tablas nuevas salvo extender `sources.kind` a `m3u_file`.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub.Core/Data/Networking/M3u*`, `Sync/Novelties*`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/ViewModels/Home*`

## 4. Comandos exactos

```powershell
dotnet ef migrations add Phase4M3uNovelties --project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj --startup-project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet test 01_mextream_windows\tests\MeXtream.Windows.Tests\MeXtream.Windows.Tests.csproj
dotnet format --verify-no-changes 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Piezas de la sección 1: parseo y clasificación M3U. Cita obligatoria en cada pieza portada.

## 6. Resultado ejecutable y checklist manual

Resultado: segunda fuente operativa por archivo y novedades visibles como dato para Inicio.

- [ ] Subir un archivo M3U al Hub y sincronizarlo sin errores
- [ ] Una lista M3U malformada produce error explicado, sin romper el catálogo anterior
- [ ] Tras una sync con cambios, las novedades aparecen; tras una sin cambios, la lista queda vacía
- [ ] Apagar el Hub y confirmar en Windows el comportamiento ante el Hub caído

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M1-04 | Cálculo de novedades al cerrar generación |
| RF-M1-05 | Clasificación y correcciones de listas M3U |
| RF-M1-06 | Fuente M3U por archivo en el Hub |
| RF-M1-07 | Contrato de estado y errores del cliente ante el Hub |
