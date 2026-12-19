# Fase 3 Android (A-F03) - Tareas de Inicio y Mi espacio

- **Cubre:** RF-M0-04, RF-M0-05, RF-M0-06 (Android)
- **Rama:** `dev/android` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md` (sección 2, solo lectura). Sin porteo
- **Prerrequisito:** HW-F09 congelado

## Backend

- [ ] **T-BE-01:** Consumo de home y my-space del Hub con el perfil activo y caché mínima para el primer pintado. | Cubre: RF-M0-04, RF-M0-06 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/data/home/` | Hecho cuando: los bloques llegan ya filtrados por perfil

## Frontend

- [ ] **T-FE-01:** Inicio con esqueletos de carga y omisión de bloques vacíos. | Cubre: RF-M0-04 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/home/` | Hecho cuando: durante la carga no hay huecos ni contenido brincando
- [ ] **T-FE-02:** Hero táctil con pausa al interactuar y respeto de reducir movimiento del sistema. | Cubre: RF-M0-05 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/home/` | Hecho cuando: con reducir movimiento activo no hay rotación automática
- [ ] **T-FE-03:** Mi espacio con Ver todo y actualización al instante al quitar un favorito. | Cubre: RF-M0-06 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/myspace/` | Hecho cuando: quitar un favorito lo retira de la fila sin recargar la pantalla

## Integración

- [ ] **T-INT-01:** Ningún bloqueado del infantil en Inicio, hero ni Mi espacio. | Cubre: RF-M0-04 | Hecho cuando: el recorrido con perfil infantil sale limpio
