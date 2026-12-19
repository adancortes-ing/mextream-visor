# Fase 2 Hub+Windows (HW-F02) - Tareas de shell y arranque

- **Cubre:** RF-M0-03, RF-M0-09, RF-M0-10, RF-M0-11
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md` (sección 2, solo lectura). Sin porteo en esta fase

## Backend

- [ ] **T-BE-01:** Mantener `GET /api/v1/health` como única dependencia del arranque y registrar tiempos de arranque del servicio. | Cubre: RF-M0-09 | Archivo: `01_mextream_hub/src/MeXtream.Hub/` | Hecho cuando: el arranque del Hub reporta sus etapas sin bloquear la respuesta de salud

## Frontend

- [ ] **T-FE-01:** Shell de 5 pestañas fijas con pilas de navegación independientes y buscador con atajo global. | Cubre: RF-M0-03 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/ShellWindow.xaml` | Hecho cuando: cambiar de pestaña no destruye la navegación previa y la ventana respeta el mínimo 960x600
- [ ] **T-FE-02:** Splash con progreso real por etapas y contrato de carga completa: se retira solo con el shell navegable. | Cubre: RF-M0-09, RF-M0-11 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Services/Startup*` | Hecho cuando: un fallo local de base se explica en el splash con causa y acción y no se abre una app a medias
- [ ] **T-FE-03:** Instancia única, memoria de tamaño y posición de ventana, y recorrido de teclado con foco visible y contraste AA. | Cubre: RF-M0-03, RF-M0-10 | Archivo: `01_mextream_windows/src/MeXtream.Windows/App.xaml.cs` y `Styles/` | Hecho cuando: reabrir enfoca la misma ventana y cualquier acción principal se alcanza sin ratón
- [ ] **T-FE-04:** Datos locales de prueba tras el arranque para navegar el shell desde el primer plan. | Cubre: RF-M0-11 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Data/Seed/` | Hecho cuando: el shell muestra contenido de prueba navegable sin Hub

## Integración

- [ ] **T-INT-01:** Al cambiar de pestaña durante TV de prueba el audio se detiene de inmediato, sin mini reproductor. | Cubre: RF-M0-03 | Hecho cuando: la reproducción de prueba se silencia en el cambio de pestaña
