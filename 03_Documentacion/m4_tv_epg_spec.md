# MeXtream Visor — Módulo M4: TV en vivo y EPG

| Campo | Valor |
|---|---|
| Producto | MeXtream Visor |
| Documento | Especificación del módulo M4 |
| Versión | 0.1 |
| Estado | APROBADO |
| Plataformas | Hub (parsea y sirve la guía), Windows/Roku/Android (TV en vivo y guía por canal) |
| Herencia | Reglas del MVP y del borrador `hub_v1_spec.md` |

---

## 1. Contexto y objetivo

M4 es el corazón del uso en sala: TV en vivo con guía fiable sin depender de la app del
proveedor. El hub asume todo el trabajo pesado (parsear el XMLTV una vez, mapear canales,
rebanar la guía por canal) y los clientes solo consumen datos listos y reproducción directa
del proveedor.

Dato de contexto decisivo: **el proveedor no entrega ninguna programación, lista EPG ni
guía**; la guía del producto proviene del método propio que la versión Windows ya
implementó: descubrimiento de guías públicas en diversos sitios, heredado íntegro al hub
(`guides-v5`).

Cambio de filosofía frente al MVP: nadie más interpreta XML; la guía es un servicio del hub;
la pantalla dividida desaparece; el mapeo manual es tarea del administrador, no del usuario.

---

## 2. Actores y roles

| Actor | Alcance en este módulo |
|---|---|
| Hub | Parsea el XMLTV, mapea canales, sirve ahora/siguiente y guía hoy+mañana en hora local |
| Administrador | Mapea canales a mano en el panel cuando la ambigüedad o el auto fallan |
| Usuario | Ve TV, cambia de canal, consulta la guía, marca favoritos |
| Perfil infantil | No ve canales adultos en ninguna plataforma (filtro del hub) |

---

## 3. Historias de usuario

- **HU-M4-01**: Como usuario, quiero abrir la app y que siga sonando mi último canal para usar
  la TV sin fricción.
- **HU-M4-02**: Como usuario, quiero ver qué están emitiendo ahora y qué viene después en la
  lista de canales, para elegir sin abrir cada canal.
- **HU-M4-03**: Como usuario, quiero la guía del canal de hoy y mañana en todas mis
  pantallas, para decidir qué ver más tarde.
- **HU-M4-04**: Como administrador, quiero mapear a mano los canales que el automático no
  resolvió, para que la guía esté correcta en toda la casa.
- **HU-M4-05**: Como usuario, quiero mis canales favoritos y mi historial en cualquier
  dispositivo de la casa.

---

## 4. Requisitos funcionales (agrupados por núcleo)

### RF-M4-01 — Pantalla de TV por plataforma

- `EL SISTEMA` (Windows) muestra TV en tres zonas: categorías a la izquierda, lista compacta
  de canales al centro y el reproductor con el canal seleccionado.
- `EL SISTEMA` (Android y Roku) muestra una lista navegable de canales con el reproductor
  como superficie principal; el detalle de layout de cada una lo fija su spec de shell (M0)
  y de plataforma.
- `CUANDO` el usuario entra a TV, `EL SISTEMA` reproduce automáticamente el último canal
  visto del perfil; sin historial, el primero de la primera categoría.
- `EL SISTEMA` lista cada canal con logo, nombre y programa actual/siguiente; un canal sin
  logo muestra iniciales o color, nunca un hueco roto.
- `EL SISTEMA` ofrece como categorías las del proveedor más Favoritos e Historial.
- `EL SISTEMA` filtra la lista de canales ya recibida en el cliente por nombre y categoría,
  en tiempo real y con los mismos criterios de comparación del buscador (sin mayúsculas ni
  acentos, M6); es un filtro sobre la lista visible, no una búsqueda del hub ni un índice
  local, y funciona también con la lista cacheada (E-M4-14).
- `EL SISTEMA` no muestra canales que el hub ya filtró por perfil (adulto bloqueado).

**Hecho cuando:**
- Entrar a TV reproduce el último canal sin intervención adicional.
- Favoritos e Historial aparecen aunque el proveedor no los traiga.
- Un filtro rápido reduce la lista en tiempo real sin recargar el reproductor.
- En perfil infantil no existe ningún canal adulto en la lista ni por búsqueda.

### RF-M4-02 — Reproducción de canal en vivo

