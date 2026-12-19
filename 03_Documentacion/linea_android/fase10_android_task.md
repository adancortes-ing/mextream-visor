# Fase 10 Android (A-F10) - Tareas de caché offline

- **Cubre:** RF-M10-02, RF-M10-03 (Android)
- **Rama:** `dev/android` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo
- **Prerrequisito:** HW-F20 congelado

## Backend

- [ ] **T-BE-01:** Caché Room del último estado del Hub y cola offline de la lista cerrada. | Cubre: RF-M10-02 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/data/cache/` | Hecho cuando: sin Hub se navega el catálogo cacheado completo

## Frontend

- [ ] **T-FE-01:** Aviso de modo sin conexión con acción posible y caché de imágenes con cuota. | Cubre: RF-M10-02, RF-M10-03 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/` | Hecho cuando: al pasar a segundo plano la app no consume red

## Integración

- [ ] **T-INT-01:** Conciliación al volver el Hub decidida por la hora del servidor. | Cubre: RF-M10-02 | Hecho cuando: el cambio más reciente gana y el aviso lo explica
