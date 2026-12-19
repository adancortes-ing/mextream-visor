# Fase 15 Hub+Windows (HW-F15) - Búsqueda central

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M6-01, RF-M6-02, RF-M6-03, RF-M6-04

## 1. Decisión de arquitectura

- La búsqueda vive solo en el Hub (decisión del dueño): índice incremental mantenido por sync, nunca reconstrucción total por sincronización (prohibido 8 del puente). PostgreSQL FTS con normalización de acentos en el Hub.
- Windows es solo presentación: selector de tipos, resultados agrupados y filtros por plataforma ya aplicados por el servidor.
- RF-M6-05 (teclado en Roku) es de la línea Roku (R-F07); su contrato nace aquí.

## 2. Contratos congelados antes de programar

- `GET /api/v1/search?q=&types=movie,series,channel&platform=windows&profileId=&page=1&pageSize=40` devuelve grupos por tipo con total por grupo.
- Sin resultados: lista vacía por grupo y mensaje con acción sugerida. Consulta vacía: respuesta inmediata sin tocar el índice.
- BD: tabla virtual FTS5 equivalente en PostgreSQL (`search_vector` tsvector con índice GIN actualizado por trigger de sync incremental). Sin tablas de cliente.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub.Core/Search/`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/Views/Search*`

## 4. Comandos exactos

```powershell
dotnet ef migrations add Phase15SearchIndex --project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj --startup-project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet format --verify-no-changes 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sin piezas de la sección 1 en esta fase: el índice es nuevo y no se porta la reconstrucción total heredada (prohibido 8).

## 6. Resultado ejecutable y checklist manual

Resultado: búsqueda global desde el Hub, filtrada por perfil y plataforma.

- [ ] Buscar con y sin acentos devuelve el mismo resultado
- [ ] El selector de tipos filtra sin perder el texto escrito
- [ ] Con perfil infantil, ningún bloqueado aparece en los resultados
- [ ] El atajo global abre la búsqueda desde cualquier pestaña

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M6-01 | Buscador global y selector de tipos en Windows |
| RF-M6-02 | Criterios de búsqueda en el Hub |
| RF-M6-03 | Índice servido por el Hub, incremental |
| RF-M6-04 | Filtro por plataforma aplicado en servidor |
