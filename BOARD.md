# TABLERO DE MANDO SDD — MeXtream Visor
**Última actualización:** 2026-12-18

## 1. Gobierno Base
- **Constitución:** `03_Documentacion/constitucion.md` (`PENDIENTE`; propuesta `hub_v1` en BORRADOR; el usuario avisará)
- **Manual Técnico:** `AGENTS.md` (`ACTIVO`; en la raíz, junto a este tablero)

## 2. Unidad Activa
- **Identificador (`<id>`):** `M0`
- **Inicio:** `2026-12-18`
- **Fase SDD:** `Inicialización`
- **En turno:** `devops (corrección: versionar BOARD de la raíz y retirar puntero)`
- **Siguiente compuerta humana:** Constitución pendiente; el usuario avisará cuando la haya revisado. No avanzar a Plan.

## 3. Semáforo de Entregables (`M0`)
| Artefacto | Rol | Estado | Fecha | Nota breve (máx. 8 palabras) |
| :--- | :--- | :--- | :--- | :--- |
| `m0_identidad_shell_spec.md` | Analista | BORRADOR | 2026-12-18 | Especificación lista, falta aprobación |
| `m0_plan.md` | Arquitecto | PENDIENTE | — | Esperando spec aprobada |
| `m0_task.md` | Arquitecto / QA | PENDIENTE | — | Esperando plan técnico |
| `m0_backend.md` | Backend | PENDIENTE | — | Esperando tareas auditadas |
| `m0_frontend.md` | Frontend | PENDIENTE | — | Esperando tareas auditadas |
| `m0_qa.md` | QA | PENDIENTE | — | Esperando entrega de código |
| `m0_deploy.md` | DevOps | PENDIENTE | — | Esperando `QA: APROBADO` |

## 4. Trampas y Bloqueos Activos
- Specs M0–M12 en BORRADOR: ninguna aprobada; no pasar a Plan sin aprobación.
- No existe `constitucion.md` vigente; propuesta `hub_v1` espera autorización expresa.
- Monorepo: Windows y Hub mergean a `main`; Android y Roku quedan en su propia rama.
- Solo se rastrea código fuente y texto; omitir `02_Diseno`, `04_Recursos`, `05_Gestion`, `06_Testing`, `07_Releases`.

## 5. Bitácora Reciente (máx. 8 entradas)
- `[2026-12-18] [INIT]:` Tablero SDD inicializado con `M0`.
- `[2026-12-18] [ENTREGA]:` Arquitecta entregó `AGENTS.md` e `INFO.md` alineados a la estructura real.
- `[2026-12-18] [ENTREGA]:` DevOps entregó repo, README, `LICENSE` GPLv3 y `.gitignore`.
- `[2026-12-18] [AUTH]:` Usuario autorizó borrar los cuatro `.git` internos de `01_*`.
- `[2026-12-18] [DEC]:` Repo GitHub pasa a público: canal de descargas y actualizaciones.
- `[2026-12-18] [MOVE]:` Tablero movido a la raíz, junto a `AGENTS.md` y `README.md`.
- `[2026-12-18] [REPO]:` Repo público; commit `ef4d6b6`; ramas `dev/*` creadas.
- `[2026-12-18] [FIX]:` Corrección en curso: versionar `BOARD.md` de la raíz y retirar puntero.

## 6. Historial de Unidades Cerradas
| Unidad (`<id>`) | Inicio | Cierre | Resultado | Entregable final |
| :--- | :--- | :--- | :--- | :--- |
| — | — | — | — | — |
