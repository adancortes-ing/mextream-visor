# MeXtream Visor — Módulo M6: Búsqueda

| Campo | Valor |
|---|---|
| Producto | MeXtream Visor |
| Documento | Especificación del módulo M6 |
| Versión | 0.1 |
| Estado | APROBADO |
| Plataformas | Hub (único buscador), Windows (esquema completo), Android/Roku (simplificado) |
| Herencia | Reglas del MVP y del borrador `hub_v1_spec.md` |

---

## 1. Contexto y objetivo

M6 define el único punto de entrada al contenido por texto. La búsqueda es un **servicio del
hub**: un solo índice, siempre correcto, con las marcas de compatibilidad del solicitante ya
incluidas y las restricciones del perfil ya aplicadas. Ningún cliente mantiene índice propio
ni busca sobre su caché (consecuencia aceptada: sin hub no hay búsqueda).

Rol de la caché local del cliente (art. 2 de la constitución): su SQLite/FTS5 sirve a la
navegación offline que define M10, no a la búsqueda; este módulo no define índice ni
búsqueda local en clientes (RF-M6-03). El uso exacto de FTS5 en esa caché se precisa con la
Arquitecta en la planificación técnica.

Objetivo: encontrar cualquier cosa en menos de un segundo, sin errores de acentos y sin que
el perfil infantil vea lo que no debe.

---

## 2. Actores y roles

| Actor | Alcance en este módulo |
|---|---|
| Hub | Índice único; ejecuta toda búsqueda; filtra por perfil y marca compatibilidad |
| Usuario | Busca con texto, tipo y filtros (según plataforma) |
| Clientes | Presentan resultados; no indexan ni calculan |

---

## 3. Historias de usuario

- **HU-M6-01**: Como usuario, quiero escribir una parte de un título y ver resultados al
  instante, sin importar mayúsculas ni acentos.
- **HU-M6-02**: Como usuario, quiero separar la búsqueda por tipos (Todo, Películas, Series,
  TV) para no mezclar criterios.
- **HU-M6-03**: Como usuario de TV o teléfono, quiero un buscador sencillo que encuentre
  títulos y canales sin menús de filtros.

---

## 4. Requisitos funcionales (agrupados por núcleo)

### RF-M6-01 — Buscador global y selector de tipos

- `EL SISTEMA` ofrece un único buscador global accesible desde cualquier pantalla de la app
  (Windows con atajo global; Android y Roku desde su shell).
- `EL SISTEMA` ofrece selector de tipos: **Todo, Películas, Series, TV en vivo**; "Todo" es el
  estado inicial.
- `CUANDO` el tipo es "Todo", `EL SISTEMA` (Windows) agrupa los resultados por tipo con
  conteo y "Ver todo" por grupo, sin filtros avanzados.
- `CUANDO` se cambia de tipo, `EL SISTEMA` conserva el texto y descarta los filtros
  incompatibles.
- `EL SISTEMA` al seleccionar un resultado abre su ficha; si es canal, salta a TV y lo
  reproduce.

**Hecho cuando:**
- El buscador abre en cualquier pestaña con el texto y el tipo conservados.
- En "Todo" se ven los tres grupos con conteo y "Ver todo" funciona por grupo.
- Elegir un canal lo reproduce de inmediato.

### RF-M6-02 — Criterios y comportamiento de la búsqueda

- `EL SISTEMA` busca en VOD por título, género, año y reparto; en TV por nombre de canal
  (y por categoría en Windows, vía filtros).
- `EL SISTEMA` busca insensible a mayúsculas y acentos ("corazon" encuentra "Corazón") con
  resultados mientras se escribe, tras una pausa de 250 ms.
- `EL SISTEMA` limita cada respuesta a 80 resultados por tipo en Windows y a 60 en Android
  y Roku. La búsqueda por sinopsis queda descartada en todas las plataformas (solo
  título, género, año y reparto).
