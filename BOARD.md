# TABLERO DE MANDO SDD — MeXtream Visor

**Última actualización:** 2026-12-18

## 1. Gobierno Base

- **Constitución:** `03_Documentacion/constitucion.md` (`APROBADO`; 10 artículos; artículos 4 y 10 enmendados por decisión del dueño)
- **Manual Técnico:** `AGENTS.md` (`ACTIVO`; specs M0–M12 aprobadas y validadas por QA)

## 2. Unidad Activa

- **Identificador (`<id>`):** `M0`
- **Inicio:** `2026-12-18`
- **Fase SDD:** `Plan`
- **En turno:** `devops (commit de estado; sin cambios de archivos posteriores)`
- **Siguiente compuerta humana:** Nueva orden del dueño para ejecutar HW-F00 con Backend.

## 3. Semáforo de Entregables (`M0`)

| Artefacto                    | Rol             | Estado     | Fecha      | Nota breve (máx. 8 palabras)       |
|:---------------------------- |:--------------- |:---------- |:---------- |:---------------------------------- |
| `mapa_fases_maestro.md`      | Arquitecto      | BORRADOR   | 2026-12-18 | HW-F00 añadida, pendiente aprobación |
| `m0_identidad_shell_spec.md` | Analista        | APROBADO   | 2026-12-18 | Cerrada y validada por QA          |
| `m0_plan.md`                 | Arquitecto      | COMPLETADO | 2026-12-18 | Fase 0 servidor y fase 1 corregida |
| `m0_task.md`                 | Arquitecto / QA | APROBADO   | 2026-12-18 | Auditoría Modo B: 80/80 RF         |
| `m0_backend.md`              | Backend         | COMPLETADO | 2026-12-18 | R-F00: paquete, deploy e informe   |
| `m0_frontend.md`             | Frontend        | COMPLETADO | 2026-12-18 | R-F00: cinco pantallas verificadas |
| `m0_qa.md`                   | QA              | COMPLETADO | 2026-12-18 | Revisión sin hallazgos bloqueantes |
| `m0_deploy.md`               | DevOps          | EN CURSO   | 2026-12-18 | Commit de estado, sin push         |

## 4. Trampas y Bloqueos Activos

- Dudas HW-F00 resueltas: Ubuntu con SSH, 100 GB de más de 400 libres, sin reinicio.
- IP y subred quedan solo en `.env` de `05_Gestion` para Rio; fuera del repo y del chat.
- No pasar a Backend todavía; ronda cerrada por decisión del dueño.
- Commit de estado en curso; no modificar archivos después del commit.
- R-F00 pendiente de aceptación manual; códecs y memoria quedan pendientes.
- Sin push; `origin/main` y `origin/dev/roku` siguen en `42f3fd3`.

## 5. Bitácora Reciente (máx. 8 entradas)

- `[2026-12-18] [AUD]:` QA APROBADO: 80/80 RF con tarea y criterio verificable.
- `[2026-12-18] [DEC]:` Dueño eligió R-F00 como primera fase por viabilidad Roku.
- `[2026-12-18] [IMPL]:` R-F00 cerrada: 4/4 tareas, app activa en hardware.
- `[2026-12-18] [OK]:` Revisión sin bloqueantes; R-F00 pendiente de aceptación manual.
- `[2026-12-18] [DEC]:` Códecs y memoria pendientes: requieren archivos reales de prueba.
- `[2026-12-18] [DEC]:` Hub en Ubuntu Server 24: fase 0 del servidor antes de fase 1.
- `[2026-12-18] [ENTREGA]:` HW-F00 creada; fase 1 corregida; mapa con 26 fases HW.
- `[2026-12-18] [RES]:` Dudas HW-F00 resueltas; IP y subred en `.env` para Rio.

## 6. Historial de Unidades Cerradas

| Unidad (`<id>`) | Inicio | Cierre | Resultado | Entregable final |
|:--------------- |:------ |:------ |:--------- |:---------------- |
| —               | —      | —      | —         | —                |
