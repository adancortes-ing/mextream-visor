# MeXtream Visor — Módulo M2: Catálogo y taxonomía

| Campo | Valor |
|---|---|
| Producto | MeXtream Visor |
| Documento | Especificación del módulo M2 |
| Versión | 0.1 |
| Estado | APROBADO |
| Plataformas | Hub (dueño del catálogo), Windows/Roku/Android (consumen) |
| Herencia | Reglas del MVP y del borrador `hub_v1_spec.md`, tomadas como punto de partida |

---

## 1. Contexto y objetivo

M2 define qué es el catálogo en MeXtream Visor: el conjunto tal como lo entrega el proveedor,
saneado y clasificado por el hub una sola vez, con marcas de compatibilidad por plataforma.
Es el módulo que alimenta a TV en vivo (M4), fichas y reproducción (M5), búsqueda (M6) e
Inicio (M7).

Cambio de filosofía frente al MVP: **no hay desduplicación**. Cada entrada del proveedor se
muestra como es; la limpieza actúa sobre presentación (título, año, calidad, género), nunca
fusionando ni ocultando entradas. Esto simplifica el modelo de datos y elimina de raíz las
zonas de defectos históricos de la agrupación.

---

## 2. Actores y roles

| Actor | Alcance en este módulo |
|---|---|
| Hub | Normaliza, higieniza y marca compatibilidad una sola vez; recalcula sagas tras cada sync |
| Usuario adulto | Cura su biblioteca personal (colecciones, etiquetas) desde el escritorio |
| Perfil infantil | Ve solo el catálogo permitido por sus reglas (M3) |
| Clientes (Windows/Roku/Android) | Reciben catálogo listo: sin recalcular ni re-sanear nada |

---

## 3. Historias de usuario

- **HU-M2-01**: Como usuario, quiero que los títulos se vean limpios ("Ratonera (2026)" se
  ve "Ratonera", año 2026) para navegar sin ruido de nombres de archivo.
- **HU-M2-02**: Como usuario de Roku o Android, quiero que el catálogo me diga qué títulos
  puedo reproducir en mi dispositivo para no abrir cosas que no funcionan.
- **HU-M2-03**: Como usuario, quiero colecciones y etiquetas propias que sobrevivan a cada
  sincronización para organizar mi biblioteca a mi gusto.
- **HU-M2-04**: Como usuario, quiero las sagas curadas (canónicas) para seguir una franquicia
  completa sin que me aparezcan grupos de dudosa utilidad.
- **HU-M2-05**: Como usuario, quiero que un título que el proveedor retiró no aparezca en las
  filas, pero sí quede en mi historial con aviso, para no perder la referencia.

---

## 4. Requisitos funcionales (agrupados por núcleo)

### RF-M2-01 — Normalización y presentación del catálogo

- `EL SISTEMA` (hub) separa el año entre paréntesis del final del título como campo propio y
  conserva el nombre crudo del proveedor para trazabilidad.
- `EL SISTEMA` (hub) muestra el título limpio aplicando las reglas de ruido heredadas
  (`exact`/`prefix`/`suffix`/`anywhere`, sin recortar el centro, resultado vacío conserva el
  crudo, idempotente).
- `EL SISTEMA` (hub) deduce la calidad del nombre (`4K/UHD`, `FHD/1080`, `HD/720`, `SD`;
  si no es concluyente, "Desconocida") y la muestra como insignia en la ficha; las tarjetas
  no muestran calidad.
- `EL SISTEMA` (hub) normaliza el contenedor a minúsculas y sin punto inicial.
- `EL SISTEMA` (hub) ordena A–Z ignorando artículos iniciales (es/en) y acentos ("Ángel"
  junto a "Angel").
- `EL SISTEMA` (hub) sanea género y nota una sola vez en la frontera: género numérico o de
  relleno descartado (no aparece, no filtra, no puntúa); nota fuera de 0–10, 0 o ausente es
  "sin nota". Ninguna superficie de lectura re-saneará datos (lección de la auditoría).
- `EL SISTEMA` recorta visualmente títulos y sinopsis largos con acceso al texto completo.