- `EL SISTEMA` reproduce el stream directamente contra el proveedor (el hub no intermedia).
- `EL SISTEMA` muestra un indicador discreto de estado: conectando, reproduciendo,
  buffering o error, con causa legible y acción posible.
- Controles de TV: en Windows, play/pausa, volumen, pista de audio, subtítulos cuando la
  emisión los trae, relación de aspecto, pantalla completa y PiP; en Android, táctiles
  equivalentes; en Roku, los mínimos del mando (pausa/reanudar, favorito, cambiar canal).
  No existe control de velocidad en TV.
- `EL SISTEMA` configuran el buffer de TV en bajo/medio/alto por dispositivo, con estabilidad
  por defecto (herencia: 5/20/60 s).
- `CUANDO` el usuario sale de TV, `EL SISTEMA` detiene la reproducción y libera la conexión;
  cambiar de pestaña o de app también; sin mini reproductor persistente.
- `SI` el proveedor rechaza la reproducción por límite de conexiones, `ENTONCES EL SISTEMA`
  avisa con la causa y alternativas (cerrar otro stream en otro dispositivo, esperar,
  reintentar).
- `EL SISTEMA` reproduce un solo canal a la vez (la pantalla dividida quedó fuera del
  producto).

**Hecho cuando:**
- El cambio de canal responde visualmente en menos de 1 s y reproduce cuando el buffer está
  listo.
- Salir de TV y volver reproduce un canal único; nunca quedan audiciones solapadas.
- Un rechazo por límite de conexiones no deja la pantalla en negro: avisa y ofrece acciones.

### RF-M4-03 — Ahora/siguiente y guía por canal

- `EL SISTEMA` muestra ahora/siguiente según la prioridad: guía mapeada (manual en el panel,
  la declarada por la lista `url-tvg` o la descubierta; precedencia en RF-M4-04); si el
  canal carece de guía, ahora/siguiente del panel del proveedor solo cuando el proveedor
  llegue a exponerlos (no es el caso de esta fuente: no entrega EPG, §1); sin ningún dato,
  "Sin información" y reproducción normal.
- `EL SISTEMA` ofrece la guía del canal de hoy y mañana en Windows, Roku y Android (lista de
  programas con título, descripción, inicio, fin y progreso si está en emisión).
- `EL SISTEMA` convierte la guía a la zona horaria local y respeta los cambios de horario; si
  la guía no declara zona, se asume la local del servidor.
- `CUANDO` el usuario pulsa un programa, `EL SISTEMA` muestra su detalle; los programas
  pasados no ofrecen reproducción (sin catch-up).

**Hecho cuando:**
- Un canal mapeado muestra su guía de hoy y mañana en las 3 plataformas.
- Un canal sin mapeo ni panel muestra "Sin información" y reproduce igual.
- Un programa de las 20:00 declarado en otra zona se ve a la hora local correcta en los
  cambios de horario.

### RF-M4-04 — Guía servida por el hub

- `EL SISTEMA` (hub) es el encargado de obtener la guía. Como el proveedor no entrega EPG,
  `EL SISTEMA` (hub) ejecuta el algoritmo de descubrimiento heredado de la versión Windows:
  busca guías públicas en diversos sitios, evalúa candidatos (con ranking por país y votos),
  y las adopta con los límites heredados (máx. 22 guías, 5.000 canales por guía, reintento
  a los 7 días ante fallo).
- `EL SISTEMA` (hub) descarga, parsea y almacena la guía completa del servidor; ningún
  cliente descarga ni interpreta XMLTV.
- `EL SISTEMA` (hub) mapea automáticamente por identificador y, en su defecto, por nombre y
  logo con el ranking heredado; la ambigüedad deja el canal sin mapear para resolución manual.
- `CUANDO` el administrador configura una guía manual en el panel, `EL SISTEMA` (hub) la usa
  con prioridad sobre la descubierta; la descubierta opera por defecto sin intervención. La
  precedencia completa entre fuentes de guía es: manual en el panel > `url-tvg` declarada
  por la lista > descubierta (`guides-v5`).
- `CUANDO` transcurre más de un día desde la última actualización de guía, `EL SISTEMA`
  (hub) la refresca; el refresco manual vive en el panel.
