# Fase 6 Android (A-F06) - Tareas de progreso

- **Cubre:** RF-M5-02, RF-M5-03, RF-M5-06 (cliente)
- **Rama:** `dev/android` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Políticas (sección 1) solo lectura de valores; sin porteo
- **Prerrequisito:** HW-F12 congelado

## Backend

- [ ] **T-BE-01:** Reporte periódico de posición al Hub compatible con las políticas de HW-F12. | Cubre: RF-M5-03 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/data/playback/` | Hecho cuando: la posición guardada coincide con la del servidor tras reanudar

## Frontend

- [ ] **T-FE-01:** Reanudación exacta y cuenta atrás de siguiente episodio con el ajuste único. | Cubre: RF-M5-02, RF-M5-06 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/player/` | Hecho cuando: con el ajuste inactivo no hay reproducción automática

## Integración

- [ ] **T-INT-01:** Progreso cruzado Android, Windows y Roku por el mismo perfil. | Cubre: RF-M5-02 | Hecho cuando: lo parado en Android se continúa en Windows en el mismo segundo