**Hecho cuando:**
- "Ratonera (2026)" se muestra "Ratonera", año 2026, en las 4 plataformas.
- `MKV` y `.mkv` se tratan igual; `HD` deduce del nombre sin fiarse de categorías.
- Ningún género numérico aparece como filtro, fila o señal de similares.
- El nombre crudo queda disponible en diagnóstico, no en la interfaz de usuario.

### RF-M2-02 — Catálogo sin desduplicación

- `EL SISTEMA` muestra todas las entradas del proveedor tal como llegan: cada entrada es una
  tarjeta propia con su nombre limpio, año, calidad e imagen.
- `EL SISTEMA` no fusiona entradas, no crea grupos de versiones y no ofrece selección de
  versión: reproducir una tarjeta reproduce esa entrada.
- `EL SISTEMA` permite que dos entradas del mismo título convivan visiblemente (p. ej. la
  misma película en dos calidades), mostrando la calidad para distinguirlas.
- `CUANDO` existen otras entradas cuyo título normalizado coincide exactamente con el de la
  ficha abierta (independientemente del año: un remake u otra edición aparece como otra
  versión; coincidencia cerrada en §9-1), `EL SISTEMA` muestra en la ficha una fila de
  "Otras versiones" con esas entradas como tarjetas que navegan a su ficha (no reproducción
  directa).
- `EL SISTEMA` muestra la fila solo cuando existen esas variantes; las secciones de
  navegación y el buscador quedan planos, sin agrupar nada.
- La biblioteca personal del usuario (favoritos, progreso, colecciones) referencia cada
  entrada individual, no a un grupo.

