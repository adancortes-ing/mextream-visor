# Fase 11 Hub+Windows (HW-F11) - Reproducción directa

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M5-04, RF-M5-05

## 1. Decisión de arquitectura

- Windows reproduce con libmpv en directo desde el proveedor; el Hub nunca intermedia el video (art. 4). El envoltorio de opciones se porta con cita (hwdec, buffers 5/20/60 s, tone mapping, pistas).
- El Hub entrega la URL jugable y los metadatos de pistas; el cliente no conoce credenciales del proveedor.
- Errores de reproducción con el sobre único: causa legible y acción posible, nunca el error crudo de mpv.

## 2. Contratos congelados antes de programar

- `GET /api/v1/playback/{itemRef}/url` (con token de dispositivo) devuelve `{ url, kind, audioTracks[], subtitleTracks[], expiresAtUtc }`. Para títulos de catálogo sin convertir, la URL apunta al proveedor (RF-M5-05).
- `POST /api/v1/playback/{itemRef}/error` registra el fallo visible para el usuario, anonimizado, sin credenciales.
- BD: sin cambios en esta fase.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub.Core/Playback/UrlResolver*`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/Playback/` (envoltorio libmpv), `Views/Player*`

## 4. Comandos exactos

```powershell
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet test 01_mextream_windows\tests\MeXtream.Windows.Tests\MeXtream.Windows.Tests.csproj
dotnet format --verify-no-changes 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj
```
Sin migraciones nuevas en esta fase.

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Piezas de la sección 1: envoltorio de opciones de libmpv y políticas de reproducción base. Cita obligatoria en cada pieza portada.

## 6. Resultado ejecutable y checklist manual

Resultado: película y serie reproducibles en Windows sin pasar por el Hub.

- [ ] Reproducir un título compatible y cambiar audio y subtítulos desde el reproductor
- [ ] Simular una URL caída: el mensaje explica la causa y la acción posible
- [ ] Confirmar en el Hub que por él no pasa el flujo de video (solo metadatos y URL)
- [ ] Sin red del proveedor, la app no se cuelga y el error se explica

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M5-04 | Reproductor Windows con libmpv portado con cita |
| RF-M5-05 | UrlResolver del Hub y errores explicados |
