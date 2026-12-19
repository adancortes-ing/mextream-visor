# Fase 7 Roku (R-F06b) - Tareas de progreso

- **Cubre:** RF-M5-02, RF-M5-03, RF-M5-06 (cliente)
- **Rama:** `dev/roku` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Políticas de la sección 1 solo como lectura de valores; sin porteo
- **Prerrequisito:** HW-F12 congelado

## Backend

- [ ] **T-BE-01:** Reporte periódico de posición al Hub sin bloquear la interfaz de reproducción. | Cubre: RF-M5-03 | Archivo: `01_mextream_roku/source/Playback/Progress*` | Hecho cuando: salir a la mitad y volver reanuda en el mismo segundo

## Frontend

- [ ] **T-FE-01:** Reanudación exacta al abrir un título a la mitad y marca de visto al superar el 90 %. | Cubre: RF-M5-02, RF-M5-03 | Archivo: `01_mextream_roku/components/Player*` | Hecho cuando: el título visto ya no aparece en Continuar viendo
- [ ] **T-FE-02:** Cuenta atrás de siguiente episodio con el mando: aceptar salta ya, salir vuelve a la ficha. | Cubre: RF-M5-06 | Archivo: `01_mextream_roku/components/Player*` | Hecho cuando: con el ajuste inactivo no hay cuenta atrás ni reproducción automática

## Integración

- [ ] **T-INT-01:** Progreso cruzado Roku y Windows en ambos sentidos. | Cubre: RF-M5-02 | Hecho cuando: lo dejado a medias en Roku se continúa en Windows y al revés
