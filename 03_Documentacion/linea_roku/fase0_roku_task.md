# Fase 0 Roku (R-F00) - Tareas de reconocimiento

- **Cubre:** verificación externa para RF-M10-03 y RF-M12-03
- **Rama:** `dev/roku` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo

## Backend

- [ ] **T-BE-01:** Herramientas `package.ps1` y `deploy.ps1` de la línea Roku, con validación de la estructura del paquete. | Cubre: RF-M12-03 (preparación) | Archivo: `01_mextream_roku/tools/` | Hecho cuando: empaquetan e instalan la app de reconocimiento en el dispositivo real sin pasos manuales fuera del script
- [ ] **T-BE-02:** Pruebas automáticas de persistencia y códecs ejecutadas en el hardware, con resultado anotado. | Cubre: RF-M10-03 | Archivo: `01_mextream_roku/recognition/source/` | Hecho cuando: cada prueba queda registrada con su resultado real en el informe

## Frontend

- [ ] **T-FE-01:** Pantallas mínimas de la app de reconocimiento que muestran el resultado de cada prueba en pantalla. | Cubre: RF-M12-03 (preparación) | Archivo: `01_mextream_roku/recognition/components/` | Hecho cuando: cada prueba se lee en la TV sin consola ni depurador

## Integración

- [ ] **T-INT-01:** Informe `INFORME.md` con persistencia, códecs, memoria e instalación verificados. | Cubre: RF-M10-03, RF-M12-03 | Hecho cuando: el informe responde las cuatro preguntas y la Arquitecta lo usa para cerrar R-F01
