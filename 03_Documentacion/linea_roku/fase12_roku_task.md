# Fase 12 Roku (R-F11) - Tareas de entrega del canal

- **Cubre:** RF-M12-03, RF-M12-05 (Roku), RF-M12-06 (Roku)
- **Rama:** `dev/roku` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo

## Backend

- [ ] **T-BE-01:** Comprobación silenciosa de versión del canal, omitida sin conexión y nunca bloqueando el arranque. | Cubre: RF-M12-05 | Archivo: `01_mextream_roku/source/UpdateCheck*` | Hecho cuando: sin red el canal abre normal y con aviso nuevo lo muestra sin cortar la TV

## Frontend

- [ ] **T-FE-01:** Versión visible dentro del canal, en la pantalla de emparejamiento o de ajustes del canal. | Cubre: RF-M12-03 | Archivo: `01_mextream_roku/components/Pairing*` | Hecho cuando: la versión leída en pantalla coincide con la del paquete instalado

## Integración

- [ ] **T-INT-01:** Guía de entrega de Roku probada por quien no la escribió, con el paquete sin la app de reconocimiento. | Cubre: RF-M12-06 | Hecho cuando: la instalación se completa solo con la guía y el paquete excluye `recognition/`
- [ ] **T-INT-02:** Registrar la fase entregada de Roku en el mapa maestro. | Cubre: RF-M12-05 | Hecho cuando: el registro dice la fase de Roku con sus módulos, sin tocar las demás líneas
