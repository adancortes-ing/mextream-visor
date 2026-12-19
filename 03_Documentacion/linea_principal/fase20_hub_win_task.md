# Fase 20 Hub+Windows (HW-F20) - Tareas de caché offline

- **Cubre:** RF-M10-02, RF-M10-03
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo

## Backend

- [ ] **T-BE-01:** Endpoint delta del cliente con marca de servidor y recepción de la cola offline cerrada. | Cubre: RF-M10-02 | Archivo: `01_mextream_hub/src/MeXtream.Hub/Controllers/SyncClientController.cs` | Hecho cuando: un cambio offline repetido no duplica el dato al reconciliar

## Frontend

- [ ] **T-FE-01:** Caché SQLite + FTS5 del último estado del Hub con navegación completa sin red. | Cubre: RF-M10-02 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Data/Cache/` | Hecho cuando: con el Hub detenido se navegan catálogo, fichas y TV cacheada
- [ ] **T-FE-02:** Cola offline de la lista cerrada (favoritos, me gusta, ver después, progreso, visto, historiales, filas ocultas) enviada al volver el Hub. | Cubre: RF-M10-02 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Services/SyncClient*` | Hecho cuando: al volver el Hub, la conciliación decide por la hora del servidor y el aviso lo explica
- [ ] **T-FE-03:** Caché de imágenes por dispositivo con límite y limpieza por antigüedad. | Cubre: RF-M10-03 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Data/Cache/ImageCache*` | Hecho cuando: al superar la cuota, las imágenes más viejas se retiran primero

## Integración

- [ ] **T-INT-01:** Restaurar un respaldo viejo del Hub y verificar que gana el cambio más reciente. | Cubre: RF-M10-02 | Hecho cuando: el progreso más nuevo del cliente prevalece, coherente con E-M10-12 corregido
