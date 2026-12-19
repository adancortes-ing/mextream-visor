# Fase 9 Roku (R-F08) - Tareas de descubrimiento

- **Cubre:** RF-M7-01 a RF-M7-05 (cliente)
- **Rama:** `dev/roku` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md` (sección 2, solo lectura). Sin porteo
- **Prerrequisitos:** HW-F16 y HW-F17 congelados

## Backend

- [ ] **T-BE-01:** Consumo de editorial, selección diaria y similares del Hub con la sesión del perfil activo. | Cubre: RF-M7-01, RF-M7-02 | Archivo: `01_mextream_roku/source/Discovery*` | Hecho cuando: la selección diaria coincide con la de Windows el mismo día

## Frontend

- [ ] **T-FE-01:** Inicio adaptado a Roku con omisión de bloques vacíos sin atrapar el foco. | Cubre: RF-M7-01, RF-M7-03, RF-M7-04 | Archivo: `01_mextream_roku/components/Home*` | Hecho cuando: recorrer el Inicio con mando no se detiene en ningún hueco
- [ ] **T-FE-02:** Fila de similares en la ficha del cliente. | Cubre: RF-M7-05 | Archivo: `01_mextream_roku/components/ItemDetail*` | Hecho cuando: los similares de Roku coinciden con los de Windows para el mismo título

## Integración

- [ ] **T-INT-01:** Verificar que ningún bloqueado del perfil infantil aparece en el descubrimiento. | Cubre: RF-M7-01 | Hecho cuando: el recorrido completo con perfil infantil sale limpio
