# Fase 14 Hub+Windows (HW-F14) - Tareas de TV en vivo

- **Cubre:** RF-M4-01, RF-M4-02, RF-M4-06
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md` (sección 2, solo lectura). Sin porteo

## Backend

- [ ] **T-BE-01:** Lista de canales en vivo con ahora y siguiente resueltos desde la guía del Hub. | Cubre: RF-M4-01 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Live/` | Hecho cuando: la lista llega ordenada con el programa actual de cada canal
- [ ] **T-BE-02:** URL de canal en vivo directa al proveedor, con el error tipado de límite de conexiones reportable por M9. | Cubre: RF-M4-02 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Playback/UrlResolver*` | Hecho cuando: el video no pasa por el Hub y el rechazo se explica al usuario

## Frontend

- [ ] **T-FE-01:** Pantalla de TV de 3 zonas (lista, reproductor, guía hoy y mañana) sin pantalla dividida. | Cubre: RF-M4-01 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/LiveTv*` | Hecho cuando: todo se opera con teclado y la guía no tapa el reproductor
- [ ] **T-FE-02:** Reproducción de canal con el reproductor de HW-F11 y paro de audio al cambiar de pestaña. | Cubre: RF-M4-02 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/LiveTv*` | Hecho cuando: salir de TV detiene el audio al instante
- [ ] **T-FE-03:** Favoritos e historial de canales por perfil con sincronización al Hub. | Cubre: RF-M4-06 | Archivo: `01_mextream_windows/src/MeXtream.Windows/ViewModels/LiveTv*` | Hecho cuando: el favorito hecho aquí se ve igual al reabrir la app

## Integración

- [ ] **T-INT-01:** Un canal sin guía no rompe la lista ni deja huecos. | Cubre: RF-M4-01 | Hecho cuando: el canal sin EPG se muestra con su estado explicado y el resto sigue navegable
