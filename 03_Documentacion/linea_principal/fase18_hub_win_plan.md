# Fase 18 Hub+Windows (HW-F18) - Panel del Hub

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M8-01, RF-M8-02, RF-M8-04

## 1. Decisión de arquitectura

- Panel web servido por el propio Hub en la red local, con la misma identidad oscura y español único. Sesión recordada solo mientras vive la sesión del navegador (decisión 6C literal, no 30 días).
- Primer acceso sin PIN definido: el panel ofrece definir el PIN de la casa (excepción de arranque, decisión 3A). Después, el PIN protege el panel.
- Catálogo y sagas administrables desde el panel consumen los contratos ya congelados; el canon de sagas sigue congelado (solo visibilidad por usuario).

## 2. Contratos congelados antes de programar

- Base del panel: `https://<hub-en-lan>:5081/panel/`. Endpoints de sesión: `POST /panel/auth/pin` y `POST /panel/auth/logout`.
- `GET /api/v1/admin/catalog` y `PATCH /api/v1/admin/catalog/{id}` para correcciones puntuales del catálogo normalizado.
- `GET /api/v1/admin/sagas` y preferencias de visibilidad por usuario, sin editar las 274 del canon.
- BD: sin cambios salvo `panel_sessions` efímera en memoria del servicio (no persiste tras reiniciar el Hub).

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub/Pages/Panel/`, `Controllers/Admin*`
- Frontend: panel Razor servido por el Hub en `01_mextream_hub/src/MeXtream.Hub/wwwroot/panel/`

## 4. Comandos exactos

```powershell
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet format --verify-no-changes 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
```
Sin migraciones nuevas; sin proyecto Windows en esta fase.

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sin piezas de la sección 1 en esta fase.

## 6. Resultado ejecutable y checklist manual

Resultado: panel completo de administración en la red local.

- [ ] Primer acceso ofrece definir el PIN; después pide el PIN de la casa
- [ ] Cerrar la pestaña del navegador cierra la sesión del panel
- [ ] Corregir un título del catálogo en el panel y verlo corregido en Windows
- [ ] Ocultar una saga del canon para un usuario sin borrarla del catálogo global

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M8-01 | Sesión del panel con PIN y alcance local |
| RF-M8-02 | Secciones de administración del panel |
| RF-M8-04 | Catálogo y sagas administrables |
