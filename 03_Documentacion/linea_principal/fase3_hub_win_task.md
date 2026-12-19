# Fase 3 Hub+Windows (HW-F03) - Tareas de fuente y sync

- **Cubre:** RF-M1-01, RF-M1-02, RF-M1-03
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Porteo autorizado: clientes Xtream, reglas de fuentes y patrón de sync (sección 1), con cita obligatoria

## Backend

- [ ] **T-BE-01:** Entidad de fuente con credenciales cifradas solo en el Hub y panel mínimo de gestión. | Cubre: RF-M1-01 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Sources/` y `01_mextream_hub/src/MeXtream.Hub/Migrations/` | Hecho cuando: guardar la fuente no devuelve ningún secreto en la respuesta
- [ ] **T-BE-02:** Cliente Xtream de conexión y parseo streaming con errores HTTP tipados. | Cubre: RF-M1-02 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Data/Networking/Xtream*` | Hecho cuando: un fallo del proveedor produce el sobre de error con causa y acción
- [ ] **T-BE-03:** Ciclo de sincronización por generaciones y lotes compatible con la identidad exacta sin duplicar (excepción 5A). | Cubre: RF-M1-02 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Sync/` | Hecho cuando: una sync interrumpida a la mitad no cambia el catálogo visible
- [ ] **T-BE-04:** Endpoint de estado del catálogo y de la cuenta para clientes. | Cubre: RF-M1-03 | Archivo: `01_mextream_hub/src/MeXtream.Hub/Controllers/CatalogController.cs` | Hecho cuando: Windows lee generación y última sync sin conocer la fuente

## Frontend

- [ ] **T-FE-01:** Panel de estado en Windows: generación, última sincronización y aviso cuando el Hub trabaja. | Cubre: RF-M1-03 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/Components/CatalogState*` | Hecho cuando: al terminar una sync la vista se actualiza sin reiniciar la app

## Integración

- [ ] **T-INT-01:** Cita de puente en cada pieza portada de esta fase. | Cubre: RF-M1-01, RF-M1-02 | Hecho cuando: el comentario `Ported from ViuStream Pro: <ruta>` existe en código y en su tarea, y QA puede auditarlo
- [ ] **T-INT-02:** Verificación de que ninguna credencial del proveedor vive en Windows. | Cubre: RF-M1-01 | Hecho cuando: la búsqueda de credenciales en `01_mextream_windows` da 0 coincidencias
