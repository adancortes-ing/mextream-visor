# Fase 13 Hub+Windows (HW-F13) - Tareas de guía EPG

- **Cubre:** RF-M4-03, RF-M4-04, RF-M4-05
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Porteo: guides-v5, parser XMLTV, ranking EPG y zonas horarias (sección 1), con cita

## Backend

- [ ] **T-BE-01:** Descubrimiento de guías `guides-v5` y parser XMLTV en el Hub, sin exponer URLs de guía a los clientes. | Cubre: RF-M4-04 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Epg/` y `Data/Networking/Xmltv*` | Hecho cuando: una guía XMLTV de prueba se ingiere en fixtures sin red
- [ ] **T-BE-02:** Ranking de mapeo 100/60/40/30/25 y conversión de zonas horarias a la hora del servidor. | Cubre: RF-M4-04 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Logic/Epg/*` | Hecho cuando: el mejor candidato gana y los horarios cruzan bien el cambio de hora
- [ ] **T-BE-03:** Endpoints de guía por canal y de ahora/siguiente, más mapeo manual del panel. | Cubre: RF-M4-03, RF-M4-05 | Archivo: `01_mextream_hub/src/MeXtream.Hub/Controllers/EpgController.cs` | Hecho cuando: un canal sin guía responde el estado explicado, sin programas inventados

## Frontend

- [ ] **T-FE-01:** Sin pantalla en esta fase. Dejar el cliente de guía tipado listo para HW-F14. | Cubre: RF-M4-03 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Services/Epg*` | Hecho cuando: el cliente compila y consume el contrato congelado con datos de prueba

## Integración

- [ ] **T-INT-01:** Citas `Ported from ViuStream Pro: <ruta>` en descubrimiento, parser, ranking y zonas, en código y en esta tarea. | Cubre: RF-M4-04 | Hecho cuando: QA audita las cuatro citas contra la sección 1 del puente
