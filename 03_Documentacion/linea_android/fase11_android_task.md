# Fase 11 Android (A-F11) - Tareas de consumo del remux

- **Cubre:** RF-M11-01, RF-M11-02 (cliente)
- **Rama:** `dev/android` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo
- **Prerrequisitos:** HW-F22 congelado y A-F05

## Backend

- [ ] **T-BE-01:** URL del título según su estado (proveedor directo o convertido del Hub en la LAN). | Cubre: RF-M11-02 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/data/playback/` | Hecho cuando: el convertido se reproduce desde el Hub y el otro, desde el proveedor

## Frontend

- [ ] **T-FE-01:** Estado del remux explicado en la ficha del cliente. | Cubre: RF-M11-01 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/detail/` | Hecho cuando: ningún estado deja un botón sin efecto ni explicación

## Integración

- [ ] **T-INT-01:** Conversión pedida en Windows reproducida en Android. | Cubre: RF-M11-02 | Hecho cuando: el título se ve y se oye en el teléfono real
