# Fase 10 Roku (R-F09) - Tareas de caché offline

- **Cubre:** RF-M10-02, RF-M10-03 (Roku)
- **Rama:** `dev/roku` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo
- **Prerrequisitos:** HW-F20 congelado e informe R-F00

## Backend

- [ ] **T-BE-01:** Caché del último estado en el mecanismo que R-F00 verificó, con cola offline de la lista cerrada. | Cubre: RF-M10-02 | Archivo: `01_mextream_roku/source/Cache*` | Hecho cuando: sin Hub se navega el catálogo cacheado, y tras reiniciar el canal el comportamiento coincide con lo declarado en R-F00

## Frontend

- [ ] **T-FE-01:** Aviso claro de modo sin Hub con acción posible, sin pantallas rotas. | Cubre: RF-M10-02 | Archivo: `01_mextream_roku/components/` (aviso global) | Hecho cuando: apagar el Hub no deja ninguna pantalla en blanco
- [ ] **T-FE-02:** Caché de imágenes con cuota según memoria real y limpieza por antigüedad. | Cubre: RF-M10-03 | Archivo: `01_mextream_roku/source/Cache*` | Hecho cuando: al superar la cuota salen primero las imágenes más viejas

## Integración

- [ ] **T-INT-01:** Conciliación al volver el Hub decidida por la hora del servidor. | Cubre: RF-M10-02 | Hecho cuando: un cambio más reciente en Windows prevalece sobre el offline de Roku
