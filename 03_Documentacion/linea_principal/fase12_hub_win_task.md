# Fase 12 Hub+Windows (HW-F12) - Tareas de progreso y siguiente episodio

- **Cubre:** RF-M5-02, RF-M5-03, RF-M5-06
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Porteo: políticas de reproducción (sección 1), con cita

## Backend

- [ ] **T-BE-01:** Políticas de progreso heredadas (reanudar si pasa 2 % y 2 min, visto al 90 %, guardado cada 5 s) decididas en el Hub. | Cubre: RF-M5-03 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Playback/Progress*` | Hecho cuando: las pruebas de umbral pasan sin red ni dispositivo
- [ ] **T-BE-02:** Fila Continuar viendo con el episodio pendiente por serie y ajuste único de siguiente episodio. | Cubre: RF-M5-02, RF-M5-06 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Playback/` | Hecho cuando: Ver todo muestra series con episodio pendiente, no títulos sueltos

## Frontend

- [ ] **T-FE-01:** Guardado periódico de posición y reanudación exacta al volver a un título. | Cubre: RF-M5-03 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Playback/` | Hecho cuando: cerrar a la mitad y reabrir continúa en el mismo segundo
- [ ] **T-FE-02:** Cuenta atrás de siguiente episodio configurable (10 s por defecto) y retorno a la ficha si el ajuste está inactivo. | Cubre: RF-M5-06 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/Player*` | Hecho cuando: con el ajuste inactivo nadie reproduce nada solo

## Integración

- [ ] **T-INT-01:** Cita `Ported from ViuStream Pro: <ruta>` en las políticas portadas, en código y en esta tarea. | Cubre: RF-M5-03 | Hecho cuando: QA audita la cita contra la sección 1 del puente
