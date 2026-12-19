# Fase 1 Roku (R-F01) - Tareas del esqueleto del canal

- **Cubre:** RF-M0-01, RF-M0-02, RF-M0-08, RF-M0-10 (Roku)
- **Rama:** `dev/roku` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo

## Backend

- [ ] **T-BE-01:** Arranque del canal con estado propio y cliente del Hub contra `GET /api/v1/health`. | Cubre: RF-M0-08 | Archivo: `01_mextream_roku/source/Main.brs` y cliente del Hub | Hecho cuando: sin Hub, el canal explica el estado con acción posible en vez de pantalla negra
- [ ] **T-BE-02:** Metadatos del canal fijados en el manifiesto (bundle Roku) como decisión de esta fase. | Cubre: RF-M0-08 | Archivo: `01_mextream_roku/manifest` | Hecho cuando: el paquete se instala con los metadatos escritos de esta fase, sin valores provisionales

## Frontend

- [ ] **T-FE-01:** Shell SceneGraph por secciones simples con foco siempre visible y recorrido lógico. | Cubre: RF-M0-08, RF-M0-10 | Archivo: `01_mextream_roku/components/` | Hecho cuando: todas las acciones se completan solo con flechas y OK
- [ ] **T-FE-02:** Tokens oscuros y textos en español legibles a distancia. | Cubre: RF-M0-01, RF-M0-02 | Archivo: `01_mextream_roku/components/` (tokens) | Hecho cuando: no existe tema claro ni texto en otro idioma en ninguna pantalla

## Integración

- [ ] **T-INT-01:** Primera pantalla tras instalar explicando qué hacer desde el canal. | Cubre: RF-M0-08 | Hecho cuando: una persona que nunca vio la app sabe el primer paso sin ayuda
