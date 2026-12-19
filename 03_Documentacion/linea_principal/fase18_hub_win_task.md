# Fase 18 Hub+Windows (HW-F18) - Tareas del panel del Hub

- **Cubre:** RF-M8-01, RF-M8-02, RF-M8-04
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo

## Backend

- [ ] **T-BE-01:** Sesión del panel con PIN de la casa, definición en el primer acceso y caducidad al cerrar el navegador. | Cubre: RF-M8-01 | Archivo: `01_mextream_hub/src/MeXtream.Hub/Pages/Panel/Auth*` | Hecho cuando: cerrar el navegador exige PIN de nuevo y la sesión no dura 30 días
- [ ] **T-BE-02:** Secciones de administración del panel (fuente, dispositivos, perfiles) sobre los contratos existentes. | Cubre: RF-M8-02 | Archivo: `01_mextream_hub/src/MeXtream.Hub/Pages/Panel/` | Hecho cuando: la fuente y los perfiles se administran igual que por API, sin rutas nuevas de datos
- [ ] **T-BE-03:** Correcciones puntuales de catálogo y visibilidad de sagas por usuario, sin editar el canon de 274. | Cubre: RF-M8-04 | Archivo: `01_mextream_hub/src/MeXtream.Hub/Controllers/Admin*` | Hecho cuando: ocultar una saga para un usuario no la borra para los demás

## Frontend

- [ ] **T-FE-01:** Panel web en español y tema oscuro único, solo accesible dentro de la red local. | Cubre: RF-M8-01, RF-M8-02 | Archivo: `01_mextream_hub/src/MeXtream.Hub/wwwroot/panel/` | Hecho cuando: desde fuera de la red local el panel no responde

## Integración

- [ ] **T-INT-01:** El panel muestra el estado del Hub (sync, dispositivos, respaldo) con datos reales, sin telemetría. | Cubre: RF-M8-02 | Hecho cuando: el estado refleja la última sync sin abrir herramientas externas
