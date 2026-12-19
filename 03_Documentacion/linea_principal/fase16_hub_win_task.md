# Fase 16 Hub+Windows (HW-F16) - Tareas de Inicio editorial

- **Cubre:** RF-M7-01, RF-M7-03, RF-M7-04
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md` (sección 2, solo lectura). Sin porteo

## Backend

- [ ] **T-BE-01:** Composición editorial completa con orden fijo y omisión de bloques vacíos por perfil. | Cubre: RF-M7-01 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Discovery/Editorial*` | Hecho cuando: un perfil sin novedades ni continuar recibe solo los bloques con contenido
- [ ] **T-BE-02:** Rotación de filas de sagas y géneros por semilla diaria con plantilla del defecto 2 y 3. | Cubre: RF-M7-03 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Discovery/` | Hecho cuando: la rotación no cambia al reiniciar la app el mismo día

## Frontend

- [ ] **T-FE-01:** Inicio editorial con la fila diaria y rotación visible, respetando la configuración guardada. | Cubre: RF-M7-01, RF-M7-03 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/Home*` | Hecho cuando: poner géneros a 0 elimina su fila al instante
- [ ] **T-FE-02:** Fila de novedades solo cuando la última sync tuvo cambios, dentro de los 7 días. | Cubre: RF-M7-04 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/Home*` | Hecho cuando: tras una sync sin cambios la fila desaparece en Inicio y en las pestañas

## Integración

- [ ] **T-INT-01:** Verificar que la configuración de filas persiste por perfil entre reinicios. | Cubre: RF-M7-03 | Hecho cuando: el otro perfil conserva su propia configuración intacta
