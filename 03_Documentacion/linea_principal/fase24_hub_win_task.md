# Fase 24 Hub+Windows (HW-F24) - Tareas de entrega

- **Cubre:** RF-M12-01, RF-M12-02, RF-M12-06
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Porteo: verificación de firmas con claves nuevas (sección 1), con cita; instalador anterior solo lectura (sección 2)

## Backend

- [ ] **T-BE-01:** Verificación de firmas ECDSA P-256 + SHA-256 del manifiesto con claves nuevas fuera del repositorio. | Cubre: RF-M12-01, RF-M12-02 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Updates/` | Hecho cuando: un manifiesto alterado es rechazado y la cita `Ported from ViuStream Pro: <ruta>` está en código y tarea
- [ ] **T-BE-02:** Servicio instalable del Hub para Ubuntu 24 con arranque automático y carpeta de datos propia. | Cubre: RF-M12-02 | Archivo: `01_mextream_hub/deploy/ubuntu/` | Hecho cuando: tras reiniciar el servidor el Hub responde sin tocar nada

## Frontend

- [ ] **T-FE-01:** Único MSI por usuario sin administrador para Windows, con desinstalación limpia. | Cubre: RF-M12-01 | Archivo: `01_mextream_windows/installer/` | Hecho cuando: se instala en una cuenta sin privilegios y no existe variante para todos los usuarios

## Integración

- [ ] **T-INT-01:** Guías de entrega de ambas plataformas probadas de punta a punta por una persona que no las escribió. | Cubre: RF-M12-06 | Hecho cuando: la instalación se completa siguiendo solo la guía, sin ayuda
