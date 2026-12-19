# Fase 4 Roku (R-F04) - Tareas de espacio personal y perfil

- **Cubre:** RF-M0-04, RF-M0-06, RF-M3-03, RF-M3-04, RF-M3-05 (cliente)
- **Rama:** `dev/roku` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo
- **Prerrequisitos:** HW-F07 y HW-F09 congelados

## Backend

- [ ] **T-BE-01:** Sesión de perfil en el canal contra el contrato del Hub, con el filtrado decidido en el servidor. | Cubre: RF-M3-03, RF-M3-04, RF-M3-05 | Archivo: `01_mextream_roku/source/Profile*` | Hecho cuando: el canal no recibe ningún ítem bloqueado para el perfil infantil

## Frontend

- [ ] **T-FE-01:** Inicio y Mi espacio adaptados al mando con bloques omitidos sin hueco. | Cubre: RF-M0-04, RF-M0-06 | Archivo: `01_mextream_roku/components/Home*` y `components/MySpace*` | Hecho cuando: un bloque vacío no atrapa el foco ni deja un rectángulo vacío
- [ ] **T-FE-02:** Acciones de favorito, me gusta y ver después escribiendo en el Hub. | Cubre: RF-M3-05 | Archivo: `01_mextream_roku/components/` (acciones de ficha) | Hecho cuando: un favorito hecho en Roku se ve en Windows con el mismo perfil

## Integración

- [ ] **T-INT-01:** Recorrido completo con perfil infantil sin encontrar contenido bloqueado. | Cubre: RF-M3-03 | Hecho cuando: ningún bloqueado aparece en Inicio, catálogo ni Espacio personal
