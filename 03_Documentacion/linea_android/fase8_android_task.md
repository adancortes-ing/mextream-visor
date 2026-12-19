# Fase 8 Android (A-F08) - Tareas de búsqueda

- **Cubre:** RF-M6-01 a RF-M6-04 (cliente)
- **Rama:** `dev/android` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo
- **Prerrequisito:** HW-F15 congelado

## Backend

- [ ] **T-BE-01:** Cliente de búsqueda con debounce y cancelación, contra el contrato de HW-F15. | Cubre: RF-M6-02, RF-M6-03 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/data/search/` | Hecho cuando: escribir rápido no dispara una consulta por tecla

## Frontend

- [ ] **T-FE-01:** Buscador con selector de tipos y resultados agrupados. | Cubre: RF-M6-01, RF-M6-04 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/search/` | Hecho cuando: el filtro por tipo no pierde el texto ni el foco

## Integración

- [ ] **T-INT-01:** Misma búsqueda con y sin acentos da el mismo conjunto. | Cubre: RF-M6-02 | Hecho cuando: ambas consultas coinciden en Android y en Windows
