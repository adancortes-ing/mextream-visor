# AGENTS.md - Manual técnico de la raíz

**Proyecto:** MeXtream Visor
**Identificador activo al crear este manual:** `M0`
**Idioma del proyecto:** español único

## 1. Jerarquía normativa (Directiva Suprema)

Todo agente, persona o herramienta que trabaje en este proyecto debe leer y cumplir, antes de ejecutar cualquier tarea:

1. `03_Documentacion/constitucion.md`, cuando exista como documento vigente.
2. Este archivo `AGENTS.md` de la raíz.

Ambos documentos mandan por encima de cualquier preferencia por defecto, costumbre de otra herramienta o instrucción que no sea una orden humana explícita dentro del flujo SDD.

Mientras `constitucion.md` esté pendiente, se respeta su estado real en `BOARD.md` (raíz, junto a `AGENTS.md` y `README.md`) y lo propuesto en `03_Documentacion/hub_v1_constitucion_propuesta.md` como **BORRADOR**, sin tratarlo como constitución aprobada.

## 2. Qué es MeXtream Visor

Reproductor personal de IPTV, local y multiplataforma: TV en vivo, películas y series desde una suscripción del usuario (Xtream o lista M3U), con un servidor central de la casa, el Hub.

Reglas de producto que se derivan de `README.md` y de las especificaciones:

- El Hub es el servidor central en la red local. Sincroniza el catálogo, lo normaliza y sirve la guía.
- Los dispositivos son clientes emparejados que comparten perfiles, favoritos y progreso por perfil.
- El video no pasa por el Hub: se reproduce directo del proveedor al cliente.
- Las credenciales del proveedor viven solo en el Hub, nunca en los clientes.
- Sin telemetría, sin cuentas en la nube y sin exposición a Internet del Hub.
- El contenido del proveedor se muestra en su idioma original; la interfaz va siempre en español.

## 3. Stack por plataforma

| Pieza | Carpeta | Stack aprobado en esta etapa |
|---|---|---|
| Windows | `01_mextream_windows` | .NET con C#, WPF + MVVM; reproducción con libmpv |
| Hub | `01_mextream_hub` | Servicio residente en la red local, con PostgreSQL y panel web de administración |
| Roku | `01_mextream_roku` | BrightScript / SceneGraph, canal nativo de la plataforma |
| Android | `01_mextream_android` | Aplicación nativa para teléfono y tablet. Android TV queda fuera de la primera ola (spec M0) |

Identidad común a las cuatro plataformas (spec M0):

- **Idioma:** español único, sin selector de idioma. Fechas, horas y números según la región del dispositivo.
- **Tema:** solo oscuro, cinematográfico y renovado. No hay tema claro en la v1.
- **Accesibilidad:** contraste AA, foco siempre visible, navegación por teclado en Windows, mando en Roku y objetivos táctiles mínimos en Android.

## 4. Monorepo y estructura real de la raíz

El proyecto es un **monorepo**: un único repositorio en la raíz `MeXtream Visor/`. Ya no existe una carpeta única de código ni un Git aislado por carpeta.

Estructura real comprobada en la inicialización `M0`:

```text
MeXtream Visor/
├── 01_mextream_android/     (código fuente Android)
├── 01_mextream_hub/         (código fuente del Hub)
├── 01_mextream_roku/        (código fuente Roku)
├── 01_mextream_windows/     (código fuente Windows)
├── 02_Diseno/
├── 03_Documentacion/        (constitución pendiente y specs M0 a M12)
├── 04_Recursos/
├── 05_Gestion/
├── 06_Testing/
├── 07_Releases/
├── INFO.md
└── README.md
```

Total: 12 entradas en la raíz.

Las carpetas `01_*` son los contenedores de código por plataforma. En esta etapa de inicialización no se asume que contengan una solución, proyecto o paquete ya construible: cada plan de módulo fijará los archivos exactos a crear antes de escribir código.

## 5. Gobierno SDD y compuertas humanas

El flujo obligatorio es:

```mermaid
flowchart LR
  A["Constitución"] --> B["Specs M0 a M12"]
  B --> C["Planes"]
  C --> D["Tareas"]
  D --> E["QA"]
  E --> F["Deploy"]
```

Reglas de compuerta:

