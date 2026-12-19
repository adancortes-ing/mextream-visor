# Fase 4 Hub+Windows (HW-F04) - Tareas de fuentes M3U y novedades

- **Cubre:** RF-M1-04, RF-M1-05, RF-M1-06, RF-M1-07
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Porteo: parser M3U (sección 1), con cita

## Backend

- [ ] **T-BE-01:** Parser M3U con clasificación por tipo y correcciones tipadas de líneas inválidas. | Cubre: RF-M1-05, RF-M1-06 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Data/Networking/M3u*` | Hecho cuando: una lista con líneas rotas sincroniza lo válido y reporta el resto sin abortar
- [ ] **T-BE-02:** Fuente `m3u_file` en el Hub con subida por panel y misma ruta de sync por generaciones. | Cubre: RF-M1-06 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Sync/` | Hecho cuando: el archivo subido entra en el ciclo de HW-F03 sin una segunda ruta de sync
- [ ] **T-BE-03:** Cálculo de novedades al cerrar generación con ventana de 7 días y primera sync por fuente. | Cubre: RF-M1-04 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Sync/Novelties*` | Hecho cuando: una sync en vivo sin cambios deja la lista vacía y una con cambios la llena
- [ ] **T-BE-04:** Estado del cliente ante el Hub caído o sin fuente, con el sobre de error único. | Cubre: RF-M1-07 | Archivo: `01_mextream_hub/src/MeXtream.Hub/Controllers/CatalogController.cs` | Hecho cuando: Windows recibe causa y acción, nunca un error técnico crudo

## Frontend

- [ ] **T-FE-01:** Superficie de novedades en Inicio consumiendo `GET /api/v1/catalog/novelties`. | Cubre: RF-M1-04 | Archivo: `01_mextream_windows/src/MeXtream.Windows/ViewModels/Home*` | Hecho cuando: la fila se omite sin hueco cuando no hay novedades

## Integración

- [ ] **T-INT-01:** Cita `Ported from ViuStream Pro: <ruta>` en el parser portado, en código y en esta tarea. | Cubre: RF-M1-05 | Hecho cuando: QA encuentra la cita y la ruta existe en el proyecto anterior
