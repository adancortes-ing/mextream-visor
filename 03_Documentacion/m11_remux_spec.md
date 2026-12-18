# MeXtream Visor — Módulo M11: Remux (conversión de formatos)

| Campo | Valor |
|---|---|
| Producto | MeXtream Visor |
| Documento | Especificación del módulo M11 |
| Versión | 0.1 |
| Estado | BORRADOR |
| Plataformas | Hub (conversión), Roku/Android (solicitantes), Windows (disparo manual) |
| Herencia | Conversación del hub (`hub_v1_spec.md` RFH-08/09/10) |

---

## 1. Contexto y objetivo

M11 permite ver en Roku y Android la parte del catálogo que sus plataformas no reproducen de
fábrica (en el catálogo real del proveedor, casi la mitad es MKV). La regla de diseño es
clara y estrecha: **remux, no transcode**. Se cambia el envoltorio del archivo y, si hace
falta, la pista de audio; el video nunca se recomprime, y no se promete lo que un remux no
puede dar.

---

## 2. Actores y roles

| Actor | Alcance en este módulo |
|---|---|
| Hub | Detecta viabilidad, convierte, encola, gestiona el espacio, actualiza marcas |
| Roku/Android | Disparan la conversión bajo demanda al pedir un título no reproducible |
| Administrador | Configura cota y paralelismo; ve la cola en el panel |
| Usuario del escritorio | Dispara conversiones a propósito con "Convertir para TV" |

---

## 3. Historias de usuario

- **HU-M11-01**: Como usuario de Roku, quiero pedir una película en MKV y que se prepare
  sola para poder verla, sin salir de la app.
- **HU-M11-02**: Como usuario del escritorio, quiero mandar convertir una saga o favoritos
  para tenerla lista antes de verla en la TV.
- **HU-M11-03**: Como administrador, quiero ver la cola de conversiones y el espacio que
  ocupan, para saber qué está pasando en el servidor.

---

## 4. Requisitos funcionales (agrupados por núcleo)

### RF-M11-01 — Viabilidad y marcas

- `EL SISTEMA` (hub) evalúa si una entrada es convertible: contenedor no compatible con
  plataforma pero códecs internos sí → remux viable; pista de audio incompatible (p. ej.
  DTS) → remux con conversión de audio; códec de video incompatible → **no viable**, y la
  entrada queda "no disponible" para esa plataforma con causa legible.
- `EL SISTEMA` nunca encola una conversión inútil.
- `EL SISTEMA` actualiza la marca de compatibilidad (M2) al concluir la conversión.

**Hecho cuando:**
- Un MKV con H.264+AAC queda marcado reproducible tras el remux.
- Un contenedor con códec de video exótico se marca no disponible con causa, sin entrar en cola.

### RF-M11-02 — Remux bajo demanda

- `CUANDO` un cliente Roku o Android pide reproducir una entrada no reproducible con remux
  viable, `EL SISTEMA` (hub) inicia la conversión e informa su avance al solicitante.
- `CUANDO` el solicitante cancela la espera, `EL SISTEMA` continúa la conversión en segundo
  plano; la app queda navegable y el título queda listo para reproducir al concluir.
- `MIENTRAS` una conversión corre, `EL SISTEMA` no degrada el servicio a los demás clientes.
- `CUANDO` la conversión termina, `EL SISTEMA` registra el resultado y el título queda
  reproducible para cualquier cliente compatible con el resultado.
- `SI` la conversión falla, `ENTONCES EL SISTEMA` informa la causa al solicitante, conserva
  los originales intactos y permite reintentar.
- `EL SISTEMA` comparte una misma conversión entre todos los solicitantes del mismo título
  (sin duplicar trabajo).

**Hecho cuando:**
- Cancelar la espera no cancela la conversión; regresar luego encuentra el título listo.
- Dos clientes piden el mismo título: una sola conversión, dos notificaciones.
- Un fallo deja el título en su estado anterior con causa clara y reintento.

