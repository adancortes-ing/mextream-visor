# Fase 15 Hub+Windows (HW-F15) - Tareas de búsqueda central

- **Cubre:** RF-M6-01 a RF-M6-04
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo; prohibida la reconstrucción total del índice

## Backend

- [ ] **T-BE-01:** Índice de búsqueda en PostgreSQL mantenido incremental por la sync, con normalización de acentos. | Cubre: RF-M6-03 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Search/` y su migración | Hecho cuando: una sync pequeña no reconstruye el índice completo
- [ ] **T-BE-02:** Endpoint de búsqueda agrupado por tipo, filtrado por perfil y por plataforma en el servidor. | Cubre: RF-M6-02, RF-M6-04 | Archivo: `01_mextream_hub/src/MeXtream.Hub/Controllers/SearchController.cs` | Hecho cuando: el perfil infantil no recibe ningún bloqueado en los resultados

## Frontend

- [ ] **T-FE-01:** Buscador global con atajo desde cualquier pestaña y selector de tipos. | Cubre: RF-M6-01 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/Search*` | Hecho cuando: el atajo abre la búsqueda sin perder la pestaña actual
- [ ] **T-FE-02:** Resultados agrupados por tipo con estado vacío explicado y sugerencia útil. | Cubre: RF-M6-01 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/Search*` | Hecho cuando: una consulta sin resultados muestra la acción sugerida, no una pantalla vacía

## Integración

- [ ] **T-INT-01:** Misma consulta con y sin acentos devuelve el mismo conjunto. | Cubre: RF-M6-02 | Hecho cuando: buscar "accion" y "acción" produce resultados idénticos
