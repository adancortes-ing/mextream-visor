# MeXtream Visor — Módulo M7: Inicio y descubrimiento

| Campo | Valor |
|---|---|
| Producto | MeXtream Visor |
| Documento | Especificación del módulo M7 |
| Versión | 0.1 |
| Estado | APROBADO |
| Plataformas | Hub (calcula selección diaria, novedades y similares), Windows/Roku/Android (filas) |
| Herencia | M0 (Inicio aligerado), MVP y borrador `hub_v1_spec.md` |

---

## 1. Contexto y objetivo

M7 define qué ve el usuario al abrir la app y cómo descubre contenido nuevo. El Inicio nuevo
es deliberadamente más limpio que el del MVP: lo personal migró a "Mi espacio" (M0) y
lo que queda es descubrimiento: selección diaria, sagas, géneros rotando y novedades.

Objetivo: un Inicio que sorprende sin abrumar, coherente en las 3 plataformas, con todo el
cálculo editorial hecho por el hub.

---

## 2. Actores y roles

| Actor | Alcance en este módulo |
|---|---|
| Hub | Calcula selección diaria, novedades compartidas y similares; entrega filas listas |
| Usuario | Ve, descubre, oculta filas según su perfil |
| Perfil infantil | Ve solo lo permitido; sus filas se llenan con contenido apto |

---

## 3. Historias de usuario

- **HU-M7-01**: Como usuario, quiero un Inicio con pocas filas bien elegidas para decidir qué
  ver sin ruido.
- **HU-M7-02**: Como usuario, quiero que la selección diaria cambie cada día y se incline a
  mis gustos, para descubrir sin repetir lo visto.
- **HU-M7-03**: Como usuario, quiero ver lo nuevo del catálogo apenas sincroniza el hub.
- **HU-M7-04**: Como usuario, quiero una fila de similares coherente en cada ficha, empezando
  por su saga.

---

## 4. Requisitos funcionales (agrupados por núcleo)

### RF-M7-01 — Composición de Inicio

- `EL SISTEMA` muestra en Inicio, en orden fijo (composición fijada en M0, RF-M0-04): hero,
  Continuar viendo (si hay), Novedades (mientras existan novedades vigentes en su ventana
  de 7 días acumulada, RF-M1-04), la fila "Qué ver" y las filas de sagas y
  géneros.
- `EL SISTEMA` no muestra en Inicio: Favoritos, "Ver después", "Me gusta", "Mejor
  valoradas", "Recomendaciones" de semillas ni "Ahora en TV" (descartada; la TV se visita
  por su pestaña).
- `EL SISTEMA` muestra por defecto 2 filas de sagas y 3 de géneros; cada tipo admite de 0 a
  8 filas, configurables por perfil (M8 guarda, M0 fija el orden).
- `CUANDO` una fila no tiene contenido para el perfil, `EL SISTEMA` la omite sin hueco.
- `EL SISTEMA` muestra cada fila con "Ver todo" que abre el conjunto completo con filtros y
  orden.

**Hecho cuando:**
- Con el cupo en 0 para ambos tipos, Inicio queda con hero, Continuar viendo, Novedades (si
  hay) y fila "Qué ver".
- Las filas desaparecen y reaparecen según el contenido y el perfil, sin recargar la app.
- El Inicio de Roku y Android respeta la misma composición adaptada a su shell (M0).

### RF-M7-02 — Qué ver

- `EL SISTEMA` (hub) compone la fila "Qué ver" con una semilla por perfil y por día,
  calculada con la fecha del hub (así todos los dispositivos del mismo perfil ven la misma
  fila el mismo día, sea cual sea su zona), y mezcla
  géneros y sagas del catálogo, aplicando el perfil solicitante.
