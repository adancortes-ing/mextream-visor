# Fase 9 Android (A-F09) - Tareas de descubrimiento

- **Cubre:** RF-M7-01 a RF-M7-05 (cliente)
- **Rama:** `dev/android` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md` (sección 2, solo lectura). Sin porteo
- **Prerrequisitos:** HW-F16 y HW-F17 congelados

## Backend

- [ ] **T-BE-01:** Consumo de editorial, diaria y similares del Hub con el perfil activo. | Cubre: RF-M7-01, RF-M7-02 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/data/discovery/` | Hecho cuando: la diaria coincide con Windows el mismo día

## Frontend

- [ ] **T-FE-01:** Inicio editorial móvil con omisión de bloques vacíos y esqueletos. | Cubre: RF-M7-01, RF-M7-03, RF-M7-04 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/home/` | Hecho cuando: ninguna fila vacía deja hueco al girar el dispositivo
- [ ] **T-FE-02:** Similares en la ficha del cliente. | Cubre: RF-M7-05 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/detail/` | Hecho cuando: coinciden con los de Windows para el mismo título

## Integración

- [ ] **T-INT-01:** Recorrido editorial completo con perfil infantil sin bloqueados. | Cubre: RF-M7-01 | Hecho cuando: ningún bloqueado aparece en ninguna fila
