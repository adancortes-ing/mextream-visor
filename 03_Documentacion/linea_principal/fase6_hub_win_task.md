# Fase 6 Hub+Windows (HW-F06) - Tareas de sagas y compatibilidad

- **Cubre:** RF-M2-04, RF-M2-03, RF-M2-07
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Porteo obligatorio: las 274 sagas canónicas y su matcher (sección 1), con cita

## Backend

- [ ] **T-BE-01:** Portar `sagas.json` (274 entradas) y el matcher de sagas a los Assets del Hub, congelados. | Cubre: RF-M2-04 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Assets/Sagas/` y `Logic/Sagas/*` | Hecho cuando: el total de sagas del canon es 274 y las pruebas del matcher pasan con fixtures saneados
- [ ] **T-BE-02:** Matriz declarativa de compatibilidad por plataforma para películas y series; la TV en vivo queda siempre ofrecida. | Cubre: RF-M2-03 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Logic/Catalog/Compatibility*` | Hecho cuando: ningún canal en vivo lleva marca de compatibilidad y la matriz vive en datos, no en código de cliente
- [ ] **T-BE-03:** Títulos retirados con `retired_at` y reactivación de datos dormidos al reaparecer la entrada. | Cubre: RF-M2-07 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Sync/` | Hecho cuando: al volver el título, sus datos de usuario dormidos se reactivan sin duplicar

## Frontend

- [ ] **T-FE-01:** Vista de saga y marca visual de compatibilidad consumiendo el contrato del Hub. | Cubre: RF-M2-03, RF-M2-04 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/Components/Saga*` | Hecho cuando: una saga conocida se ve agrupada y un título no compatible para Roku muestra su marca

## Integración

- [ ] **T-INT-01:** Cita obligatoria `Ported from ViuStream Pro: <ruta>` en el dato de sagas y en el matcher, en código y en esta tarea. | Cubre: RF-M2-04 | Hecho cuando: la cita existe en el encabezado de cada pieza portada y QA la audita contra la sección 1 del puente
