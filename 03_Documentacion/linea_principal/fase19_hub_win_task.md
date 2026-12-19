# Fase 19 Hub+Windows (HW-F19) - Tareas de ajustes y recuperación

- **Cubre:** RF-M8-03, RF-M8-05, RF-M8-06
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md` (sección 2, solo lectura). Sin porteo

## Backend

- [ ] **T-BE-01:** Comando local `reset-pin` en la consola del servidor (o `docker exec`) que limpia el PIN con confirmación reforzada escrita. | Cubre: RF-M8-06 | Archivo: `01_mextream_hub/src/MeXtream.Hub/Commands/ResetPin*` | Hecho cuando: tras ejecutarlo, el panel pide definir un PIN nuevo y ningún endpoint de red ofrece esa ruta
- [ ] **T-BE-02:** Endpoint de diagnóstico agregado sin secretos para escritorio emparejado y panel. | Cubre: RF-M8-05 | Archivo: `01_mextream_hub/src/MeXtream.Hub/Controllers/DiagnosticsController.cs` | Hecho cuando: la respuesta no contiene credenciales, hashes ni tokens

## Frontend

- [ ] **T-FE-01:** Pantalla de ajustes del escritorio con persistencia local por dispositivo. | Cubre: RF-M8-03 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/Settings*` | Hecho cuando: volumen y pistas preferidas sobreviven al reinicio
- [ ] **T-FE-02:** Vista de diagnóstico con el nivel automatizado y el manual documentado, con guía reproducible. | Cubre: RF-M8-05 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/Settings/Diagnostics*` | Hecho cuando: el usuario distingue qué prueba corre sola y qué verifica a mano

## Integración

- [ ] **T-INT-01:** Simular PIN perdido de punta a punta por la ruta local del servidor. | Cubre: RF-M8-06 | Hecho cuando: el acceso siguiente define un PIN nuevo y el viejo no funciona
