# TABLERO DE MANDO SDD — MeXtream Visor

**Última actualización:** 2026-12-19

## 1. Gobierno Base

- **Constitución:** `03_Documentacion/constitucion.md` (`APROBADO`; 10 artículos; artículos 4 y 10 enmendados por decisión del dueño)
- **Manual Técnico:** `AGENTS.md` (`ACTIVO`; specs M0–M12 aprobadas y validadas por QA)

## 2. Unidad Activa

- **Identificador (`<id>`):** `M0`
- **Inicio:** `2026-12-18`
- **Fase SDD:** `Implementación Paralela`
- **En turno:** `ninguno (ronda cerrada; commit de estado en curso)`
- **Siguiente compuerta humana:** Nueva orden para HW-F01 y decisión sobre versionar los mockups.

## 3. Semáforo de Entregables (`M0`)

| Artefacto                    | Rol             | Estado     | Fecha      | Nota breve (máx. 8 palabras)       |
|:---------------------------- |:--------------- |:---------- |:---------- |:---------------------------------- |
| `mapa_fases_maestro.md`      | Arquitecto      | BORRADOR   | 2026-12-18 | HW-F00 añadida, pendiente aprobación |
| `m0_identidad_shell_spec.md` | Analista        | APROBADO   | 2026-12-18 | Cerrada y validada por QA          |
| `m0_plan.md`                 | Arquitecto      | COMPLETADO | 2026-12-18 | Fase 0 servidor y fase 1 corregida |
| `m0_task.md`                 | Arquitecto / QA | APROBADO   | 2026-12-18 | Auditoría Modo B: 80/80 RF         |
| `m0_backend.md`              | Backend         | COMPLETADO | 2026-12-18 | T-BE-01/07 y T-INT-01/02 hechas    |
| `m0_frontend.md`             | Frontend        | COMPLETADO | 2026-12-18 | T-FE-01/02 cerradas por decisión   |
| `m0_qa.md`                   | QA              | COMPLETADO | 2026-12-18 | Revisión sin hallazgos bloqueantes |
| `m0_deploy.md`               | DevOps          | EN CURSO   | 2026-12-19 | Commit de cierre, sin push         |

## 4. Trampas y Bloqueos Activos

- HW-F00 cerrada 11/11; 5432 aceptado como riesgo heredado, sin tocar nada.
- Mockups de `02_Diseno/Mockups/` en disco, fuera del repo por `.gitignore`.
- Stack `mextream-hub` sano y listo; la app llega en HW-F01.
- Credenciales, IP y subred solo en `.env`; nunca en repo ni chat.
- Sin push; `origin/main` y `origin/dev/roku` siguen en `42f3fd3`.
- R-F00 pendiente de aceptación manual; códecs y memoria diferidos.

## 5. Bitácora Reciente (máx. 8 entradas)

- `[2026-12-18] [ENTREGA]:` HW-F00 creada; fase 1 corregida; mapa con 26 fases HW.
- `[2026-12-18] [DEC]:` Dueño aprobó las 7 decisiones; ejecución autorizada.
- `[2026-12-18] [IMPL]:` T-BE-01 a T-BE-07 y T-INT-01/02 completadas en `main`.
- `[2026-12-18] [OK]:` Integración cerrada: reinicio sano y runbook listo.
- `[2026-12-18] [DEC]:` 5432 heredado aceptado: otros clientes de la LAN lo necesitan.
- `[2026-12-18] [OK]:` HW-F00 cerrada 11/11; lista para HW-F01.
- `[2026-12-19] [DISEÑO]:` Mockups, iconografía filled y propuesta de logotipo B entregados.
- `[2026-12-19] [CIERRE]:` Ronda cerrada; commit de estado sin push, sin cambios posteriores.

## 6. Historial de Unidades Cerradas

| Unidad (`<id>`) | Inicio | Cierre | Resultado | Entregable final |
|:--------------- |:------ |:------ |:--------- |:---------------- |
| —               | —      | —      | —         | —                |
