# Fase 2 Roku (R-F02) - Emparejamiento Roku

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Roku, rama `dev/roku`, sin merge a `main`
- **Mapa:** R-F02. **Cubre:** RF-M9-01, RF-M9-02, RF-M9-04 (partes cliente)

## 1. Decisión de arquitectura

- El Roku pide un código de un solo uso al Hub y lo muestra en pantalla; la confirmación la hace escritorio o panel (contrato HW-F08). El token del dispositivo se guarda en el registro seguro del canal, nunca en texto plano del paquete.
- Al revocarlo, el canal conserva su última vista navegable y avisará de la pérdida del servicio (decisión M9).

## 2. Contratos congelados antes de programar

- Consume sin cambios: `POST /api/v1/pairing/start`, `POST /api/v1/pairing/complete`, token por dispositivo de HW-F08.
- Huella del certificado del Hub fijada en el primer emparejamiento, igual que en Windows.
- Sin base de datos local nueva: solo el token y la huella en el registro del canal.

## 3. Archivos afectados

- Backend: `01_mextream_roku/source/Pairing*`, `source/HubClient*`
- Frontend: `01_mextream_roku/components/Pairing*`

## 4. Comandos exactos

```powershell
.\tools\package.ps1 -SourceDir 01_mextream_roku
.\tools\deploy.ps1 -SourceDir 01_mextream_roku -DeviceIp <IP_DEL_ROKU_EN_MODO_DESARROLLADOR>
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sin porteo en esta fase.

## 6. Resultado ejecutable y checklist manual

Resultado: el Roku queda emparejado al Hub y obedece la revocación.

- [ ] El canal muestra el código y queda emparejado tras confirmar en el Hub
- [ ] Reutilizar el código en otro dispositivo falla
- [ ] Revocar en el Hub: el servicio se corta al instante y la última vista sigue navegable
- [ ] La versión del canal se ve en la pantalla de emparejamiento (RF-M12-04 es de Android; en Roku la versión vive dentro del canal, RF-M12-03)

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M9-01 | Flujo de código de un solo uso en el cliente |
| RF-M9-02 | Token y alcance del acceso |
| RF-M9-04 | Revocación recibida por el cliente |