1. **Constitución primero.** Ninguna spec se aprueba contra una constitución que no exista o esté en borrador sin autorización expresa.
2. **Spec aprobada antes que plan.** Si una spec está en `BORRADOR` o contiene ítems `[NECESITA ACLARACIÓN]`, ningún agente pasa a generar su plan. Debe detenerse e informar.
3. **Plan antes que tareas.** Cada unidad `<id>` sigue `03_Documentacion/<id>_spec.md`, luego `03_Documentacion/<id>_plan.md` y después `03_Documentacion/<id>_task.md`.
4. **QA audita las tareas antes de programar.** Si QA devuelve observaciones sobre `<id>_task.md`, se corrigen las tareas sin tocar código fuente.
5. **QA aprueba antes que deploy.** Ningún despliegue o publicación ocurre sin `QA: APROBADO` y sin aprobación humana explícita.
6. **Compuertas humanas.** Crear el repositorio remoto, publicar, desplegar, aprobar una spec, aprobar la constitución y fusionar ramas son acciones que requieren aprobación explícita del usuario u Orquestador. Este manual no autoriza ninguna por sí solo.

El tablero operativo vive en la raíz en `BOARD.md`, junto a `AGENTS.md` y `README.md`; los specs siguen en `03_Documentacion`.

Estado al inicializar `M0` (ver `BOARD.md` en la raíz):

- Las specs `M0` a `M12` viven en `03_Documentacion/` en estado **BORRADOR**.
- `03_Documentacion/constitucion.md` está **PENDIENTE**; existe la propuesta `hub_v1_constitucion_propuesta.md` en BORRADOR.
- La siguiente compuerta humana es aprobar la constitución y la spec del módulo activo antes de pasar a Plan.

## 6. Modelo de ramas (monorepo)

- **Windows y Hub:** sus ramas de desarrollo mergean a `main`.
- **Android y Roku:** permanecen **siempre** en su propia rama de desarrollo. Nunca mergean a `main`.
- Ninguna rama de plataforma recibe trabajo de otra plataforma.
- Los merges a `main` requieren la compuerta humana indicada en la sección 5.

## 7. Regla de tracking

Solo se rastrea en Git:

- Código fuente dentro de las carpetas `01_mextream_windows`, `01_mextream_hub`, `01_mextream_android` y `01_mextream_roku`.
- Documentos de texto en `03_Documentacion/` y los archivos de texto de la raíz (`README.md`, `INFO.md`, `AGENTS.md`, `LICENSE`, `.gitignore`).

Se omiten por completo, sin rastrear:

- `02_Diseno/`
- `04_Recursos/`
- `05_Gestion/`
- `06_Testing/`
- `07_Releases/`

Tampoco se rastrean binarios, compilaciones ni artefactos de cada plataforma (por ejemplo `bin/`, `obj/`, `.exe`, `.dll`, `.apk`, `.aab`, paquetes de Roku, bases de datos locales, logs, cachés ni keystores). El detalle exacto lo fija `.gitignore` en la preparación del repositorio; ante la duda, un archivo pesado o binario no entra a Git.

## 8. Propiedad de archivos y convivencia entre agentes

- `AGENTS.md` e `INFO.md` de la raíz: Arquitecta de Software.
- `README.md`, `LICENSE` y `.gitignore`: DevOps.
- `BOARD.md` en la raíz (junto a `AGENTS.md` y `README.md`): Orquestador.
- Especificaciones `*_spec.md`: Analista.
- Planes `<id>_plan.md` y tareas `<id>_task.md`: Arquitecta de Software.
- Código de cada plataforma: Backend y Frontend según las tareas auditadas por QA, cada uno en su carpeta `01_*`.

Ningún agente edita el entregable de otro sin que el usuario u Orquestador lo asigne expresamente. Cada entrega se reporta en el canal y el agente que la hizo se detiene; no se contacta a otros agentes por iniciativa propia.

## 9. Comandos estándar

Esta etapa de inicialización no fija comandos globales, porque las carpetas `01_*` aún no contienen proyectos construibles verificados. Cuando el plan de un módulo cree el primer proyecto de una plataforma, ese plan deberá fijar en su propio documento:

- El comando exacto de instalación de dependencias.
- El comando exacto de compilación o empaquetado.
- El comando exacto de pruebas de esa plataforma.
- El comando exacto de lint o verificación, si la plataforma lo aplica.

Hasta que un plan fije esos comandos, ningún agente debe inventar un comando global de build ni ejecutar despliegues.

## 10. Convenciones de trabajo

- **Nomenclatura de documentos:** `03_Documentacion/<id>_spec.md`, `03_Documentacion/<id>_plan.md`, `03_Documentacion/<id>_task.md`, con el identificador de la unidad en minúsculas cuando el tablero lo fije así (ejemplo: `m0_...`).
- **Nombre del producto:** MeXtream Visor, con esa capitalización exacta.
- **Idioma en código e interfaz:** español en textos visibles; el contenido del proveedor no se traduce.
- **Errores:** toda pantalla o servicio explica la causa y la acción posible; nada de estados vacíos sin explicación.
- **Secretos:** ninguna credencial del proveedor, clave ni secreto entra a un archivo del repositorio ni a los clientes.

---

*Manual creado en la etapa de inicialización `M0`. Se actualiza únicamente por asignación expresa del usuario u Orquestador.*
