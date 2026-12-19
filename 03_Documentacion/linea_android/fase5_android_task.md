# Fase 5 Android (A-F05) - Tareas de reproducción VOD

- **Cubre:** RF-M5-04, RF-M5-05 (Android)
- **Rama:** `dev/android` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. libmpv (sección 1) solo Windows: lectura, sin porteo
- **Prerrequisito:** HW-F11 congelado

## Backend

- [ ] **T-BE-01:** Resolución de URL y pistas desde el contrato del Hub, con el estado de reproducción sobreviviendo a pausas del sistema. | Cubre: RF-M5-05 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/data/playback/` | Hecho cuando: tras una llamada, la posición se conserva y se avisa

## Frontend

- [ ] **T-FE-01:** Reproductor Media3 con controles táctiles, selector de pistas y errores explicados. | Cubre: RF-M5-04, RF-M5-05 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/player/` | Hecho cuando: en segundo plano no suena ni consume red

## Integración

- [ ] **T-INT-01:** El stream va del proveedor al teléfono sin pasar por el Hub. | Cubre: RF-M5-04 | Hecho cuando: la reproducción sigue si el Hub se detiene tras abrir el stream
