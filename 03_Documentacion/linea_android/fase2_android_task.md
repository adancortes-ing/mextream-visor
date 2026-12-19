# Fase 2 Android (A-F02) - Tareas de emparejamiento y perfil

- **Cubre:** RF-M9-01, RF-M9-02, RF-M9-04, RF-M3-01, RF-M3-03, RF-M3-04, RF-M3-05 (cliente)
- **Rama:** `dev/android` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md` (sección 2, solo lectura). Sin porteo
- **Prerrequisitos:** HW-F07 y HW-F08 congelados

## Backend

- [ ] **T-BE-01:** Emparejamiento contra HW-F08 con token y huella en Keystore. | Cubre: RF-M9-01, RF-M9-02 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/data/pairing/` | Hecho cuando: reutilizar el código falla y ninguna credencial del proveedor queda en la app
- [ ] **T-BE-02:** Sesión de perfil contra el contrato del Hub, con el filtrado decidido en el servidor. | Cubre: RF-M3-01, RF-M3-03, RF-M3-04, RF-M3-05 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/data/profile/` | Hecho cuando: el perfil infantil no recibe ningún bloqueado

## Frontend

- [ ] **T-FE-01:** Pantalla de emparejamiento con código legible y versión de la app visible en esta pantalla. | Cubre: RF-M9-01 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/pairing/` | Hecho cuando: la versión se localiza aquí sin abrir ajustes (que Android no tiene en la app)
- [ ] **T-FE-02:** Selector de perfil y pedido de PIN sin ofrecer definir el PIN de la casa. | Cubre: RF-M3-01, RF-M3-02 (solo pedido) | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/profile/` | Hecho cuando: ningún flujo de Android crea el PIN de la casa

## Integración

- [ ] **T-INT-01:** Revocación recibida conservando la última vista. | Cubre: RF-M9-04 | Hecho cuando: al revocar, la app avisa y no pierde la vista cacheada
