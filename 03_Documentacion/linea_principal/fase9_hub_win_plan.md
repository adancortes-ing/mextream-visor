# Fase 9 Hub+Windows (HW-F09) - Inicio, hero y Mi espacio

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M0-04, RF-M0-05, RF-M0-06

## 1. Decisión de arquitectura

- La composición editorial la calcula el Hub (qué filas, en qué orden, para qué perfil); Windows solo presenta. Razón: misma pantalla en Roku y Android sin recalcular (art. 4).
- Hero con imágenes estáticas, rotación cada 9 segundos con pausa al interactuar y sin reproducir video.
- Mi espacio concentra lo personal: Continuar viendo, Favoritos, Me gusta, Ver después y Recomendaciones; Inicio ya no los muestra.

## 2. Contratos congelados antes de programar

- `GET /api/v1/home?profileId=` devuelve bloques ordenados: `{ type: hero|continue|novelties|daily|sagas|genres, items[] }`, ya filtrados por perfil. Bloque sin contenido: se omite, nunca llega vacío.
- `GET /api/v1/my-space?profileId=` con los 5 bloques de la spec y su conjunto completo paginado.
- `PUT /api/v1/profiles/{id}/home-config` guarda filas de sagas (0 a 8, defecto 2) y de géneros (0 a 8, defecto 3).
- BD: `home_config(profile_id, saga_rows, genre_rows, updated_at_server)` PK `profile_id`. Sin tablas nuevas de contenido.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub.Core/Discovery/HomeComposer*`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/Views/Home*`, `Views/MySpace*`

## 4. Comandos exactos

```powershell
dotnet ef migrations add Phase9HomeConfig --project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj --startup-project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet format --verify-no-changes 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sección 2 (solo lectura): filas editoriales y selector de hero. Sin porteo en esta fase; el cálculo vive en el Hub.

## 6. Resultado ejecutable y checklist manual

Resultado: Inicio aligerado y Mi espacio reales con datos del Hub.

- [ ] Con un perfil sin actividad, Inicio muestra hero, fila diaria y filas de sagas y géneros, sin Continuar ni Novedades
- [ ] Favoritos, Me gusta y Ver después no aparecen en Inicio y sí en Mi espacio
- [ ] El hero rota solo, se pausa al interactuar y respeta el tipo de la pestaña
- [ ] Configurar 0 filas de sagas: la fila desaparece sin dejar hueco

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M0-04 | HomeComposer del Hub e Inicio en Windows |
| RF-M0-05 | Hero con semilla diaria compartida |
| RF-M0-06 | Bloques de Mi espacio con Ver todo |
