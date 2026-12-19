# Fase 12 Hub+Windows (HW-F12) - Progreso y siguiente episodio

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M5-02, RF-M5-03, RF-M5-06

## 1. Decisión de arquitectura

- Progreso por perfil en el Hub con políticas heredadas (reanudación si pasa 2 % y 2 min, visto al 90 %, guardado cada 5 s) portadas con cita. La recencia la decide la hora del servidor.
- Ajuste único de siguiente episodio: activo muestra cuenta atrás de 10 s configurable; inactivo devuelve a la ficha. Sin duplicar interruptores por superficie.

## 2. Contratos congelados antes de programar

- `PUT /api/v1/progress/{itemRef}` `{ positionSec, durationSec, profileId }` devuelve el estado resultante (continuar, visto o ignorado según política).
- `GET /api/v1/profiles/{id}/continue` devuelve la fila de continuar con episodio pendiente por serie, no títulos sueltos.
- `PUT /api/v1/profiles/{id}/preferences` guarda el ajuste único `autoNextEpisode` y `autoNextCountdownSec`.
- BD: `playback_progress(profile_id, item_ref, position_sec, duration_sec, updated_at_server)` PK compuesta; `profile_preferences` dentro de `user_data` kind `preferences`.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub.Core/Playback/Progress*`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/Playback/`, `Views/Player*`

## 4. Comandos exactos

```powershell
dotnet ef migrations add Phase12Progress --project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj --startup-project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet format --verify-no-changes 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Piezas de la sección 1: políticas de reproducción (2 %/2 min, 90 %, guardado 5 s). Cita obligatoria.

## 6. Resultado ejecutable y checklist manual

Resultado: continuar viendo real y siguiente episodio automático controlado.

- [ ] Avanzar un episodio a la mitad, salir y reanudar en el segundo exacto
- [ ] Llegar al 90 %: el título pasa a visto y sale de Continuar viendo
- [ ] Con el ajuste activo, al terminar un episodio aparece la cuenta atrás de 10 s y arranca el siguiente
- [ ] Con el ajuste inactivo, al terminar vuelve a la ficha sin reproducir nada

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M5-02 | Fila Continuar viendo por episodio |
| RF-M5-03 | Políticas de progreso portadas con cita |
| RF-M5-06 | Ajuste único y cuenta atrás configurable |
