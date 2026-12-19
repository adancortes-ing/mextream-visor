# Fase 6 Hub+Windows (HW-F06) - Sagas y compatibilidad

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M2-04, RF-M2-03, RF-M2-07

## 1. Decisión de arquitectura

- Sagas canónicas congeladas: el dato de 274 entradas y su matcher se portan tal cual desde el puente; solo la configuración del usuario puede ocultarlas, nunca editar el canon (eso llega en HW-F18).
- Compatibilidad declarativa por plataforma en el Hub (matriz de contenedores y códecs por destino), nunca hardcodeada a un reproductor (defecto prohibido 5).
- TV en vivo queda siempre ofrecida; la marca aplica solo a películas y series (decisión 2A). Un fallo de reproducción en vivo se trata en RF-M4-02.
- Títulos retirados: la entrada desaparece del catálogo visible y sus datos dormidos de usuario se reactivan si el título reaparece (patrón 1A).

## 2. Contratos congelados antes de programar

- `GET /api/v1/catalog/items` añade `compatibility: { windows, roku, android }` con valores `playable|convertible|blocked`.
- `GET /api/v1/catalog/sagas` y `GET /api/v1/catalog/sagas/{id}` con la lista de miembros ya normalizados.
- BD: `sagas(id, name)`, `saga_members(saga_id, provider_item_id)` con índice en `provider_item_id` desde la migración; `catalog_items` añade `compatibility_json`, `retired_at`.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub.Core/Assets/Sagas/`, `Logic/Sagas/`, `Logic/Catalog/Compatibility*`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/Views/Components/Saga*`

## 4. Comandos exactos

```powershell
dotnet ef migrations add Phase6SagasCompatibility --project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj --startup-project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet format --verify-no-changes 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md` antes de diseñar. Pieza obligatoria de la sección 1: catálogo canónico de sagas (`sagas.json`, 274 entradas) y su matcher. Cita obligatoria `Ported from ViuStream Pro: <ruta>` en el código y en la tarea.

## 6. Resultado ejecutable y checklist manual

Resultado: sagas agrupadas en el Hub y marca de compatibilidad por plataforma en cada título.

- [ ] Una saga conocida agrupa sus títulos en orden en Windows
- [ ] Las 274 sagas del canon están presentes y el matcher las reconoce en títulos de prueba saneados
- [ ] Un título marcado no compatible para Roku muestra su marca; un canal en vivo nunca la muestra
- [ ] Un título retirado desaparece del catálogo y no deja datos rotos

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M2-04 | Assets/Sagas + matcher portados con cita |
| RF-M2-03 | Matriz declarativa de compatibilidad del Hub |
| RF-M2-07 | `retired_at` y reactivación de datos dormidos |
