# Fase 5 Hub+Windows (HW-F05) - Normalización del catálogo

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M2-01, RF-M2-02, RF-M2-05, RF-M2-08

## 1. Decisión de arquitectura

- Normalización una sola vez en la frontera única del Hub: título limpio, año y calidad deducidos, género saneado. Los clientes nunca recalculan ni saneán por superficie (defectos prohibidos 1 y 5 del puente).
- Sin desduplicación: cada entrada del proveedor es un ítem; la identidad exacta reutiliza fila (decisión 5A), nunca se fusionan títulos distintos.
- Contenido adulto: etiqueta calculada en el Hub; el filtrado por perfil llega en HW-F07.

## 2. Contratos congelados antes de programar

- `GET /api/v1/catalog/items?kind=movie|series&page=1&pageSize=60` devuelve `{ providerItemId, titleClean, year, quality, genres[], containerKind, isAdult, providerCategory }`.
- BD: `catalog_items` añade `title_clean, year_norm, quality_norm, genres_norm, is_adult`. Índice de apoyo desde la migración: `(is_adult, kind)`.
- La categoría del proveedor viaja como eje secundario, nunca como género.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub.Core/Logic/Normalization/`, `Logic/Titles/`, `Logic/Catalog/`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/ViewModels/Catalog*`

## 4. Comandos exactos

```powershell
dotnet ef migrations add Phase5Normalization --project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj --startup-project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet test 01_mextream_windows\tests\MeXtream.Windows.Tests\MeXtream.Windows.Tests.csproj
dotnet format --verify-no-changes 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Piezas de la sección 1: `TitleCleaner` y `title-noise.json`, normalizadores y `GenreHygiene`. Cita obligatoria en cada pieza portada.

## 6. Resultado ejecutable y checklist manual

Resultado: el catálogo servido por el Hub ya viene limpio y Windows solo lo presenta.

- [ ] Títulos con ruido de proveedor se muestran limpios sin recortar el centro del nombre
- [ ] Año y calidad deducidos coinciden con lo que declara la entrada
- [ ] Ningún género mostrado es una categoría basura del proveedor
- [ ] Dos entradas distintas con el mismo título siguen siendo dos ítems (sin desduplicación)

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M2-01 | Normalizadores del Hub |
| RF-M2-02 | Identidad exacta sin fusión de títulos |
| RF-M2-05 | Categoría del proveedor como eje secundario |
| RF-M2-08 | Etiqueta `is_adult` calculada en el Hub |
