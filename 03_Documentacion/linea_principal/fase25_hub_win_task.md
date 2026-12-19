# Fase 25 Hub+Windows (HW-F25) - Tareas de actualización por fases

- **Cubre:** RF-M12-05, RF-M12-01 (actualización), RF-M12-02 (actualización)
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md` (sección 2, solo lectura). Sin porteo nuevo

## Backend

- [ ] **T-BE-01:** Endpoint de comprobación de versión por plataforma consumiendo el manifiesto firmado de HW-F24. | Cubre: RF-M12-05 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Updates/Check*` | Hecho cuando: una versión antigua recibe `available=true` con su fase, y una al día recibe `false`
- [ ] **T-BE-02:** Actualización manual del Hub que espera o detiene de forma segura sync y conversiones en curso. | Cubre: RF-M12-02 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Updates/` | Hecho cuando: con una conversión en curso, la actualización no la pierde ni la rompe (E-M12-11)

## Frontend

- [ ] **T-FE-01:** Comprobación silenciosa al iniciar Windows, omitida sin conexión y nunca durante la reproducción. | Cubre: RF-M12-01 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Services/UpdateCheck*` | Hecho cuando: sin red el arranque es normal y con aviso la reproducción en curso no se corta

## Integración

- [ ] **T-INT-01:** Registrar la fase en el mapa maestro con los módulos incluidos, por plataforma. | Cubre: RF-M12-05 | Hecho cuando: el registro dice fases entregadas, nunca módulos como versión
