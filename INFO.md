# MeXtream Visor

> Reproductor multiplataforma de IPTV (TV en vivo y contenido bajo demanda), local y sin telemetría, con un servidor central de la casa: el Hub.

**Identificador activo al actualizar este archivo:** `M0`
**Modelo del proyecto:** monorepo, con un único repositorio Git en la raíz

---

## Estructura real del proyecto

La raíz contiene **13 entradas**. Esta tabla reemplaza al mapa anterior, que ya no reflejaba la estructura actual del proyecto.

| Entrada | Propósito |
| :--- | :--- |
| `01_mextream_android/` | Código fuente de la app nativa de Android (teléfono y tablet) |
| `01_mextream_hub/` | Código fuente del Hub: servicio residente en la red local, con PostgreSQL y panel web |
| `01_mextream_roku/` | Código fuente del canal Roku (BrightScript / SceneGraph) |
| `01_mextream_windows/` | Código fuente del cliente Windows (.NET con C#, WPF + MVVM y libmpv) |
| `02_Diseno/` | Diseño: bocetos, wireframes y mockups. **No se rastrea en Git** |
| `03_Documentacion/` | Constitución pendiente y especificaciones de los módulos M0 a M12 en estado BORRADOR |
| `04_Recursos/` | Recursos gráficos e imágenes. **No se rastrea en Git** |
| `05_Gestion/` | Gestión del proyecto y entregables. **No se rastrea en Git** |
| `06_Testing/` | Material de pruebas. **No se rastrea en Git** |
| `07_Releases/` | Versiones publicadas. **No se rastrea en Git** |
| `BOARD.md` | Tablero operativo SDD en la raíz, junto a `AGENTS.md` y `README.md` (responsabilidad del Orquestador) |
| `INFO.md` | Este mapa del proyecto |
| `README.md` | Presentación pública del producto (responsabilidad de DevOps) |

Árbol de la raíz:

```text
MeXtream Visor/
|-- 01_mextream_android/
|-- 01_mextream_hub/
|-- 01_mextream_roku/
|-- 01_mextream_windows/
|-- 02_Diseno/
|-- 03_Documentacion/
|-- 04_Recursos/
|-- 05_Gestion/
|-- 06_Testing/
|-- 07_Releases/
|-- BOARD.md
|-- INFO.md
`-- README.md
```

## Modelo monorepo

- Hay **un solo repositorio Git en la raíz**. Cada plataforma vive en su carpeta `01_*`.
- **Windows y Hub** mergean a `main`. **Android y Roku** permanecen siempre en su propia rama de desarrollo, sin merge a `main` (detalle en `AGENTS.md`).
- Solo se rastrea **código fuente y documentos de texto**: las carpetas `01_*`, `03_Documentacion/` y los textos de la raíz.
- Se omiten por completo `02_Diseno/`, `04_Recursos/`, `05_Gestion/`, `06_Testing/` y `07_Releases/`.
- Ningún binario, compilación ni archivo pesado entra a Git; eso lo refuerza el `.gitignore` del repositorio.

## Documentación y gobierno SDD

Las specs de los módulos **M0 a M12** viven en `03_Documentacion/` y hoy están en estado **BORRADOR**. Ninguna pasa a plan sin aprobación humana.

El flujo de gobierno es: constitución, luego specs, luego planes, luego tareas, luego QA y al final deploy. Las reglas completas de convivencia están en `AGENTS.md` de la raíz, y el estado del tablero en `BOARD.md` en la raíz.

---

*Mapa actualizado el 18/12/2026, etapa de inicialización `M0`. Categoría: Software.*
