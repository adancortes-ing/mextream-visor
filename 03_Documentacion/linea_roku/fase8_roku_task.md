# Fase 8 Roku (R-F07) - Tareas de búsqueda

- **Cubre:** RF-M6-01 a RF-M6-05 (cliente)
- **Rama:** `dev/roku` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo
- **Prerrequisito:** HW-F15 congelado

## Backend

- [ ] **T-BE-01:** Cliente de búsqueda con debounce de escritura y cancelación de consultas viejas. | Cubre: RF-M6-02, RF-M6-03 | Archivo: `01_mextream_roku/source/Search*` | Hecho cuando: teclear rápido genera una sola consulta al parar

## Frontend

- [ ] **T-FE-01:** Teclado en pantalla operable solo con el mando, con foco siempre visible. | Cubre: RF-M6-05 | Archivo: `01_mextream_roku/components/Search*` | Hecho cuando: se escribe y se borra el texto solo con flechas y OK
- [ ] **T-FE-02:** Resultados agrupados por tipo con vacío explicado. | Cubre: RF-M6-01, RF-M6-04 | Archivo: `01_mextream_roku/components/Search*` | Hecho cuando: sin resultados se sugiere la acción siguiente y el foco no se pierde

## Integración

- [ ] **T-INT-01:** La misma búsqueda con y sin acentos devuelve el mismo conjunto en Roku. | Cubre: RF-M6-02 | Hecho cuando: ambas consultas dan resultados idénticos
