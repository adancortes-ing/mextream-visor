# Fase 11 Hub+Windows (HW-F11) - Tareas de reproducción directa

- **Cubre:** RF-M5-04, RF-M5-05
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Porteo: envoltorio libmpv (sección 1), con cita

## Backend

- [ ] **T-BE-01:** Resolvedor de URLs y pistas con el sobre de error único y registro de errores sin secretos. | Cubre: RF-M5-05 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Playback/UrlResolver*` | Hecho cuando: un ítem sin URL jugable responde con causa y acción, sin filtrar la fuente

## Frontend

- [ ] **T-FE-01:** Portar el envoltorio de libmpv (hwdec, buffers 5/20/60 s, tone mapping, pistas) solo a Windows. | Cubre: RF-M5-04 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Playback/` | Hecho cuando: el comentario `Ported from ViuStream Pro: <ruta>` está en el envoltorio y en esta tarea
- [ ] **T-FE-02:** Pantalla de reproductor con controles, selector de pistas y errores explicados al usuario. | Cubre: RF-M5-04, RF-M5-05 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/Player*` | Hecho cuando: cambiar pista responde al instante y un fallo de URL se explica sin texto técnico crudo

## Integración

- [ ] **T-INT-01:** Verificar que el flujo de video va del proveedor al cliente y no por el Hub. | Cubre: RF-M5-04 | Hecho cuando: deteniendo el servicio de metadatos del Hub tras abrir el stream, la reproducción en curso continúa