**Hecho cuando:**
- El catálogo completo del proveedor es navegable sin que nada quede oculto por agrupación.
- Dos entradas del mismo título muestran ambas en rejilla, búsqueda, fila y ficha.
- Desde una ficha con duplicados se salta a la otra versión en un paso (fila de "Otras
  versiones"); ninguna fila de catálogo agrupa nada.
- No existe en la interfaz ninguna acción "fusionar", "separar" ni "elegir versión".

### RF-M2-03 — Marcas de compatibilidad por plataforma

- `EL SISTEMA` (hub) mantiene una matriz declarada de qué contenedores y códecs reproduce con
  seguridad cada plataforma, y marca cada película y serie del catálogo con su compatibilidad
  (reproducible / según dispositivo / no disponible) por plataforma; los canales de TV en
  vivo no se marcan (ver más abajo).
- La línea base declarada: Windows reproduce el espectro completo (mpv); Roku y Android
  garantizan MP4/HLS con H.264 y audio AAC/AC3/EAC3; HEVC queda "según dispositivo"
  (dispositivos 4K); DTS, AVI, TS sin encapsular y códecs exóticos quedan "no disponibles".
- `CUANDO` un cliente solicita el catálogo, `EL SISTEMA` entrega las marcas de su plataforma
  ya calculadas; el cliente no interpreta códecs.
- `CUANDO` una entrada no es reproducible en la plataforma solicitante, el cliente la marca
  u oculta según su política propia (M4/M5 definen la experiencia de cada plataforma).
- `EL SISTEMA` (hub) recalcula las marcas tras cada sincronización y cuando cambia la matriz.
- La matriz y sus marcas aplican solo a películas y series (VOD); los canales de TV en vivo
  no se marcan por compatibilidad: se ofrecen siempre y los fallos de reproducción se
  manejan en cada plataforma (RF-M4-02).
- La conversión bajo demanda (M11) puede transformar una entrada "no disponible" en
  "reproducible" para Roku/Android; la marca se actualiza al concluir.

**Hecho cuando:**
- Un MKV llega a Roku con la marca "no disponible" o se vuelve reproducible tras el remux.
- La misma entrada llega a Windows marcada reproducible y a Roku según corresponda.
- Cambiar la matriz declarada actualiza las marcas sin resincronizar el proveedor.

### RF-M2-04 — Sagas canónicas congeladas

- `EL SISTEMA` (hub) hereda el catálogo canónico de sagas (274 entradas con `key` estable,
  patrones, años y exclusiones) y las reglas de ruido de títulos, sin generación automática
  por raíz de título.
- `EL SISTEMA` (hub) asigna cada entrada del catálogo a las sagas canónicas que casen
  (exact > patrón > contiene, ventana de años, exclusiones primero) y publica cada saga solo
  con 3 o más miembros, deduplicados por (título normalizado, año).
- `EL SISTEMA` recalcula la membresía al cerrar cada sincronización, no al arrancar ni al
  navegar entre pestañas.
- `EL SISTEMA` respeta los ajustes del usuario sobre sagas: exclusión de un título, ocultar
  o suprimir una saga, renombrar y fijar portada; el recálculo no los pisa.
- `EL SISTEMA` sanea los nombres de saga (sin URL ni nombre de archivo, máx. 80 caracteres).

**Hecho cuando:**
- "Harry Potter..." comparte saga canónica; un grupo de 2 títulos de una saga canónica no se
  publica (la saga solo aparece con 3+ obras disponibles).
- Una saga renombrada u oculta conserva su ajuste tras sincronizar.
- Arrancar la app o cambiar de pestaña no recalcula nada.

### RF-M2-05 — Categorías del proveedor como eje secundario

- `EL SISTEMA` (hub) conserva las categorías del proveedor con sus conteos como eje de
  navegación secundario en Películas y Series (selector propia/categorías).
- `EL SISTEMA` conserva todas las categorías de una entrada cuando pertenece a varias, y
  calcula su clasificación propia por género normalizado, no por el nombre de la categoría.
- `CUANDO` el proveedor renombra categorías, `EL SISTEMA` actualiza el eje sin perder datos
  ni etiquetas del usuario.

**Hecho cuando:**
- Las categorías se exploran con nombres y conteos reales.
- Un título en dos categorías aparece en ambas sin duplicarse en ninguna (aparece una vez en
  cada listado que lo incluye).
- Un renombre del proveedor no rompe filtros ni colecciones.

### RF-M2-06 — Biblioteca personal del usuario: colecciones y etiquetas

- `EL SISTEMA` ofrece colecciones manuales y etiquetas creadas por el usuario, editadas desde
  el escritorio y guardadas en el hub, compartidas por perfil (ver M3) y sobreviviendo a cada
  sincronización.
- `EL SISTEMA` permite crear, renombrar, eliminar, fusionar y dividir colecciones, añadir y
  quitar títulos, y fijar portada.
- Con una sola fuente activa, las colecciones no se subdividen por fuente (simplificación
  frente al MVP).
- `CUANDO` una entrada retirada pertenece a una colección, permanece listada con su aviso de
  no disponible.

**Hecho cuando:**
- Una colección y sus miembros siguen intactos tras sincronizar.
- Crear o renombrar una colección se refleja en el resto de clientes del perfil.
- Quitar un título de una colección no altera su progreso ni favoritos.

### RF-M2-07 — Títulos retirados

- `CUANDO` el proveedor retira una entrada, `EL SISTEMA` la oculta de filas, rejillas,
  búsqueda y novedades, y la conserva en historial, colecciones y progreso del usuario.
- `CUANDO` el usuario abre una entrada retirada desde su historial o colección, ve una ficha
  informativa con aviso de no disponible, sin acciones de reproducción.
- `EL SISTEMA` conserva el progreso y los favoritos de la entrada retirada.

**Hecho cuando:**
- Una entrada retirada desaparece de todo listado pero reaparece si el proveedor la vuelve.
- Su ficha informa la causa y no intenta reproducir.
- Al volver la entrada, su progreso y colecciones se reactivan sin trabajo del usuario.

### RF-M2-08 — Contenido adulto (etiquetado)

- `EL SISTEMA` (hub) etiqueta el contenido adulto por categoría del proveedor, género o marca
  manual, con la marca manual prevaleciendo sobre la automática. Este módulo es el dueño de
  la etiqueta y de su regla en el catálogo; la detección automática ocurre en la
  sincronización (RF-M1-05) y alimenta esta etiqueta única.
- `EL SISTEMA` entrega la etiqueta con el catálogo; la visibilidad la gobierna M3 (perfil y
  ocultación de la casa) y ninguna fila, búsqueda o ficha la elude.

**Hecho cuando:**
- Un título marcado adulto manualmente queda señalado aunque su categoría no lo diga.
- La etiqueta viaja igual a las 4 plataformas y el filtro se aplica en cada una.

---

## 5. Propuestas de valor añadido (aceptadas vs. descartadas)

| Propuesta | Decisión |
|---|---|
| Catálogo sin desduplicación (todo se muestra) | **Aceptada**: simplifica y elimina defectos históricos |
| Fila de "Otras versiones" en la ficha (navegación entre duplicados, no reproducción) | **Aceptada** en revisión: resuelve el caso real de cambiar de formato cuando uno falla |
| Insignia de calidad solo en la ficha | **Aceptada** en revisión (tarjetas limpias) |
| Matriz de compatibilidad por plataforma como concepto del catálogo | **Aceptada** (nueva; la señalaban ambos dictámenes) |
| Línea base fija Android (MP4/HLS + H.264; HEVC según dispositivo) | **Aceptada** |
| Sagas canónicas congeladas con ajustes de usuario | **Aceptada** |
| Colecciones sin subdivisión por fuente | **Aceptada** (simplificación con una sola fuente) |
| Higiene de género/nota en la frontera del hub, una sola vez | **Aceptada** (cierra el parcheo por superficie) |
| Selector de versiones y "versión recomendada" | **Descartados**: sin grupos de duplicados, no hay versiones que elegir |
| Fusión/separación manual de duplicados | **Descartado**: no se usaba y no funcionaba bien |
| Sagas automáticas por raíz de título | **Descartadas**: el canónico congelado las sustituye |

---

## 6. Requisitos no funcionales

| ID | Criterio verificable |
|---|---|
| RNF-M2-01 | El hub procesa catálogos del orden de 150.000 ítems y 1.000 categorías; el recálculo de sagas mantiene presupuesto acotado y no bloquea el servicio. |
| RNF-M2-02 | La higiene y normalización se ejecutan una sola vez por entrada; ninguna superficie de lectura o cliente repite el saneo. |
| RNF-M2-03 | La matriz de compatibilidad es declarativa y su cambio no exige resincronizar el proveedor. |
| RNF-M2-04 | Las marcas de compatibilidad viajan con el catálogo sin inflar su tamaño más allá del criterio que fije la Arquitecta. |

---

## 7. Casos límite

| ID | Situación | Comportamiento esperado |
|---|---|---|
| E-M2-01 | Título sin año | Se muestra sin año; las sagas canónicas de película lo descartan (ventana de años), las de serie lo admiten. |
| E-M2-02 | Calidad no deducible | Insignia "Desconocida"; nunca se usa para ordenar o preseleccionar nada. |
| E-M2-03 | Dos entradas del mismo título (mismo año o distinto) | Ambas se muestran en catálogo y búsqueda; en la ficha de cada una aparece la otra en la fila de "Otras versiones" (coincidencia por título normalizado exacto, sin considerar el año). |
| E-M2-04 | Género numérico o de relleno del proveedor | Descartado en la frontera; no aparece ni puntúa en nada. |
| E-M2-05 | Saga canónica con menos de 3 obras disponibles | No se publica como saga; sus títulos siguen accesibles individualmente. |
| E-M2-06 | Entrada favorita retirada por el proveedor | Ficha informativa con aviso; fila y búsqueda la ocultan; progreso conservado. |
| E-M2-07 | Sinopsis o título muy largos | Recorte visual con acceso al texto completo; nada rompe la maquetación. |
| E-M2-08 | Carátula o fondo faltantes | Respaldo legible (iniciales, color); sin huecos ni imágenes rotas. |
| E-M2-09 | El proveedor renombra una categoría | El eje se actualiza; etiquetas y colecciones intactas. |
| E-M2-10 | El proveedor cambia identificadores | Se conserva la identidad visible; el historial del usuario no se pierde. |
| E-M2-11 | Catálogo en el límite de capacidad | El hub avisa en el panel y sigue operando con el máximo soportado. |
| E-M2-12 | Marca de compatibilidad errónea (entrada marcada reproducible y el stream falla) | El cliente clasifica el fallo con causa legible; en la próxima sync la marca se recalcula con la matriz vigente (RF-M2-03) y, si la causa era la matriz declarada, corregirla en el panel actualiza las marcas sin resincronizar el proveedor. |
| E-M2-13 | Ajuste de saga sobre entrada retirada | El ajuste queda dormido y reaplica si la entrada vuelve. |
| E-M2-14 | Colección con entrada retirada | Se listan con el aviso; no se eliminan de la colección. |
| E-M2-15 | El proveedor retira una entrada durante una reproducción en curso | La reproducción en curso continúa hasta terminar o fallar por sí misma; la sincronización no la corta; al terminar no se ofrece siguiente y la ficha pasa a informativa (RF-M2-07). |

---

## 8. Fuera de alcance de este módulo

- Perfiles, PIN y visibilidad por perfil (M3).
- TV en vivo y EPG (M4).
- Experiencia de reproducción y fichas (M5).
- Búsqueda y sus filtros (M6).
- Filas de Inicio y similares (M7).
- Remux y cola de conversión (M11).
- Sagas automáticas, agrupado de duplicados y selector de versiones (descartados en §5).

---

## 9. Dudas abiertas

Ninguna. Las dudas del borrador quedaron cerradas en la revisión:

1. **Agrupamiento de repetidos**: catálogo estrictamente plano; la navegación entre
   duplicados vive solo en la fila de "Otras versiones" de la ficha (coincidencia exacta de
   título normalizado).
2. **Insignia de calidad**: solo en la ficha; las tarjetas no la muestran.
3. **Criterio de tamaño de las marcas de compatibilidad**: se fija en la planificación
   técnica (Arquitecta); la spec exige solo que viajen con el catálogo.
4. **Enmienda por revisión de QA (2026-12-18)**: se precisó que "Otras versiones" casa por
   título normalizado exacto sin considerar el año (RF-M2-02, E-M2-03), que la corrección
   de una marca errónea recálcula con la matriz vigente sin mecanismo de aprendizaje
   (E-M2-12), que este módulo es el dueño de la etiqueta adulto y M1 la detecta en la sync
   (RF-M2-08) y se añadió el caso de entrada retirada durante una reproducción (E-M2-15).
   Si la matriz de compatibilidad aplica también a canales de TV en vivo queda en pregunta
   al dueño (pendiente).
5. **Decisión del dueño (2026-12-18)**: la matriz de compatibilidad y sus marcas aplican
   solo a películas y series; los canales de TV en vivo no se marcan y sus fallos de
   reproducción se manejan en RF-M4-02. Cierra la duda pendiente del punto 4.
6. **Limpieza de reauditoría (2026-12-18)**: el primer bullet de RF-M2-03 se alineó con la
   decisión del dueño (solo películas y series; los canales no se marcan).

---

## 10. Resumen de decisiones del módulo

| Tema | Decisión |
|---|---|
| Desduplicación | Ninguna; catálogo plano tal como llega, saneado en presentación |
| Otras versiones | Fila dentro de la ficha con duplicados de título normalizado exacto; solo navegación a la ficha de cada variante |
| Insignia de calidad | Solo en la ficha; las tarjetas no la muestran |
| Versiones | Sin selector ni grupos; una entrada = una tarjeta |
| Normalización | Título limpio, año, calidad deducida, contenedor, A–Z con artículos/acentos |
| Higiene | Género/nota saneados una vez en el hub (frontera), nunca por superficie |
| Compatibilidad | Matriz declarativa por plataforma, solo para películas y series; los canales de TV en vivo no se marcan (fallos en reproducción, RF-M4-02); marcas calculadas en el hub y viajan con el catálogo |
| Línea base Roku/Android | MP4/HLS + H.264 + AAC/AC3/EAC3; HEVC según dispositivo; DTS/AVI/TS no disponibles |
| Sagas | Canónico congelado (274 entradas) + ajustes del usuario; publicación con 3+ miembros |
| Categorías proveedor | Eje secundario con conteos; clasificación propia por género normalizado |
| Biblioteca personal | Colecciones y etiquetas desde el escritorio, guardadas en el hub, sin subdivisión por fuente |
| Retirados | Ocultos de listados; ficha informativa en historial; progreso y colecciones conservados |