- `EL SISTEMA` (hub) sesga la selección a los gustos del perfil cuando existen señales ("me
  gusta" con peso mayor, Favoritos con peso menor); sin señales, es aleatoria filtrada.
- `EL SISTEMA` excluye de la fila: lo visto, "Continuar viendo", lo bloqueado y lo retirado.
- `EL SISTEMA` rebaraja la fila al día siguiente o cuando el usuario modifica sus "me gusta"
  o favoritos.
- `EL SISTEMA` usa la misma semilla diaria para el contenido del hero de Inicio y de las
  pestañas (M0); el hero de Inicio recibe además las novedades vigentes.

**Hecho cuando:**
- Dos dispositivos del mismo perfil ven la misma fila "Qué ver" el mismo día.
- Marcar un "me gusta" rebaraja la fila sin esperar al día siguiente.
- Un perfil infantil recibe su propia fila "Qué ver", filtrada por sus reglas.

### RF-M7-03 — Rotación de filas de géneros y sagas

- `EL SISTEMA` (hub) rota diariamente las filas de géneros y de sagas **completamente al
  azar con la misma semilla diaria**, con un ligero sesgo a los gustos y favoritos del
  perfil cuando existen; los géneros provienen de la taxonomía normalizada (nunca
  categorías basura del proveedor) y un género con pocos títulos elegibles se salta.
- `EL SISTEMA` permite al usuario anclar géneros concretos (no rotan) y dejar el resto en
  rotación.
- `EL SISTEMA` (hub) rota igualmente las filas de sagas canónicas disponibles con la misma
  semilla diaria; las sagas del usuario (renombradas u ocultas) respetan sus ajustes.
- `EL SISTEMA` publica una fila de saga o género solo cuando tiene contenido suficiente para
  llenarla de forma útil (los títulos elegibles de esa fila).

**Hecho cuando:**
- Al día siguiente cambian las filas de géneros y sagas de forma coordinada.
- Un género anclado no rota y conserva su posición.
- Ninguna fila de género muestra títulos de la categoría basura del proveedor.

### RF-M7-04 — Novedades

- `EL SISTEMA` (hub) publica las novedades vigentes acumuladas en su **ventana fija de 7
  días** desde la detección (pueden provenir de varias sincronizaciones, RF-M1-04), y las
  sirve filtradas por perfil.
- `EL SISTEMA` muestra la fila de novedades en Inicio mientras la ventana esté vigente, y en
  las pestañas Películas y Series como fila propia.
- `CUANDO` la ventana de 7 días expira o no hay novedades vigentes, la fila desaparece de
  Inicio y de las pestañas.

**Hecho cuando:**
- Tras una sync con altas, la fila aparece en las 3 plataformas sin reiniciar nada.
- Un perfil infantil no ve novedades adultas aunque existan para los adultos.

### RF-M7-05 — Similares en la ficha

- `EL SISTEMA` (hub) calcula la fila de Similares por título con señales de saga canónica
  (prioridad, orden cronológico), reparto, dirección, género y año, excluyendo el actual, lo
  visto, lo bloqueado y lo retirado.
- `EL SISTEMA` muestra entre 5 y 15 similares; con menos de 5, la fila no se muestra.
- `EL SISTEMA` pone la saga del título primero, en orden cronológico de obras.
- `EL SISTEMA` entrega la fila lista a las 3 plataformas, con las marcas de compatibilidad
  del solicitante.
- `EL SISTEMA` muestra estados de carga y vacío; la fila funciona con el catálogo local del
  hub sin llamar al proveedor.

**Hecho cuando:**
- Una película de saga muestra su saga primero en cronología y luego similares por señales.
- Un título sin señales suficientes no muestra la fila (sin inventar).
- El perfil infantil recibe similares ya filtrados por el hub.

---

## 5. Propuestas de valor añadido (aceptadas vs. descartadas)

| Propuesta | Decisión |
|---|---|
| Inicio aligerado (M0) aplicado a las filas de descubrimiento | **Aceptada** |
| "Ahora en TV" en Inicio | **Descartada**: la TV se visita por su pestaña |
| Similares en ficha calculados en el hub | **Aceptada** |
| Rotación diaria de géneros con opción de anclar | **Aceptada** |
| Semilla diaria única compartida entre fila "Qué ver" y hero | **Aceptada** |
| "Mejor valoradas" y "Recomendaciones" como filas de Inicio | **Descartadas** (migran a Mi espacio y fichas) |
| Descubrimiento con muestreo FNV-1a por arranque (herencia MVP) | **Sustituido** por la semilla diaria con sesgo |

---

## 6. Requisitos no funcionales

| ID | Criterio verificable |
|---|---|
| RNF-M7-01 | La fila "Qué ver" y las filas rotadas responden en menos de 1 s en red local. |
| RNF-M7-02 | Los similares responden en menos de 1 s por título en red local con catálogo completo. |
| RNF-M7-03 | El cálculo editorial (diaria, rotación, similares) ocurre una vez en el hub; ningún cliente repite cálculos. |
| RNF-M7-04 | La composición de Inicio no bloquea la navegación: las filas completan de forma progresiva. |

---

## 7. Casos límite

| ID | Situación | Comportamiento esperado |
|---|---|---|
| E-M7-01 | Sin señales de gusto en perfil nuevo | Fila "Qué ver" aleatoria filtrada; aparece igual, sin error. |
| E-M7-02 | Sin novedades vigentes | La fila no existe en Inicio ni en pestañas. |
| E-M7-03 | Sin sagas publicables (menos de 3 obras) | No hay filas de sagas; los títulos siguen accesibles por catálogo y búsqueda. |
| E-M7-04 | Género con muy pocos títulos | Se salta en la rotación del día. |
| E-M7-05 | Cambio de día durante una sesión abierta | La fila "Qué ver" se mantiene estable hasta el próximo arranque o resincronía de datos. |
| E-M7-06 | Perfil infantil | Todas las filas (diaria, sagas, géneros, novedades, similares) llegan filtradas por el hub. |
| E-M7-07 | Título sin carátula en filas o hero | Respaldo legible; sin huecos. |
| E-M7-08 | Hub no responde | Filas con la caché del último estado; aviso de antigüedad; sin inventar filas. |
| E-M7-09 | Fila ocultada por el usuario | No se muestra para ese perfil hasta restaurarla (M8). |
| E-M7-10 | Título retirado que estaba en una fila | Desaparece de la fila; su historia queda en Mi espacio. |
| E-M7-11 | Saga con título único disponible | No se publica como fila (mínimo de publicación de M2). |
| E-M7-12 | "Ver todo" de una fila rotada | Muestra el conjunto completo de esa fila del día con filtros. |

---

## 8. Fuera de alcance de este módulo

- Las filas personales (Mi espacio, M0/M3).
- "Ahora en TV" (descartada).
- Recomendaciones por semillas de "me gusta"/favoritos como fila de Inicio (viven en Espacio
  personal; la señal sí alimenta el sesgo de la fila "Qué ver").
- Parrilla editorial configurable compleja (orden de filas por arrastrar, secciones
  personalizadas); el orden es fijo con cupo configurable.
- Catch-up y "por ver hoy" derivados de la guía (descartados con el módulo TV).

---

## 9. Dudas abiertas

Ninguna. Las dudas del borrador quedaron cerradas en la revisión:

1. **Fila diaria y Recomendaciones**: se mantienen ambas, cada una en su sitio; la fila
   diaria de Inicio se renombra **"Qué ver"** (aleatoria con la semilla del día y ligero
   sesgo a gustos), y Recomendaciones vive solo en Mi espacio, alimentada por las señales.
2. **Anclaje de géneros**: por perfil; cada perfil fija sus géneros que no rotan.
3. **Rotación de sagas y géneros**: completamente al azar con la misma semilla diaria, con
   ligero sesgo a los gustos y favoritos del perfil cuando existen.
4. **Forma de "Qué ver"**: fila completa; en Roku puede renderizar como fila de mosaicos.
5. **Enmienda por revisión posterior**: el hero de Inicio se alimenta de novedades y "Qué
   ver", y Mi espacio estrena hero propio con Recomendaciones (detalles en M0, RF-M0-05).
6. **Enmienda por revisión de QA (2026-12-18)**: la composición de Inicio remite a M0
   (RF-M0-04) y comparte su criterio de novedades (RF-M7-01, RF-M7-04); la semilla diaria es
   por perfil y usa la fecha del hub para garantizar la fila idéntica entre dispositivos
   (RF-M7-02).

---

## 10. Resumen de decisiones del módulo

| Tema | Decisión |
|---|---|
| Composición | Hero + Continuar viendo + Novedades (si hay) + fila "Qué ver" + sagas (2) + géneros (3), 0–8 configurable |
| "Ahora en TV" | Eliminada de Inicio |
| Qué ver | Semilla por día local; rotación al azar con ligero sesgo a "me gusta" (1,0) y favoritos (0,5); rebaraja al cambiar gustos |
| Recomendaciones | Solo en Mi espacio, con las mismas semillas; requiere señales para existir |
| Rotación | Diaria en géneros y sagas; anclaje de géneros opcional |
| Similares | 5–15, saga canónica primero en cronología, calculados en el hub, ocultos con <5 |
| Novedades | Inicio + pestañas; desaparece sin novedades; filtradas por perfil |
| Sesgo | "Me gusta" peso 1,0; favoritos 0,5; sin señales, aleatorio filtrado |
| Cálculo | Todo editorial en el hub; los clientes reciben filas listas |
