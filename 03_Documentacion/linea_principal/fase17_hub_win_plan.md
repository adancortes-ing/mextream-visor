# Fase 17 Hub+Windows (HW-F17) - Qué ver y similares

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M7-02, RF-M7-05

## 1. Decisión de arquitectura

- Selección diaria y similares se calculan en el Hub con señales de gusto por perfil (favoritos, me gusta, progreso), peso 0.6 heredado como referencia de la sección 2 del puente: se lee, se reimplementa libre, sin portar código.
- La fila diaria ya nace en HW-F09; esta fase la completa con sesgo real y alimenta la ficha.

## 2. Contratos congelados antes de programar

- `GET /api/v1/discovery/daily?profileId=` devuelve la selección del día, estable durante el día.
- `GET /api/v1/catalog/items/{id}/similar?profileId=&limit=12` devuelve similares ordenados por afinidad, nunca el propio título ni bloqueados del perfil.
- BD: `taste_signals(profile_id, item_ref, kind, weight, updated_at_server)` alimentada desde `user_data`.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub.Core/Discovery/SimilarService*`, `Discovery/DailyPick*`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/Views/ItemDetail*`, `Views/Home*`

## 4. Comandos exactos

```powershell
dotnet ef migrations add Phase17TasteSignals --project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj --startup-project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet format --verify-no-changes 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sección 2 (lectura obligatoria): similares y su caché de señales con peso 0.6, y filas editoriales. Sin porteo: diseño nuevo en el Hub.

## 6. Resultado ejecutable y checklist manual

Resultado: la ficha ofrece similares y la selección diaria usa los gustos del perfil.

- [ ] Dos fichas distintas muestran similares distintos y coherentes
- [ ] Sin señales de gusto, la selección diaria es aleatoria filtrada por perfil
- [ ] La selección diaria no cambia al cerrar y abrir la app el mismo día
- [ ] Quitar el último favorito devuelve la selección a aleatoria filtrada

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M7-02 | Selección diaria en el Hub |
| RF-M7-05 | Similares en la ficha servidos por el Hub |
