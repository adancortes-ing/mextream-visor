# Fase 17 Hub+Windows (HW-F17) - Tareas de qué ver y similares

- **Cubre:** RF-M7-02, RF-M7-05
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md` (sección 2, solo lectura). Sin porteo: reimplementar libre

## Backend

- [ ] **T-BE-01:** Señales de gusto por perfil derivadas de `user_data` con invalidación al cambiar favoritos o me gusta. | Cubre: RF-M7-02 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Discovery/SimilarService*` | Hecho cuando: quitar un me gusta cambia los similares siguientes sin reiniciar el Hub
- [ ] **T-BE-02:** Selección diaria estable por día y perfil, con sesgo a gustos o aleatoria filtrada sin señales. | Cubre: RF-M7-02 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Discovery/DailyPick*` | Hecho cuando: dos llamadas el mismo día devuelven el mismo conjunto
- [ ] **T-BE-03:** Endpoint de similares ordenado por afinidad, excluyendo el propio título y los bloqueados del perfil. | Cubre: RF-M7-05 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Discovery/` | Hecho cuando: la ficha del infantil nunca sugiere bloqueados

## Frontend

- [ ] **T-FE-01:** Fila de similares en la ficha con esqueletos de carga. | Cubre: RF-M7-05 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/ItemDetail*` | Hecho cuando: abrir la ficha muestra similares sin huecos mientras cargan
- [ ] **T-FE-02:** Fila diaria de Inicio consumiendo la selección del Hub. | Cubre: RF-M7-02 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/Home*` | Hecho cuando: la fila coincide con la semilla del hero de HW-F09

## Integración

- [ ] **T-INT-01:** Anotar en la tarea qué se aprendió de la lectura del puente (peso 0.6) y qué se descartó. | Cubre: RF-M7-05 | Hecho cuando: esta tarea queda registrada con aprendizaje y descarte explícitos
