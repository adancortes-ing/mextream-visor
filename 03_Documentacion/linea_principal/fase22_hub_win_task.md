# Fase 22 Hub+Windows (HW-F22) - Tareas de conversión remux

- **Cubre:** RF-M11-01, RF-M11-02, RF-M11-04
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo en esta fase

## Backend

- [ ] **T-BE-01:** Viabilidad por título contra la matriz de HW-F06, solo contenedor y audio, nunca transcodificación. | Cubre: RF-M11-01, RF-M11-04 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Remux/` | Hecho cuando: un título ya compatible se marca no convertible sin encolar nada
- [ ] **T-BE-02:** Ejecución de remux bajo demanda con huella del origen y estado persistente. | Cubre: RF-M11-02 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Remux/RemuxWorker*` | Hecho cuando: al cambiar el origen saneado, el trabajo queda obsoleto y se reagenda
- [ ] **T-BE-03:** Servido del convertido solo dentro de la red local a través de la URL de HW-F11. | Cubre: RF-M11-02 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Playback/UrlResolver*` | Hecho cuando: fuera de la LAN el archivo convertido no se sirve

## Frontend

- [ ] **T-FE-01:** Acción Convertir para TV en la ficha con el estado del trabajo visible. | Cubre: RF-M11-02 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/ItemDetail*` | Hecho cuando: al terminar, el mismo botón ofrece reproducir el convertido

## Integración

- [ ] **T-INT-01:** Reproducir el convertido en Windows siguiendo el camino del art. 4 enmendado. | Cubre: RF-M11-02 | Hecho cuando: el título convertido se reproduce y uno sin convertir sigue directo del proveedor
