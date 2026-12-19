# Fase 5 Roku (R-F05) - Tareas de TV en vivo

- **Cubre:** RF-M4-01, RF-M4-02, RF-M4-03, RF-M4-06 (cliente)
- **Rama:** `dev/roku` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md` (sección 2, solo lectura). Sin porteo
- **Prerrequisitos:** HW-F13, HW-F14 e informe R-F00

## Backend

- [ ] **T-BE-01:** Consumo de canales y URL en vivo del Hub con reporte del rechazo por límite de conexiones. | Cubre: RF-M4-02 | Archivo: `01_mextream_roku/source/LiveTv*` | Hecho cuando: el rechazo del proveedor se explica en pantalla y llega el reporte a M9

## Frontend

- [ ] **T-FE-01:** Pantalla de TV con lista, reproductor y ahora/siguiente legibles a distancia. | Cubre: RF-M4-01, RF-M4-03 | Archivo: `01_mextream_roku/components/LiveTv*` | Hecho cuando: el programa actual coincide con la guía del Hub
- [ ] **T-FE-02:** Favoritos e historial de canales escritos en el Hub por perfil. | Cubre: RF-M4-06 | Archivo: `01_mextream_roku/components/LiveTv*` | Hecho cuando: el favorito hecho en Roku se ve igual en Windows

## Integración

- [ ] **T-INT-01:** Zapping completo solo con el mando, con paro de audio al salir de TV. | Cubre: RF-M4-01, RF-M4-02 | Hecho cuando: se cambian tres canales y al salir no suena nada
