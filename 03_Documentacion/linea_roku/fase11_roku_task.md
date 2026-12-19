# Fase 11 Roku (R-F10) - Tareas de consumo del remux

- **Cubre:** RF-M11-01, RF-M11-02 (cliente)
- **Rama:** `dev/roku` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo
- **Prerrequisitos:** HW-F22 congelado y R-F06a

## Backend

- [ ] **T-BE-01:** Resolución de la URL del título según su estado: proveedor directo o convertido del Hub en la LAN. | Cubre: RF-M11-02 | Archivo: `01_mextream_roku/source/Playback*` | Hecho cuando: el título convertido se reproduce desde el Hub y el sin convertir, desde el proveedor

## Frontend

- [ ] **T-FE-01:** Estado del remux en la ficha: sin convertir, en cola, listo u obsoleto, siempre explicado. | Cubre: RF-M11-01 | Archivo: `01_mextream_roku/components/ItemDetail*` | Hecho cuando: ningún estado deja un botón que no hace nada

## Integración

- [ ] **T-INT-01:** Conversión pedida en Windows reproducida en Roku de punta a punta. | Cubre: RF-M11-02 | Hecho cuando: el título suena y se ve en el hardware real tras la conversión
