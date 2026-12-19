# Fase 21 Hub+Windows (HW-F21) - Tareas de respaldo y exportación

- **Cubre:** RF-M10-01, RF-M10-04, RF-M10-05
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Porteo: esquema de exportación sin secretos (sección 1), con cita

## Backend

- [ ] **T-BE-01:** Respaldo diario tal cual en la carpeta propia del servidor, con el PIN solo como hash y registro de copias. | Cubre: RF-M10-01 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Backup/` | Hecho cuando: la copia existe en la carpeta del servidor y no contiene el PIN en claro
- [ ] **T-BE-02:** Exportación sin secretos portada (credenciales fuera, PIN fuera incluso como hash) e importación explícita. | Cubre: RF-M10-04 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Logic/Contracts/Export/` | Hecho cuando: el paquete exportado no contiene secretos y la cita de puente está en código y tarea
- [ ] **T-BE-03:** Vista previa y aplicación de restauración y borrado, sin tocar lo definido para conservarse. | Cubre: RF-M10-05 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Backup/Restore*` | Hecho cuando: nada se aplica sin confirmar la vista previa

## Frontend

- [ ] **T-FE-01:** Pantalla de respaldo y exportación en Windows con el resultado explicado al momento. | Cubre: RF-M10-01, RF-M10-04 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/Settings/Backup*` | Hecho cuando: el usuario ve nombre y hora de la copia generada

## Integración

- [ ] **T-INT-01:** Restaurar una copia vieja y verificar la regla de recencia de HW-F20. | Cubre: RF-M10-01 | Hecho cuando: el cambio más reciente prevalece tras restaurar, como manda E-M10-12 corregido