- `EL SISTEMA` registra el historial de las últimas 10 búsquedas por perfil (compartido entre
  dispositivos), mostrado al abrir sin texto y borrable por entrada o completo.
- `EL SISTEMA` muestra estados diferenciados: "sin resultados en este tipo" (con sugerencia
  de cambiar a Todo), "sin resultados" y error (con reintentar).

**Hecho cuando:**
- Buscar un actor, un año o un género devuelve los títulos correspondientes.
- El historial del perfil es el mismo en las 3 plataformas y se puede borrar.
- Un error del hub muestra reintento y no se queda pensando.

### RF-M6-03 — Búsqueda servida por el hub

- `EL SISTEMA` (hub) ejecuta todas las búsquedas sobre su índice único; ningún cliente
  mantiene índice propio ni busca localmente.
- `CUANDO` el hub no responde, `EL SISTEMA` (cliente) muestra que la búsqueda requiere el
  hub, con reintentar; sin búsqueda sobre caché (decisión explícita).
- `EL SISTEMA` (hub) filtra los resultados por las restricciones del perfil solicitante y
  adjunta las marcas de compatibilidad de su plataforma.
- `EL SISTEMA` (hub) responde cada búsqueda en menos de 1 s en red local con catálogo
  completo.

**Hecho cuando:**
- El perfil infantil no ve contenido bloqueado en ningún resultado.
- Un título MKV aparece en Roku con su marca de no disponible (o reproducible tras remux).
- Sin hub, el mensaje es claro y no hay resultados desactualizados silenciosos.

### RF-M6-04 — Filtros por plataforma

- `EL SISTEMA` (Windows) ofrece el esquema completo: en Películas, filtros de género,
  año/década, calidad, colección y estado de visionado; en Series, género, año/década,
  colección y estado; en TV, categoría, favoritos y con EPG (canal con guía resuelta:
  mapeo asignado y datos vigentes servidos por el hub; un canal sin mapeo o sin datos de
  guía no aparece con ese filtro). Una calidad desconocida no
  aparece al filtrar por calidad.
- `EL SISTEMA` (Android y Roku) ofrece el esquema simplificado: texto + tipo, **sin** filtros
  de género/año/estado/colección/calidad.
- `EL SISTEMA` (TV en vivo, todas) mantiene el filtro rápido de canales por nombre y
  categoría dentro de la pantalla de TV (M4), alineado con el buscador.
- `EL SISTEMA` combina filtros y texto, actualizando los resultados al instante.

**Hecho cuando:**
- Dos filtros combinados reducen correctamente el conjunto en Windows.
- En Roku y Android no existe ninguna opción de filtro avanzado en la búsqueda.
- Filtrar por calidad no ofrece la calidad "Desconocida".

### RF-M6-05 — Teclado y entrada en Roku

- `EL SISTEMA` (Roku) usa el teclado en pantalla del sistema con resultados en vivo mientras
  se escribe.
- `EL SISTEMA` (Roku) conserva el foco del teclado entre actualizaciones de resultados y
  permite pasar a los resultados con el mando sin perder el texto.

**Hecho cuando:**
- Escribir con el mando actualiza los resultados sin confirmación extra.
- El foco nunca salta al fondo ni desaparece al teclear.

---

## 5. Propuestas de valor añadido (aceptadas vs. descartadas)

| Propuesta | Decisión |
|---|---|
| Búsqueda exclusivamente en el hub | **Aceptada** (un solo índice; sin hub no hay búsqueda) |
| Esquema completo solo en Windows; simplificado en Android/Roku | **Aceptada** |
| Teclado en pantalla con resultados en vivo en Roku | **Aceptada** |
| Historial de búsquedas compartido por perfil | **Aceptada** (coherente con M3) |
| Búsqueda local sobre caché sin hub | **Descartada**: mensajes claros en su lugar |
| Filtros avanzados en Android/Roku | **Descartados** para la primera versión |

---

## 6. Requisitos no funcionales

