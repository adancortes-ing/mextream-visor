# Fase 2 Android (A-F02) - Emparejamiento y perfil

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Android, rama `dev/android`, sin merge a `main`
- **Mapa:** A-F02. **Cubre:** RF-M9-01, RF-M9-02, RF-M9-04, RF-M3-01, RF-M3-03, RF-M3-04, RF-M3-05 (partes cliente)

## 1. Decisión de arquitectura

- Emparejamiento por código de un solo uso contra HW-F08; el token del dispositivo se guarda en Keystore. La huella del Hub se fija en el primer uso.
- El PIN de la casa no se define en Android: el escritorio y el panel son sus únicos dueños (excepción de arranque de HW-F07). Android solo lo pide cuando la acción lo exige.
- El filtrado por perfil lo decide el Hub; el cliente presenta lo recibido.

## 2. Contratos congelados antes de programar

- Consume `POST /api/v1/pairing/start`, `POST /api/v1/pairing/complete`, `GET /api/v1/profiles` y `GET /api/v1/user-data` de HW-F07/HW-F08, sin cambios.
- Revocado: conserva la última vista cacheada y avisa, igual que Roku y Windows.

## 3. Archivos afectados

- Backend: `01_mextream_android/app/src/main/java/app/mextream/visor/data/pairing/`
- Frontend: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/pairing/`, `ui/profile/`

## 4. Comandos exactos

```powershell
.\gradlew.bat :app:assembleDebug
.\gradlew.bat :app:testDebugUnitTest
.\gradlew.bat :app:lintDebug
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sección 2 (solo lectura): control parental y PIN, patrón de hasheado. Sin porteo al cliente.

## 6. Resultado ejecutable y checklist manual

Resultado: teléfono emparejado y perfil aplicado.

- [ ] Emparejar con el código mostrado en el Hub y abrir la app sin credenciales del proveedor
- [ ] Entrar como perfil infantil: ningún bloqueado en la vista
- [ ] Revocar el dispositivo: se corta el servicio y se conserva la última vista
- [ ] Android nunca ofrece definir el PIN de la casa

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M9-01 | Flujo de emparejamiento del cliente |
| RF-M9-02 | Token y alcance por dispositivo |
| RF-M9-04 | Revocación recibida |
| RF-M3-01 | Acceso a perfiles compartidos |
| RF-M3-03 | Filtrado infantil del Hub presentado |
| RF-M3-04 | Adulto oculto presentado |
| RF-M3-05 | Datos del perfil consumidos |
