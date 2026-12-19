# Fase 7 Hub+Windows (HW-F07) - Perfiles y PIN

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M3-01, RF-M3-02, RF-M3-03, RF-M3-04, RF-M3-05

## 1. Decisión de arquitectura

- El Hub es el único dueño de perfiles y reglas (art. 4). PIN guardado solo como hash robusto (art. 5). Propiedad del PIN: el escritorio y el panel definen el primer PIN solo en su primer acceso (excepción de arranque, decisión 3A); Roku y Android solo lo piden, nunca lo definen.
- Recencia por hora de guardado del servidor en todo dato por perfil (RF-M3-05).
- Gestión inicial de perfiles en Windows contra el Hub; la gestión completa por panel llega en HW-F18.

## 2. Contratos congelados antes de programar

- `GET/POST /api/v1/profiles`, `PATCH /api/v1/profiles/{id}` con `{ name, isChild, adultHidden }`. Nunca devuelven el PIN ni su hash.
- `PUT /api/v1/profiles/{id}/pin` solo desde escritorio o panel. Intentos con bloqueo temporal según la spec.
- `GET /api/v1/user-data?profileId=` devuelve favoritos, me gusta, ver después, progreso, historiales y filas ocultas del perfil.
- BD: `profiles(id, name, is_child, adult_hidden, pin_hash, created_at)`, `user_data(profile_id, item_ref, kind, payload_json, updated_at_server)` con PK `(profile_id, item_ref, kind)`.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub.Core/Profiles/`, `UseCases/Parental*`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/Views/Profiles*`, `ViewModels/Profiles*`

## 4. Comandos exactos

```powershell
dotnet ef migrations add Phase7Profiles --project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj --startup-project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet format --verify-no-changes 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sección 2 (solo lectura): contrato parental y PIN, patrón de hasheado. Sin porteo de código en esta fase.

## 6. Resultado ejecutable y checklist manual

Resultado: perfiles operan en el Hub y Windows los aplica en cada pantalla.

- [ ] Crear un perfil infantil y uno adulto; el infantil no ve adulto ni terror/erótico bloqueado
- [ ] PIN incorrecto varias veces seguidas: el bloqueo temporal se activa y se explica
- [ ] Buscar el PIN en claro y su hash en registros y respuestas: 0 coincidencias
- [ ] Un favorito hecho con perfil adulto no aparece en el espacio del infantil

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M3-01 | CRUD de perfiles en el Hub |
| RF-M3-02 | PIN con hash y bloqueo temporal |
| RF-M3-03 | Reglas de perfil infantil en servidor |
| RF-M3-04 | Ocultación global de adulto |
| RF-M3-05 | `user_data` por perfil con hora del servidor |