| ID | Criterio verificable |
|---|---|
| RNF-M6-01 | Respuesta de búsqueda en menos de 1 s en red local con catálogo completo (~150.000 ítems). |
| RNF-M6-02 | La pausa de escritura es de 250 ms y las respuestas cancelan la anterior (sin resultados viejos). |
| RNF-M6-03 | El índice del hub se reconstruye al cerrar cada sincronización sin bloquear el servicio. |
| RNF-M6-04 | Los límites de resultados (80 por tipo en Windows; 60 en Android y Roku) y de historial (10) son consistentes entre sincronías. |

---

## 7. Casos límite

| ID | Situación | Comportamiento esperado |
|---|---|---|
| E-M6-01 | Sin hub al buscar | Mensaje claro de que la búsqueda requiere el hub, con reintentar; sin resultados locales silenciosos. |
| E-M6-02 | Texto vacío | Historial del perfil y selector en "Todo". |
| E-M6-03 | Sin coincidencias en el tipo elegido | Mensaje específico del tipo con acción "cambiar a Todo" o limpiar filtros. |
| E-M6-04 | Texto con acentos o mayúsculas distintas | Mismos resultados que la forma plana. |
| E-M6-05 | Resultado bloqueado por perfil | No aparece; nada se descarta en el cliente. |
| E-M6-06 | Hub sincronizando durante una búsqueda | Se sirve el índice vigente; los nuevos títulos se encuentran tras cerrar la sync. |
| E-M6-07 | Cambio de perfil | El historial y los resultados pasan al perfil nuevo. |
| E-M6-08 | Texto muy largo o con caracteres especiales | Se normaliza y busca sin error. |
| E-M6-09 | Dos búsquedas casi simultáneas | Solo la última pinta resultados; la anterior se cancela. |
| E-M6-10 | Resultado de canal elegido en pantalla de TV | El filtro rápido de TV se prefiltra coherente; no se duplica la reproducción. |

---

## 8. Fuera de alcance de este módulo

- Índices o búsqueda local en clientes.
- Filtros avanzados en Android y Roku (v1).
- Búsqueda dentro de los programas de la guía EPG (el canal se busca por nombre).
- Búsqueda por sinopsis completa (heredado: título, género, año, reparto).
- Historial de búsquedas por dispositivo (es por perfil).

---

## 9. Dudas abiertas

Ninguna. Las dudas del borrador quedaron cerradas en la revisión:

1. **Búsqueda por sinopsis**: descartada, incluso en Windows; solo título, género, año y
   reparto.
2. **Cota de resultados**: 80 por tipo en Windows; 60 en Android y Roku. No hay "Ver todo"
   por encima de la cota en el buscador.
3. **Enmienda por revisión de QA (2026-12-18)**: se delimitó el rol de la caché local del
   cliente (navegación offline de M10; sin índice ni búsqueda local en clientes) y se
   definió el filtro "con EPG" como canal con guía resuelta en el hub (RF-M6-04).

---

## 10. Resumen de decisiones del módulo

| Tema | Decisión |
|---|---|
| Motor | Solo el hub; los clientes no indexan; sin hub no hay búsqueda |
| Tipos | Todo, Películas, Series, TV; "Todo" agrupado con conteo y "Ver todo" por grupo |
| Criterios | Título, género, año, reparto; canales por nombre (categoría vía filtros) |
| Insensibilidad | Mayúsculas y acentos; pausa 250 ms; cota 80 en Windows, 60 en Android/Roku; sin sinopsis |
| Filtros | Windows completo; Android y Roku simplificados (texto + tipo) |
| TV en vivo | Filtro rápido por nombre y categoría dentro de TV (M4) |
| Historial | 10 búsquedas por perfil, compartidas, borrables |
| Roku | Teclado en pantalla con resultados en vivo; foco estable |
| Perfil | Todo filtrado por el hub; marcas de compatibilidad incluidas |
