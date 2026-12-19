# Fase 5 Hub+Windows (HW-F05) - Tareas de normalización

- **Cubre:** RF-M2-01, RF-M2-02, RF-M2-05, RF-M2-08
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Porteo: TitleCleaner, normalizadores y GenreHygiene (sección 1), con cita

## Backend

- [ ] **T-BE-01:** TitleCleaner con `title-noise.json` idempotente, sin recortar el centro del título. | Cubre: RF-M2-01 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Logic/Titles/` | Hecho cuando: aplicar la limpieza dos veces da el mismo resultado que una
- [ ] **T-BE-02:** Normalizadores de año, calidad, contenedor y orden A-Z en la frontera del Hub. | Cubre: RF-M2-01 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Logic/Normalization/` | Hecho cuando: las pruebas con fixtures saneados pasan sin red ni credenciales
- [ ] **T-BE-03:** GenreHygiene como saneo único de género y nota; la categoría del proveedor queda como eje secundario. | Cubre: RF-M2-01, RF-M2-05 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Logic/Catalog/` | Hecho cuando: ningún endpoint devuelve la categoría basura como género
- [ ] **T-BE-04:** Etiqueta de contenido adulto calculada en el Hub por reglas declarativas, no por lista hardcodeada a un cliente. | Cubre: RF-M2-08 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Logic/Catalog/` | Hecho cuando: un título adulto lleva `is_adult=true` y el cliente solo lo presenta

## Frontend

- [ ] **T-FE-01:** Listas de Películas y Series consumiendo el catálogo ya normalizado, sin lógica de limpieza en Windows. | Cubre: RF-M2-02 | Archivo: `01_mextream_windows/src/MeXtream.Windows/ViewModels/Catalog*` | Hecho cuando: dos ítems con el mismo título aparecen como dos elementos distintos

## Integración

- [ ] **T-INT-01:** Citas `Ported from ViuStream Pro: <ruta>` en TitleCleaner, normalizadores y GenreHygiene, en código y en esta tarea. | Cubre: RF-M2-01 | Hecho cuando: QA audita cada cita contra el puente, sección 1
