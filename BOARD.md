# TABLERO DE MANDO SDD — MeXtream Visor

**Última actualización:** 2026-12-19

## 1. Gobierno Base

- **Constitución:** `03_Documentacion/constitucion.md` (`APROBADO`; 10 artículos; artículos 4 y 10 enmendados por decisión del dueño)
- **Manual Técnico:** `AGENTS.md` (`ACTIVO`; modelo de ramas con `dev/winhub` documentado)

## 2. Unidad Activa

- **Identificador (`<id>`):** `M0` (fases HW de la línea principal)
- **Inicio:** `2026-12-18`
- **Fase SDD:** `Listo para Deploy`
- **En turno:** `ninguno (QA aprobado; DevOps en curso)`
- **Siguiente compuerta humana:** Ninguna: commit, merge a `main` y push ya autorizados por el dueño.

## 3. Semáforo de Entregables (`M0`)

| Artefacto                    | Rol             | Estado     | Fecha      | Nota breve (máx. 8 palabras)       |
|:---------------------------- |:--------------- |:---------- |:---------- |:---------------------------------- |
| `mapa_fases_maestro.md`      | Arquitecto      | COMPLETADO | 2026-12-19 | Vocabulario de ramas ajustado     |
| `m0_identidad_shell_spec.md` | Analista        | APROBADO   | 2026-12-18 | Cerrada y validada por QA          |
| `m0_plan.md`                 | Arquitecto      | COMPLETADO | 2026-12-18 | Fase 0 servidor y fase 1 corregida |
| `m0_task.md`                 | Arquitecto / QA | APROBADO   | 2026-12-18 | Auditoría Modo B: 80/80 RF         |
| `m0_backend.md`              | Backend         | COMPLETADO | 2026-12-19 | Arranque tras reinicio verificado  |
| `m0_frontend.md`             | Frontend        | COMPLETADO | 2026-12-19 | Caída y recuperación en vivo OK    |
| `fase0_1_qa.md`              | QA              | APROBADO   | 2026-12-19 | Modo C: 6/6 y 70/70; 3 notas BAJA  |
| `m0_deploy.md`               | DevOps          | COMPLETADO | 2026-12-19 | `dev/winhub` creada y activa       |

## 4. Trampas y Bloqueos Activos

- Hub en `mextream-hub` (`network_mode: host`); 5081 solo en IP LAN con regla UFW `ALLOW IN`.
- `unless-stopped` respeta parada manual: requiere `docker start` tras reinicio.
- Versionado semver por fase (fase 1 = `v0.1.0`) y barra inferior de 3 columnas.
- Credenciales e IP solo en `.env`; commit/merge/push autorizados para esta ronda.
- `origin/dev/hub` y `origin/dev/windows` pendientes de autorización para borrar.
- R-F00 pendiente de aceptación manual; códecs y memoria diferidos.

## 5. Bitácora Reciente (máx. 8 entradas)

- `[2026-12-19] [QA]:` Modo C APROBADO; Hub 6/6, Windows 70/70; 3 notas BAJA.
- `[2026-12-19] [QA-MAN]:` Checklist manual 4/4; UFW bloqueaba 5081, regla LAN añadida.
- `[2026-12-19] [CIERRE]:` HW-F01 cerrada: 6/6 tareas `[x]`, 70/70 pruebas, sin commit.
- `[2026-12-19] [INT]:` Caída y recuperación reales observadas en vivo; T-INT-01 `[x]`.
- `[2026-12-19] [IMPL]:` T-BE-01 `[x]` tras doble reinicio; health y migración OK.
- `[2026-12-19] [DEC]:` Dueño autorizó reinicio; se eligió reinicio completo del servidor.
- `[2026-12-19] [INT]:` Cliente Windows validó huella y health; 67/67 pruebas.
- `[2026-12-19] [IMPL]:` Hub desplegado en Docker; health HTTPS y migración OK.

## 6. Historial de Unidades Cerradas

| Unidad (`<id>`) | Inicio | Cierre | Resultado | Entregable final |
|:--------------- |:------ |:------ |:--------- |:---------------- |
| HW-F00          | 2026-12-18 | 2026-12-19 | 10/10 tareas; QA APROBADO | `fase0_hub_win_*` |
| HW-F01          | 2026-12-19 | 2026-12-19 | 6/6 tareas; 70/70 pruebas; checklist 4/4; QA APROBADO | `fase1_hub_win_*` |
| —               | —      | —      | —         | —                |
