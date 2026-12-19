# Fase 23 Hub+Windows (HW-F23) - Tareas de cola y espacio del remux

- **Cubre:** RF-M11-03, RF-M11-05, RF-M11-06
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo

## Backend

- [ ] **T-BE-01:** Cola única con encolado por título y por saga desde escritorio y panel. | Cubre: RF-M11-03 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Remux/Queue*` | Hecho cuando: ambos orígenes aparecen en la misma cola en orden
- [ ] **T-BE-02:** Cota de espacio 15 a 80 GB con 50 por defecto y limpieza por fecha de conversión. | Cubre: RF-M11-05 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Remux/Quota*` | Hecho cuando: poner 10 GB es rechazado y el primer eliminado es el convertido más viejo nunca reproducido
- [ ] **T-BE-03:** Recuperación ante interrupción: trabajo retomado o reagendado, título nunca roto. | Cubre: RF-M11-06 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Remux/` | Hecho cuando: tras reiniciar el Hub a mitad, el estado se explica y el título sigue disponible en su origen

## Frontend

- [ ] **T-FE-01:** Acción de conversión por saga en el panel y por título en Windows con posición en cola visible. | Cubre: RF-M11-03 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/ItemDetail*` y `01_mextream_hub/src/MeXtream.Hub/wwwroot/panel/` | Hecho cuando: la posición en cola coincide en ambas superficies

## Integración

- [ ] **T-INT-01:** Actualización manual del Hub con conversión en curso no pierde el trabajo (E-M12-11). | Cubre: RF-M11-06 | Hecho cuando: el trabajo en curso queda en espera segura o se detiene de forma limpia antes de actualizar