### RF-M11-03 — Conversión manual y cola

- `EL SISTEMA` (escritorio) ofrece "Convertir para TV" en la ficha de una entrada, que la
  encola con la misma prioridad que una bajo demanda.
- `EL SISTEMA` (panel) permite encolar conversiones y muestra la cola con avance y resultado.
- `EL SISTEMA` convierte **un título a la vez por defecto** (configurable en el panel),
  en orden de solicitud.
- `EL SISTEMA` no reinicia una conversión ya vigente; si el resultado existe y sirve, la
  respuesta es inmediata.

**Hecho cuando:**
- Encolar una serie entera deja la cola trabajando mientras el hub sigue sirviendo a todos.
- Pedir dos veces un título ya convertido no dispara nada nuevo.

### RF-M11-04 — Qué convierte exactamente

- `EL SISTEMA` copia las pistas de video y las de subtítulos sin modificarlas a un
  contenedor compatible con la línea base de Roku/Android (MP4/HLS).
- `EL SISTEMA` convierte a formato compatible solo la pista de audio cuando el remux puro no
  alcanza (heredado: DTS a AAC/AC3).
- `EL SISTEMA` conserva los subtítulos SRT; omite los PGS/ASS (no convertibles de forma
  barata y no reproducibles en la plataforma destino) sin error ni aviso bloqueante.
- `EL SISTEMA` nunca recomprime video y no promete remux para códecs de video no soportados
  por la plataforma destino.

**Hecho cuando:**
- El archivo convertido reproduce con la misma calidad visual que el original (copias de
  pistas, sin re-encoding).
- Un audio DTS se vuelve audible en Roku; un PGS ausente no rompe nada.

### RF-M11-05 — Espacio de conversiones

- `EL SISTEMA` guarda los resultados en una zona propia del servidor con cota de **50 GB por
  defecto**, configurable en el panel.
- `CUANDO` la zona alcanza su cota, `EL SISTEMA` libera espacio eliminando primero los
  títulos con más tiempo sin reproducirse.
- `EL SISTEMA` nunca elimina catálogo, datos del proveedor ni datos de usuario al liberar
  espacio.
- `CUANDO` se libera el espacio de un título, `EL SISTEMA` lo desmarca como convertido y
  vuelve a ofrecerlo bajo demanda si alguien lo pide de nuevo.

**Hecho cuando:**
- Con la cota llena, la siguiente conversión libera espacio automáticamente o se cancela
  con aviso, sin corromper nada.
- Un título convertido y limpiado vuelve a ofrecerse con su conversión bajo demanda.

### RF-M11-06 — Interrupciones y estado

- `CUANDO` el hub se interrumpe con una conversión a medias, al reiniciar la descarta o la
  reinicia de forma segura; los originales quedan intactos.
- `CUANDO` un archivo convertido resulta dañado al reproducir, `EL SISTEMA` lo detecta, lo
  elimina y ofrece reconversión.
- `CUANDO` la entrada del proveedor desaparece, su versión convertida se elimina con la
  siguiente limpieza.

**Hecho cuando:**
- Un corte de luz a mitad de conversión no corrompe ni el original ni la base.
- Un convertido dañado no queda eternamente roto: se detecta y se reconvierte.

---

## 5. Propuestas de valor añadido (aceptadas vs. descartadas)

| Propuesta | Decisión |
|---|---|
| Remux bajo demanda con espera cancelable y app navegable | **Aceptada** |
| "Convertir para TV" desde la ficha del escritorio | **Aceptada** |
| Cota de 50 GB por defecto (configurable) | **Aceptada** (ajuste del usuario desde 100) |
| Disparo bajo demanda desde Roku y Android | **Aceptada** |
| Una conversión a la vez por defecto (configurable) | **Aceptada** |
| SRT se conservan; PGS/ASS se omiten | **Aceptada** (valor por defecto) |
| Transcodificación de video en tiempo real | **Descartada por diseño** (no viable con el hardware; no se promete) |
| Conversión masiva anticipada de todo el catálogo | **Descartada**: desperdicia espacio y CPU |
| El hub sirve el stream convertido en vivo (sin archivo) | **Descartado**: se convierte a archivo y se sirve como resultado |

