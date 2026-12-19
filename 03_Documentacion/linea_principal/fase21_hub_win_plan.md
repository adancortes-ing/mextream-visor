# Fase 21 Hub+Windows (HW-F21) - Respaldo, exportación y borrado

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M10-01, RF-M10-04, RF-M10-05

## 1. Decisión de arquitectura

- Respaldo diario del Hub en carpeta propia del servidor, sin rutas fuera ni cifrado, tal cual (decisión del dueño en M10); el PIN viaja solo como hash (art. 5), nunca en claro. La protección la aporta el propio servidor.
- Exportación sin secretos con el esquema portado del puente; la importación es siempre acción explícita del usuario.
- Borrado y restablecimientos con confirmación y alcance definido por la spec; lo conservado nunca se toca.

## 2. Contratos congelados antes de programar

- `POST /api/v1/admin/backup/run` (panel) genera la copia en la carpeta del servidor y devuelve su nombre y hora.
- `GET /api/v1/export?profileId=` devuelve el paquete de datos de usuario sin credenciales, sin PIN en claro ni hash.
- `POST /api/v1/restore/preview` muestra qué se restauraría antes de aplicar nada.
- BD: `backups(id, file_name, created_at, kind)` de control en el Hub.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub.Core/Backup/`, `Logic/Contracts/Export*` (portado)
- Frontend: `01_mextream_windows/src/MeXtream.Windows/Views/Settings/Backup*`

## 4. Comandos exactos

```powershell
dotnet ef migrations add Phase21Backups --project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj --startup-project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet format --verify-no-changes 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Pieza de la sección 1: esquema de exportación sin secretos y su saneado. Cita obligatoria.

## 6. Resultado ejecutable y checklist manual

Resultado: respaldo diario, exportación limpia y restablecido seguro.

- [ ] Generar un respaldo y localizarlo en la carpeta propia del servidor
- [ ] Exportar un perfil y confirmar que no viajan credenciales ni PIN, ni en claro ni como hash
- [ ] Vista previa de restauración antes de aplicar: nada cambia sin confirmar
- [ ] Si la corrupción impide servir el panel, la restauración se ofrece por la vía local del servidor

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M10-01 | Respaldo diario en carpeta propia del servidor |
| RF-M10-04 | Exportación e importación sin secretos |
| RF-M10-05 | Borrado y restablecimientos acotados |