- `SI` una guía nueva está corrupta, incompleta o inaccesible, `ENTONCES EL SISTEMA` (hub)
  conserva la guía anterior y registra el fallo en el panel, sin romper a los clientes.
- `EL SISTEMA` (hub) retiene la guía según la política heredada (horizonte de días a fijar
  con la Arquitecta) y sirve por canal bajo demanda.
- Entre fuentes automáticas, la guía `url-tvg` declarada por la lista prevalece sobre la
  descubierta (`guides-v5`).

**Hecho cuando:**
- Un XMLTV enorme se procesa en el servidor con progreso en el panel, sin bloquear a nadie.
- Tras un refresco, los programas nuevos aparecen en los clientes sin reiniciar nada.
- Una guía corrupta no cambia nada visible en TV salvo el aviso en el panel.

### RF-M4-05 — Mapeo manual solo en el panel

- `EL SISTEMA` (panel) ofrece "Mapear canal" para el canal seleccionado: recalcula solo ese
  canal, sustituye un mapeo manual previo y, sin candidato, lo deja sin asignar.
- `EL SISTEMA` (panel) ofrece "Mapear todo": recalcula los automáticos y conserva los
  manuales.
- `EL SISTEMA` (panel) lista los canales sin mapear para asignarlos a mano; asignados,
  desaparecen de la lista.
- `EL SISTEMA` (hub) comparte el resultado del mapeo con todos los clientes al instante; un
  mapeo manual prevalece sobre el automático.

**Hecho cuando:**
- Mapear un canal corrige su guía en las 3 plataformas sin reiniciar nada.
- "Mapear todo" no toca los manuales ya asignados.
- Ningún cliente ofrece herramientas de mapeo.

### RF-M4-06 — Favoritos e historial de canales

- `EL SISTEMA` (hub) guarda por perfil los favoritos de canales y el historial de los últimos
  50 canales, ordenado por recencia, compartidos entre plataformas.
- `EL SISTEMA` muestra Favoritos e Historial como categorías propias de la lista.
- `CUANDO` el usuario marca o desmarca un favorito en cualquier dispositivo, el cambio se
  aplica en el hub y se refleja en los demás.

**Hecho cuando:**
- Un favorito marcado en el teléfono aparece en la TV al resincronizar datos.
- El historial respeta el tope de 50 y ordena por recencia en todas las plataformas.

---

## 5. Propuestas de valor añadido (aceptadas vs. descartadas)

| Propuesta | Decisión |
|---|---|
| Guía por canal (hoy + mañana) en las 3 plataformas, servida por el hub | **Aceptada** |
| Mapeo EPG manual solo en el panel | **Aceptada** |
| Un solo canal a la vez; pantalla dividida eliminada | **Aceptada** (el usuario la descarta) |
| Heredar prioridad de guía: mapeado XMLTV > panel > "Sin información" | **Aceptada** |
| Parrilla completa navegable de todos los canales | **Descartada** (guía por canal; reevaluable a futuro) |
| Zapping por número de canal y numeración manual | **Descartada** (herencia del MVP: fuera de alcance) |
| Catch-up / ver programas pasados | **Descartada**: la guía informativa no reproduce pasados |
| Mini reproductor persistente al salir de TV | **Descartada** (herencia) |

---

## 6. Requisitos no funcionales

| ID | Criterio verificable |
|---|---|
| RNF-M4-01 | Un stream válido empieza en menos de 5 s en condiciones normales; el cambio de canal responde visualmente en menos de 1 s. |
| RNF-M4-02 | Las consultas de ahora/siguiente y guía por canal responden en menos de 1 s en red local. |
| RNF-M4-03 | El parseo de XMLTV se realiza en el servidor sin bloquear el servicio ni a los clientes. |
| RNF-M4-04 | El buffer por defecto resiste cortes breves de red; los modos bajo/medio/alto cambian el comportamiento observable. |
| RNF-M4-05 | Ningún cliente almacena ni interpreta el XMLTV original. |

---

## 7. Casos límite

