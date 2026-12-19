# Fase 4 Android (A-F04) - Tareas de fichas y colecciones

- **Cubre:** RF-M5-01, RF-M2-06 (cliente)
- **Rama:** `dev/android` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo
- **Prerrequisito:** HW-F10 congelado

## Backend

- [ ] **T-BE-01:** Consumo de la ficha del Hub y escritura de acciones personales con el perfil activo. | Cubre: RF-M2-06 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/data/catalog/` | Hecho cuando: un toggle hecho aquí se refleja en Windows

## Frontend

- [ ] **T-FE-01:** Ficha móvil de película y serie con episodios, acciones y respaldo sin imagen, en teléfono y tablet. | Cubre: RF-M5-01 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/detail/` | Hecho cuando: girar el dispositivo no pierde el estado de la ficha

## Integración

- [ ] **T-INT-01:** Un título marcado en Android aparece igual en Windows y Roku. | Cubre: RF-M5-01 | Hecho cuando: el estado coincide en los tres clientes del mismo perfil
