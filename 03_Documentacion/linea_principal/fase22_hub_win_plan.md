# Fase 22 Hub+Windows (HW-F22) - Remux: conversión

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M11-01, RF-M11-02, RF-M11-04

## 1. Decisión de arquitectura

- Remux de solo contenedor y pista de audio, bajo demanda. Nunca transcodificación de video (art. 4 y spec M11).
- Excepción acotada del art. 4 enmendado: el Hub sirve el archivo convertido solo dentro de la red local. Para un título convertido, la URL jugable de RF-M5-05 apunta al Hub; para el resto, sigue apuntando al proveedor.
- Si el proveedor actualiza el archivo de una entrada ya convertida, la conversión queda obsoleta y se reagenda sin dejar el título roto (E-M11-13).

## 2. Contratos congelados antes de programar

- `POST /api/v1/remux/{itemRef}/convert` (escritorio emparejado o panel) encola y devuelve estado.
- `GET /api/v1/remux/{itemRef}/status` devuelve `pending|converting|ready|failed|obsolete` con mensaje y acción en fallo.
- `GET /api/v1/playback/{itemRef}/url` (HW-F11) pasa a servir el archivo local del Hub cuando el estado es `ready`.
- BD: `remux_jobs(id, item_ref, requested_by, status, source_fingerprint, created_at, finished_at)` y `remux_files(item_ref, path, size_bytes, converted_at)`.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub.Core/Remux/`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/Views/ItemDetail*` (acción Convertir para TV)

## 4. Comandos exactos

```powershell
dotnet ef migrations add Phase22Remux --project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj --startup-project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet format --verify-no-changes 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sin piezas de la sección 1 en esta fase: el remux es nuevo, sin transcodificación.

## 6. Resultado ejecutable y checklist manual

Resultado: un título no compatible se convierte en el Hub y se reproduce desde él en la LAN.

- [ ] Convertir un título no compatible y reproducirlo en Windows
- [ ] Confirmar que el video del proveedor sigue yendo directo al cliente en los títulos sin convertir
- [ ] Forzar un fallo de conversión y leer causa y acción posibles
- [ ] Actualizar el origen en una prueba saneada y ver la conversión marcada obsoleta y reagendada

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M11-01 | Viabilidad y marcas en el Hub |
| RF-M11-02 | Remux bajo demanda y servido local |
| RF-M11-04 | Qué convierte exactamente, sin transcodificar |