---

## 6. Requisitos no funcionales

| ID | Criterio verificable |
|---|---|
| RNF-M11-01 | Una conversión bajo demanda de película estándar (≤ 4 GB) queda lista en minutos, sin recomprimir video. |
| RNF-M11-02 | El resto del hub no se degrada durante una conversión (sincronías, guía y datos siguen respondiendo). |
| RNF-M11-03 | La cota de espacio se respeta con verificación en el panel (uso y limpieza aplicada). |
| RNF-M11-04 | Los originales del proveedor jamás se modifican ni se borran por el módulo. |

---

## 7. Casos límite

| ID | Situación | Comportamiento esperado |
|---|---|---|
| E-M11-01 | Cota llena durante una conversión | Libera espacio según LRU o cancela con aviso; nada se corrompe. |
| E-M11-02 | Dos peticiones simultáneas del mismo título | Una sola conversión compartida. |
| E-M11-03 | Códec de video no soportado | "No disponible" con causa; sin conversión inútil. |
| E-M11-04 | Archivo original bloqueado o ilegible | Fallo informado con causa; reintento posible. |
| E-M11-05 | Corte de energía a mitad | Conversión descartada o reiniciada de forma segura al reiniciar el hub. |
| E-M11-06 | Resultado dañado | Detectado al reproducir; eliminado y reconvertible. |
| E-M11-07 | Entrada retirada del proveedor con conversión vigente | La conversión se elimina en la próxima limpieza. |
| E-M11-08 | Pista de audio múltiple | Se conserva la pista principal y se convierte si es incompatible; no se promete todas. |
| E-M11-09 | El servidor se queda sin espacio en general | Aviso general de disco (M1/E-M1); la cola se pausa con estado claro. |
| E-M11-10 | Cancelación de la espera y cierre de la app | La conversión sigue; el título queda listo para la próxima visita. |
| E-M11-11 | Configuración de paralelismo a 1 durante cola activa | Se aplica a partir de la siguiente conversión; la en curso no se interrumpe. |
| E-M11-12 | Título convertido reproducido por Windows | Es válido también: cualquier cliente compatible con MP4/HLS lo usa. |

---

## 8. Fuera de alcance de este módulo

- Transcodificación de video en tiempo real.
- Conversión masiva por adelantado del catálogo.
- Convertir subtítulos gráficos (PGS/ASS) o audio inmutable a todos los idiomas.
- Servir video en vivo por el hub (el resultado es un archivo servible).
- Remux por parte de los clientes (todo ocurre en el hub).

---

## 9. Dudas abiertas

1. `[NECESITA ACLARACIÓN]` ¿El panel también dispara conversiones manuales por título o saga
   (propuesto: sí, además del botón del escritorio)?
2. `[NECESITA ACLARACIÓN]` ¿La cota configurable admite "sin límite" (propuesto: no; siempre
   hay cota para proteger el disco)?

---

## 10. Resumen de decisiones del módulo

| Tema | Decisión |
|---|---|
| Regla de diseño | Remux, no transcode; el video nunca se recomprime |
| Disparo | Bajo demanda (Roku y Android), manual ("Convertir para TV", escritorio) y cola |
| Espera | Cancelable sin cancelar la conversión; app navegable; título listo al terminar |
| Contenido | Copia de pistas + conversión de audio si hace falta (DTS); SRT sí, PGS/ASS omitidos |
| Espacio | 50 GB por defecto, configurable; limpieza LRU de lo menos visto |
| Paralelismo | Una conversión a la vez por defecto, configurable |
| Marcas | La compatibilidad (M2) se actualiza al concluir; no disponible si el video no da |
| Integridad | Originales intactos siempre; interrupciones seguras; dañado se re-convierte |
