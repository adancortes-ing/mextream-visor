# Fase 2 Roku (R-F02) - Tareas de emparejamiento

- **Cubre:** RF-M9-01, RF-M9-02, RF-M9-04 (cliente)
- **Rama:** `dev/roku` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo

## Backend

- [ ] **T-BE-01:** Cliente de emparejamiento contra el contrato de HW-F08, con token y huella guardados en el registro del canal. | Cubre: RF-M9-01, RF-M9-02 | Archivo: `01_mextream_roku/source/Pairing*` y `source/HubClient*` | Hecho cuando: tras emparejar, las peticiones llevan el token y ninguna credencial del proveedor existe en el canal
- [ ] **T-BE-02:** Manejo de la revocación: corte del servicio conservando la última vista navegable. | Cubre: RF-M9-04 | Archivo: `01_mextream_roku/source/` (estado de sesión) | Hecho cuando: al revocar, el canal avisa y no pide un emparejamiento nuevo sin explicación

## Frontend

- [ ] **T-FE-01:** Pantallas de emparejamiento legibles a distancia, con el código bien grande y la versión del canal visible. | Cubre: RF-M9-01 | Archivo: `01_mextream_roku/components/Pairing*` | Hecho cuando: el código se lee desde el sofá y la versión se localiza en esta pantalla

## Integración

- [ ] **T-INT-01:** Emparejar, revocar y conservar la vista final en un solo recorrido manual. | Cubre: RF-M9-04 | Hecho cuando: el canal pasa de emparejado a revocado mostrando la última vista sin romperse
