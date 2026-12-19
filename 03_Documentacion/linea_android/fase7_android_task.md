# Fase 7 Android (A-F07) - Tareas de TV en vivo

- **Cubre:** RF-M4-01, RF-M4-02, RF-M4-03, RF-M4-06 (cliente)
- **Rama:** `dev/android` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md` (sección 2, solo lectura). Sin porteo
- **Prerrequisitos:** HW-F13 y HW-F14 congelados

## Backend

- [ ] **T-BE-01:** Consumo de canales y URL en vivo del Hub con el reporte de rechazo de M9 cuando aplique. | Cubre: RF-M4-02 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/data/live/` | Hecho cuando: el rechazo del proveedor se explica en pantalla

## Frontend

- [ ] **T-FE-01:** Pantalla de TV con lista, reproductor y ahora/siguiente en teléfono y tablet. | Cubre: RF-M4-01, RF-M4-03 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/livetv/` | Hecho cuando: el programa actual coincide con la guía
- [ ] **T-FE-02:** Favoritos e historial de canales escritos en el Hub. | Cubre: RF-M4-06 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/livetv/` | Hecho cuando: el favorito se ve igual en Windows

## Integración

- [ ] **T-INT-01:** Zapping táctil completo en vertical y horizontal. | Cubre: RF-M4-01 | Hecho cuando: se cambian tres canales sin perder el estado al girar
