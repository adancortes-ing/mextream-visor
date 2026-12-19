# Fase 19 Hub+Windows (HW-F19) - Ajustes, diagnóstico y recuperación

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M8-03, RF-M8-05, RF-M8-06

## 1. Decisión de arquitectura

- Ajustes del escritorio con sus secciones vigentes (RF-M8-03): persistencia local del dispositivo para tema de volumen y preferencias de audio y subtítulos; el ajuste de siguiente episodio ya vive por perfil (HW-F12).
- Diagnóstico en dos niveles (art. 6): nivel automatizado sin red ni credenciales; nivel de realidad manual y documentado con cuenta real, nunca automatizado.
- Recuperación del PIN de la casa por ruta local del servidor (decisión del dueño, opción A): consola del Hub o archivos del contenedor en la máquina del servidor. Ninguna vía de red sin autenticar. La acción limpia el PIN y el acceso siguiente lo define de nuevo; el PIN viejo nunca se recupera por ser solo hash. Mecanismo concreto fijado aquí: comando local `MeXtream.Hub reset-pin --local-console` que exige consola interactiva del servidor y confirmación reforzada escrita; en Docker, `docker exec` equivalente. Este mecanismo es decisión de la Arquitecta.

## 2. Contratos congelados antes de programar

- Ajustes locales de Windows: volumen, pista de audio y subtítulos preferidas, persisten sin Hub.
- `GET /api/v1/diagnostics/health` (panel y escritorio emparejado) devuelve estado de sync, dispositivos y último respaldo, sin secretos.
- Comando local del servidor sin endpoint de red: `reset-pin` con confirmación reforzada; registra el evento sin PIN en el log.
- BD: sin cambios.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub/Commands/ResetPin*`, `Controllers/DiagnosticsController.cs`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/Views/Settings*`

## 4. Comandos exactos

```powershell
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet test 01_mextream_windows\tests\MeXtream.Windows.Tests\MeXtream.Windows.Tests.csproj
dotnet format --verify-no-changes 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
dotnet format --verify-no-changes 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj
```
Sin migraciones nuevas en esta fase.

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sección 2 (solo lectura): matriz de pruebas manuales por fase como plantilla de las rondas de realidad. Sin porteo.

## 6. Resultado ejecutable y checklist manual

Resultado: ajustes persistentes, diagnóstico legible y recuperación local segura.

- [ ] Cambiar volumen y pista preferida, reiniciar Windows y comprobar que persisten
- [ ] El diagnóstico muestra sync, dispositivos y respaldo sin ningún secreto
- [ ] Con el PIN perdido, la ruta local del servidor lo limpia y el acceso siguiente pide uno nuevo
- [ ] Intentar la recuperación por red sin autenticar: no existe camino posible

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M8-03 | Ajustes del escritorio |
| RF-M8-05 | Diagnóstico en dos niveles |
| RF-M8-06 | Restablecimiento local con confirmación reforzada |
