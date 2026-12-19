# Fase 12 Android (A-F12) - Tareas de entrega

- **Cubre:** RF-M12-04, RF-M12-05 (Android), RF-M12-06 (Android)
- **Rama:** `dev/android` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo de código de escritorio; esquema de firma con claves nuevas

## Backend

- [ ] **T-BE-01:** Comprobación silenciosa de versión contra el canal público y HW-F25, omitida sin conexión. | Cubre: RF-M12-05 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/data/updates/` | Hecho cuando: sin red el arranque es normal y con aviso no interrumpe la reproducción

## Frontend

- [ ] **T-FE-01:** Versión visible en la pantalla de emparejamiento. | Cubre: RF-M12-04 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/pairing/` | Hecho cuando: la versión leída coincide con la del paquete instalado

## Integración

- [ ] **T-INT-01:** Guía de entrega de Android probada por quien no la escribió, con instalación desde cero. | Cubre: RF-M12-06 | Hecho cuando: se instala solo con la guía y ninguna clave de firma está en el repositorio
- [ ] **T-INT-02:** Registrar la fase entregada de Android en el mapa maestro. | Cubre: RF-M12-05 | Hecho cuando: el registro dice la fase de Android con sus módulos
