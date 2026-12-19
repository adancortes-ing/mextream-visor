# Fase 8 Hub+Windows (HW-F08) - Tareas de emparejamiento y red

- **Cubre:** RF-M9-01 a RF-M9-04
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo; prohibido `DpapiSecretStore`

## Backend

- [ ] **T-BE-01:** Códigos de emparejamiento de un solo uso con caducidad, guardados solo como hash. | Cubre: RF-M9-01 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Security/Pairing*` | Hecho cuando: reutilizar un código usado o caducado es rechazado con el sobre de error único
- [ ] **T-BE-02:** Tokens por dispositivo con hash en reposo, alcance de acceso y revocación inmediata. | Cubre: RF-M9-02, RF-M9-04 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Security/Devices*` | Hecho cuando: revocar un dispositivo corta su acceso sin afectar a los demás
- [ ] **T-BE-03:** HTTPS en la LAN con huella fijada en el primer emparejamiento y restricción a la red local. | Cubre: RF-M9-03 | Archivo: `01_mextream_hub/src/MeXtream.Hub/` (configuración de servicio) | Hecho cuando: un acceso desde fuera de la red local no recibe datos
- [ ] **T-BE-04:** Ruta de reporte de rechazos por límite de conexiones, propiedad de M9 (RF-M9-03), sin secretos en el payload. | Cubre: RF-M9-03 | Archivo: `01_mextream_hub/src/MeXtream.Hub/Controllers/DevicesController.cs` | Hecho cuando: el reporte queda registrado y acepta solo el token del dispositivo emisor

## Frontend

- [ ] **T-FE-01:** Flujo de emparejamiento en Windows con huella del Hub mostrada y token guardado en el almacén seguro del cliente. | Cubre: RF-M9-01 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/Pairing*` | Hecho cuando: tras emparejar, Windows abre el shell sin pedir credenciales del proveedor
- [ ] **T-FE-02:** Cliente HTTP con token por dispositivo y presentación del estado revocado con acción posible. | Cubre: RF-M9-02, RF-M9-04 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Services/HubClient*` | Hecho cuando: al revocar, Windows conserva la última vista cacheada y avisa de la pérdida del servicio

## Integración

- [ ] **T-INT-01:** Verificar que tras restaurar una copia del Hub (HW-F21) credenciales y vínculos siguen válidos, según el caso límite E-M9-13 de la spec. | Cubre: RF-M9-04 | Hecho cuando: el dispositivo emparejado antes del respaldo sigue emparejado tras restaurar, o queda revocado de forma explícita y visible
