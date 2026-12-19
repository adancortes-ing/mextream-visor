# Fase 6 Roku (R-F06a) - Tareas de reproducción VOD

- **Cubre:** RF-M5-04, RF-M5-05 (Roku)
- **Rama:** `dev/roku` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. libmpv de la sección 1 es solo Windows: lectura, sin porteo a Roku
- **Prerrequisitos:** HW-F11 congelado e informe R-F00

## Backend

- [ ] **T-BE-01:** Resolución de la URL jugable desde el contrato del Hub y guarda de la lista de códecs verificados en R-F00. | Cubre: RF-M5-05 | Archivo: `01_mextream_roku/source/Playback*` | Hecho cuando: un contenedor fuera de la lista nunca llega al reproductor

## Frontend

- [ ] **T-FE-01:** Controles de reproducción operables solo con el mando, con foco siempre visible. | Cubre: RF-M5-04 | Archivo: `01_mextream_roku/components/Player*` | Hecho cuando: pausa, retroceso y avance se hacen sin ratón ni teclado
- [ ] **T-FE-02:** Errores de reproducción explicados con causa y acción posible. | Cubre: RF-M5-05 | Archivo: `01_mextream_roku/components/Player*` | Hecho cuando: una URL caída muestra el mensaje y la salida, nunca pantalla negra muda

## Integración

- [ ] **T-INT-01:** Reproducir una película y una serie completas desde la ficha. | Cubre: RF-M5-04 | Hecho cuando: ambos títulos suenan y se ven en el hardware real
