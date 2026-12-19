# Fase 3 Roku (R-F03) - Tareas de catálogo y fichas

- **Cubre:** RF-M5-01 (Roku), RF-M2-03 (presentación)
- **Rama:** `dev/roku` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo
- **Prerrequisito:** contratos HW-F05 y HW-F06 congelados

## Backend

- [ ] **T-BE-01:** Cliente de catálogo paginado contra el contrato del Hub, sin recalcular normalización ni compatibilidad. | Cubre: RF-M2-03 | Archivo: `01_mextream_roku/source/Catalog*` | Hecho cuando: las páginas llegan por demanda y la memoria del canal no crece sin límite al recorrer el catálogo

## Frontend

- [ ] **T-FE-01:** Filas de Películas y Series navegables con mando y foco siempre visible. | Cubre: RF-M5-01 | Archivo: `01_mextream_roku/components/Catalog*` | Hecho cuando: se llega a cualquier título solo con flechas y OK
- [ ] **T-FE-02:** Ficha con marca de compatibilidad visible y respaldo sin imagen legible a distancia. | Cubre: RF-M5-01, RF-M2-03 | Archivo: `01_mextream_roku/components/ItemDetail*` | Hecho cuando: un título no compatible explica el motivo en su ficha

## Integración

- [ ] **T-INT-01:** Recorrido completo de catálogo con el Hub real, sin pérdidas de foco. | Cubre: RF-M5-01 | Hecho cuando: se abren una película y una serie desde el mando sin ayuda
