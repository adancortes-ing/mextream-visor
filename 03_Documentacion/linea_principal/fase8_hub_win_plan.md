# Fase 8 Hub+Windows (HW-F08) - Emparejamiento y red local

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M9-01, RF-M9-02, RF-M9-03, RF-M9-04

## 1. Decisión de arquitectura

- Transporte (decisión de la Arquitecta, verificación asignada en M9): HTTPS en la LAN con certificado del Hub cuya huella se muestra al emparejar; el cliente la fija en el primer uso. Cada dispositivo recibe un token propio tras el código de un solo uso; el Hub guarda solo su hash. Razón: la red local comparte medio con otros dispositivos; un token por cliente permite revocar sin tocar a los demás (art. 5). Descartado: HTTP plano con secreto compartido (revocar uno obligaría a rotar todos).
- El código de emparejamiento es de un solo uso y caduca. Revocar corta el acceso al instante; el cliente conserva su caché navegable (decisión del dueño en M9).
- La ruta de reporte de rechazos por límite de conexiones es propiedad de M9 (RF-M9-03) y viaja con la credencial del dispositivo, sin secretos.

## 2. Contratos congelados antes de programar

- `POST /api/v1/pairing/start` (desde el cliente) devuelve código de un solo uso; `POST /api/v1/pairing/complete` (confirmado en Hub o escritorio) entrega el token del dispositivo una sola vez.
- `GET /api/v1/devices` y `DELETE /api/v1/devices/{id}` solo desde escritorio o panel.
- `POST /api/v1/devices/{id}/rejection-report` con `{ reason, atServerUtc }` para el reporte de límite de conexiones (RF-M1-03).
- BD: `pairing_codes(code_hash, expires_at, used_at)`, `devices(id, name, platform, token_hash, created_at, revoked_at, last_seen_at)`.
- Todo endpoint de datos exige `Authorization: Bearer <deviceToken>`. Sin token válido, ni las pantallas del Hub responden fuera de la LAN.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub.Core/Security/`, `Controllers/PairingController.cs`, `Controllers/DevicesController.cs`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/Views/Pairing*`, `Services/HubClient*`

## 4. Comandos exactos

```powershell
dotnet ef migrations add Phase8Pairing --project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj --startup-project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet test 01_mextream_windows\tests\MeXtream.Windows.Tests\MeXtream.Windows.Tests.csproj
dotnet format --verify-no-changes 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sin piezas de la sección 1 en esta fase; no se porta `DpapiSecretStore` (prohibido 6 del puente). El almacén de secretos del Hub es el almacén seguro del sistema operativo del servidor, decidido aquí: archivos del servicio fuera del repositorio.

## 6. Resultado ejecutable y checklist manual

Resultado: Windows emparejado por código, acceso por dispositivo revocable al instante.

- [ ] Emparejar Windows con el código de un solo uso; reutilizar el código falla
- [ ] Revocar el dispositivo en el Hub: pierde el servicio al instante y conserva su última vista cacheada
- [ ] Un acceso sin token o desde fuera de la red local no recibe respuesta de datos
- [ ] El reporte de rechazo por límite de conexiones llega al Hub y queda registrado sin secretos

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M9-01 | Código de un solo uso y token por dispositivo |
| RF-M9-02 | Alcance del acceso por credencial |
| RF-M9-03 | Red local estricta y reporte de rechazos |
| RF-M9-04 | Revocación y ciclo de vida de dispositivos |