| ID | Situación | Comportamiento esperado |
|---|---|---|
| E-M4-01 | Canal sin logo | Iniciales o color legible; sin hueco roto. |
| E-M4-02 | Canal sin EPG ni panel | "Sin información" y reproducción normal. |
| E-M4-03 | Guía XMLTV corrupta o inaccesible | Conserva la guía anterior; aviso en el panel; TV funciona. |
| E-M4-04 | XMLTV enorme | Procesado en el hub con progreso; los clientes no notan. |
| E-M4-05 | Mapeo ambiguo (varios candidatos) | Canal queda sin mapear; se lista para resolución manual en el panel. |
| E-M4-06 | Cambio de horario o zona declarada distinta | Programas a la hora local correcta en ambos cambios. |
| E-M4-07 | Reloj del servidor desviado | La guía se sirve por la zona declarada (o la local del servidor si no declara zona, RF-M4-03); el "ahora" de emisión se calcula con el reloj del servidor, nunca con el del proveedor. |
| E-M4-08 | Sin canales en la fuente | TV muestra estado vacío explicativo; VOD sigue funcionando. |
| E-M4-09 | Límite de conexiones al reproducir | Aviso con causa y alternativas; sin pantalla negra. |
| E-M4-10 | Canal adulto con perfil infantil | No aparece en lista, filtro ni búsqueda; el hub ya lo filtró. |
| E-M4-11 | Sin historial de canales | Autoplay al primero de la primera categoría. |
| E-M4-12 | Historial lleno (50) | Se descarta el más antiguo al registrar uno nuevo. |
| E-M4-13 | Cambio de perfil durante TV | Se detiene el audio y se aplica el perfil nuevo (nada del anterior). |
| E-M4-14 | Sin red | La lista y la guía cacheadas siguen visibles; reproducir avisa que requiere conexión. |
| E-M4-15 | Programa pasado seleccionado en la guía | Detalle informativo sin acción de reproducción. |
| E-M4-16 | Fuente solo con TV en vivo | TV funciona completa; Películas y Series muestran su estado vacío (M2). |
| E-M4-17 | El proveedor cambia categoría o nombre de un canal mapeado manualmente | El mapeo manual se conserva (queda atado al identificador del canal) y sigue aplicando; si el canal desaparece, el mapeo queda dormido y reaplica si vuelve (E-M1-15). |

---

## 8. Fuera de alcance de este módulo

- Pantalla dividida (descartada por decisión del usuario).
- Parrilla EPG completa, zapping por número, recordatorios de programas.
- Catch-up o archivo de programas pasados.
- Mini reproductor persistente al cambiar de pestaña o de app.
- Descarga, grabación o cast de emisiones.
- Edición de la guía o del catálogo de canales desde los clientes (todo en el panel).

---

## 9. Dudas abiertas

Ninguna. Las dudas del borrador quedaron cerradas en la revisión:

1. **Retención de la guía en el hub**: se fija en la planificación técnica (Arquitecta);
   la spec mantiene la base heredada (programas de 2 días) y exige que ninguna guía corrupta
   sustituya a la vigente.
2. **PiP de TV en Windows**: se mantiene (heredado), solo en esa plataforma.
3. **Enmienda por revisión de QA (2026-12-18)**: se fijó la precedencia de fuentes de guía
   (manual > `url-tvg` > descubierta; RF-M4-04), se condicionó la rama del panel del
   proveedor a que el proveedor exponga ahora/siguiente, cosa que esta fuente no hace
   (RF-M4-03), se aclaró que el filtro rápido de TV es local sobre la lista recibida con los
   criterios del buscador (RF-M4-01), se precisó E-M4-07 y se añadió E-M4-17.

---

## 10. Resumen de decisiones del módulo

| Tema | Decisión |
|---|---|
| Guía | Servida por el hub; obtención por el algoritmo de descubrimiento heredado (el proveedor no entrega EPG); por canal, hoy + mañana, en las 3 plataformas; nadie parsea XML |
| Prioridad de datos | Mapeado XMLTV > panel del proveedor > "Sin información" (no bloquea) |
| Mapeo | Automático en el hub; manual solo en el panel; manual > automático; compartido al instante |
| Reproducción | Directa al proveedor; un canal a la vez; pantalla dividida eliminada |
| Controles | Completos en Windows, táctiles en Android, mínimos en Roku; sin velocidad en TV |
| Buffer | Bajo/medio/alto por dispositivo; estabilidad por defecto |
| Favoritos/Historial | Por perfil, compartidos; historial de 50 por recencia |
| Adultos | Filtrados por el hub según el perfil; nunca llegan al cliente |
| Salir de TV | Detiene y libera; sin mini reproductor |
