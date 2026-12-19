# MeXtream Visor — Módulo M5: VOD y reproducción

| Campo | Valor |
|---|---|
| Producto | MeXtream Visor |
| Documento | Especificación del módulo M5 |
| Versión | 0.1 |
| Estado | APROBADO |
| Plataformas | Hub (resuelve URLs), Windows/Roku/Android (fichas y reproducción) |
| Herencia | Reglas del MVP y del borrador `hub_v1_spec.md` |

---

## 1. Contexto y objetivo

M5 define la experiencia de películas y series: fichas, temporadas y episodios, progreso,
reanudación y el reproductor. Es también donde el producto corrige dos deudas explícitas de la
versión anterior que el usuario nombró: el salto automático al siguiente episodio (que daba
problemas) y "Continuar viendo" en series (que nunca funcionó del todo).

Reglas nuevas de este módulo: la URL de reproducción la resuelve el hub (el cliente solo la
usa) y el volumen deja de ser dato de perfil: cada plataforma sigue su naturaleza (PC con
volumen interno; móvil y TV con el del dispositivo).

---

## 2. Actores y roles

| Actor | Alcance en este módulo |
|---|---|
| Hub | Entrega la URL jugable por entrada; registra el progreso que los clientes envían |
| Usuario | Navega fichas, reproduce, reanuda, marca episodios vistos |
| Perfil infantil | Ve y reproduce solo contenido permitido (M3); el remux (M11) le aplica igual |

---

## 3. Historias de usuario

- **HU-M5-01**: Como usuario, quiero abrir una serie y continuar exactamente en el episodio y
  minuto donde la dejé, en cualquier dispositivo de la casa.
- **HU-M5-02**: Como usuario, quiero que cada capítulo que termino quede marcado como visto
  de forma fiable, para saber por dónde voy.
- **HU-M5-03**: Como usuario, quiero que al terminar un episodio siga el siguiente solo, sin
  saltos dobles ni bucles raros.
- **HU-M5-04**: Como usuario, quiero los controles esenciales del reproductor (audio,
  subtítulos, aspecto y saltos incrementales) en todas mis pantallas.

---

## 4. Requisitos funcionales (agrupados por núcleo)

### RF-M5-01 — Fichas de película y serie

- `EL SISTEMA` muestra la ficha con fondo, carátula, título limpio, año, nota saneada,
  géneros normalizados, duración, sinopsis, reparto y dirección; los campos ausentes se
  omiten sin huecos.
- `EL SISTEMA` ofrece en la ficha: Reproducir/Reanudar, "Me gusta", Favorito, "Ver después",
  Marcar visto y Similares (señalado en M7). Sin selector de versiones (catálogo plano, M2).
- `EL SISTEMA` distingue "Me gusta" de Favorito: "Me gusta" es una **señal de gusto** para el
  algoritmo de recomendaciones (peso 1,0 frente a 0,5 de los favoritos, herencia de la
  v0.7), sin lista ni fila propia; Favorito es la playlist personal por perfil. "Me gusta"
  nunca crea una playlist ni una fila en Mi espacio.
- `EL SISTEMA` muestra en la ficha la fila de "Otras versiones" cuando existen duplicados
  con título normalizado exacto (M2), como navegación a sus fichas.
- `EL SISTEMA` (serie) muestra temporadas y episodios con miniatura, sinopsis, duración, nota
  y progreso; cambiar de temporada actualiza la lista de episodios.
- `EL SISTEMA` (serie) permite reproducir por el episodio pendiente, marcar episodios o
  temporadas enteras como vistos, y desmarcarlos.
- `CUANDO` termina un episodio o se marca como visto, `EL SISTEMA` lo registra como visto
  **por episodio, de forma exacta y persistente** (corrección del defecto heredado).
- `EL SISTEMA` muestra ficha informativa sin reproducción para entradas retiradas o no
  disponibles en la plataforma (según las marcas de M2 y el remux de M11).
- `EL SISTEMA` aplica las restricciones del perfil a toda la ficha.
- `EL SISTEMA` conserva la posición de scroll de la ficha al volver del reproductor.

**Hecho cuando:**
- Todos los campos disponibles se muestran y los ausentes no dejan huecos.
- Marcar una temporada entera actualiza todos sus episodios de una vez y persiste.
- Volver del reproductor deja la ficha en la misma zona.

### RF-M5-02 — Continuar viendo (corrección principal)

- `EL SISTEMA` muestra en "Continuar viendo" una tarjeta por serie, con el **episodio visto
  más recientemente** como referencia: si quedó a medias, se ofrece reanudarlo; si terminó,
  el siguiente pendiente.
- `EL SISTEMA` prioriza por recencia de episodio visto: el último episodio reproducido o
  marcado manda sobre el orden por número de temporada/episodio.
- `CUANDO` una película queda a medias, entra en "Continuar viendo" con su posición.
- `CUANDO` el usuario quita un título de "Continuar viendo" desde su menú, `EL SISTEMA` borra
  su progreso de reanudación (la posición guardada) y deja de ofrecerlo; no desmarca los
  episodios ya vistos ni toca favoritos ni historial.
- `EL SISTEMA` nunca ofrece en "Continuar viendo" un episodio ya marcado visto salvo que sea
  el más reciente a medias.

**Hecho cuando:**
- Ver parcialmente un episodio nuevo actualiza la tarjeta de la serie a ese episodio.
- Terminar una serie completa la saca de "Continuar viendo".
- El comportamiento es idéntico en las 3 plataformas (los datos vienen del hub).

### RF-M5-03 — Progreso, reanudación y visto

- `EL SISTEMA` guarda el progreso cada 5 segundos y al pausar, salir o cerrar; un cierre
  inesperado conserva el último progreso guardado.
- `EL SISTEMA` reanuda automáticamente si se ha visto más del 2 % y quedan más de 2 minutos,
  con aviso de "Empezar de nuevo"; si quedan menos de 2 minutos, empieza desde el principio.
- `EL SISTEMA` marca como visto al 90 % o al terminar; el usuario puede marcar o desmarcar
  a mano.
- `EL SISTEMA` permite ocultar lo visto en filas y rejillas.
- `EL SISTEMA` envía el progreso al hub al momento; otro dispositivo lo recibe en su próxima
  consulta (regla "el más reciente gana", M3/M10).

**Hecho cuando:**
- Cerrar la app conserva la posición con precisión de segundos.
- Pausar en un dispositivo y abrir en otro ofrece reanudar desde el mismo punto.
- Al cruzar el 90 % el episodio pasa a visto; la acción manual lo revierte.

### RF-M5-04 — Reproductor y controles por plataforma

- `EL SISTEMA` muestra controles superpuestos que se ocultan a los 3 segundos de inactividad
  y reaparecen al mover el mando, tocar o pulsar una tecla.
- `EL SISTEMA` no ofrece control de velocidad de reproducción con sonido en ninguna
  plataforma.
- `EL SISTEMA` ofrece navegación por **saltos incrementales** al repetir (10 s → 30 s →
  1 min → 5 min; el ciclo se reinicia al soltar), en las 3 plataformas: barra de progreso y
  atajos de teclado en Windows, barra y saltos táctiles en Android, y saltos por mando en
  Roku.
- `EL SISTEMA` ofrece pista de audio y subtítulos incluidos de la emisión; sin subtítulos no
  aparece el control (sin error).
- `EL SISTEMA` permite ajustar el estilo de subtítulos (tamaño, color, contorno, posición) en
  Windows y Android; en Roku se ajusta al estilo nativo de la plataforma.
- `EL SISTEMA` ofrece control interno de relación de aspecto en **todas las plataformas**,
  independiente del zoom del dispositivo, con el ciclo heredado (natural → forzar 16:9 →
  4:3 → 2.35:1) para corregir contenido apaisado que el zoom nativo solo recorta; el zoom
  nativo del dispositivo se suma al interno.
- `EL SISTEMA` ofrece pantalla completa en Windows; en Android y Roku, los controles
  equivalentes de su plataforma.
- `EL SISTEMA` mantiene el volumen por naturaleza de plataforma: Windows guarda volumen
  interno además del del sistema; Android y Roku siguen el volumen del dispositivo, sin
  parámetro interno propio.
- `EL SISTEMA` aplica el buffer de reproducción configurado por dispositivo (bajo/medio/alto;
  herencia 5/20/60 s).

**Hecho cuando:**
- Cada control ejecuta su acción y refleja el estado actual en todas las plataformas.
- Sin control de velocidad en ninguna plataforma; con saltos incrementales aplicados, la
  posición y el progreso siguen siendo coherentes.
- Cambiar el buffer modifica el comportamiento observable y el modo por defecto resiste
  cortes breves.

### RF-M5-05 — Resolución de URLs y errores de reproducción

- `CUANDO` un cliente pide reproducir una entrada, `EL SISTEMA` (hub) resuelve y entrega la
  URL jugable directa del proveedor; el cliente solo la usa y no construye ni resuelve nada.
- `EL SISTEMA` solo acepta URLs http/https/HLS; otros protocolos se ignoran.
- `SI` la URL entregada no responde, `ENTONCES EL SISTEMA` muestra error claro con reintentar
  y volver; el reproductor no queda en negro indefinido.
- `CUANDO` una entrada no es compatible con la plataforma (marca de M2), el cliente no la
  ofrece como reproducible; si el remux (M11) la convierte, la marca se actualiza.
- `CUANDO` cambia el perfil, `EL SISTEMA` detiene la reproducción.
- `EL SISTEMA` no descarga, graba ni envía el contenido a otros dispositivos.
- `[CONSIDERACIÓN DE SEGURIDAD]` En el protocolo Xtream, la URL jugable lleva la cuenta
  incrustada; el cliente nunca recibe usuario y contraseña por separado. La Arquitecta
  definirá el transporte seguro de estas URLs dentro de la red local.

**Hecho cuando:**
- Reproducir en cualquier cliente funciona con la URL que el hub entregó, sin configuración.
- Un stream caído muestra causa y acción, no una pantalla eterna cargando.
- Ningún cliente almacena ni construye credenciales del proveedor.

### RF-M5-06 — Siguiente episodio automático (corrección del defecto heredado)

- `CUANDO` termina un episodio, `EL SISTEMA` ofrece el salto al siguiente con una cuenta
  atrás visible y cancelable de 10 segundos por defecto, configurable en Ajustes (M8). El
  ajuste es un interruptor único "salto al siguiente episodio": activado, aplica la cuenta
  atrás; desactivado, no hay salto automático y, al terminar, el reproductor vuelve a la
  ficha.
- `EL SISTEMA` ejecuta un único salto por finalización: sin saltos dobles, sin bucles y sin
  reinicios del conteo por eventos espurios (fin de archivo, cambio de pista, buffering).
- `CUANDO` no hay siguiente episodio, `EL SISTEMA` no muestra la cuenta atrás.
- `CUANDO` la cuenta atrás llega a cero, `EL SISTEMA` reproduce el siguiente episodio desde
  el inicio y lo marca como el episodio en curso del perfil.
- `EL SISTEMA` marca el episodio terminado como visto antes de saltar.

**Hecho cuando:**
- Terminar un episodio muestra una sola cuenta atrás que se cancela y no reaparece.
- Llegar a cero inicia el siguiente episodio exactamente una vez.
- El episodio anterior queda marcado visto con independencia de si el salto se acepta o no.
- Con el interruptor desactivado, terminar un episodio vuelve a la ficha sin cuenta atrás.

---

## 5. Propuestas de valor añadido (aceptadas vs. descartadas)

| Propuesta | Decisión |
|---|---|
| Continuar viendo por serie gobernado por recencia de episodio, no por orden | **Aceptada** (corrige la brecha heredada) |
| Marca de visto exacta por episodio | **Aceptada** |
| Salto automático al siguiente episodio mantenido y arreglado (cuenta atrás única y cancelable) | **Aceptada** |
| Velocidad 0,25×–3× en todas las plataformas | **Descartada** en revisión: sin control de velocidad con sonido en ninguna; en su lugar, saltos incrementales |
| Control interno de relación de aspecto en las 3 plataformas | **Aceptada** en revisión: corrige contenido apaisado más allá del zoom del dispositivo |
| Cuenta atrás configurable (10 s por defecto) con interruptor único "salto al siguiente episodio" | **Aceptada** en revisión; precisada por decisión del dueño (2026-12-18) |
| URLs resueltas por el hub; el cliente solo usa | **Aceptada** |
| Volumen: interno en PC; del dispositivo en móvil/TV | **Aceptada** (cambio frente al MVP) |
| Selector de versiones / calidad preseleccionada | **Descartado** (sin grupos, M2) |
| Tráiler en navegador del sistema | **Solo Windows** (en Roku/Android no hay navegador; se omite el botón) |
| Miniaturas de fotograma al buscar, subtítulos externos | **Descartados** (herencia del MVP) |
| Descargas, grabación, cast | **Descartados** |

---

## 6. Requisitos no funcionales

| ID | Criterio verificable |
|---|---|
| RNF-M5-01 | Un stream válido empieza en menos de 5 s en condiciones normales. |
| RNF-M5-02 | El progreso enviado al hub persiste con precisión de segundos; un cierre forzado no pierde más que lo no guardado en el último intervalo. |
| RNF-M5-03 | Los controles responden al instante y se ocultan a los 3 s; ninguna animación bloquea la interacción. |
| RNF-M5-04 | La resolución de URL por el hub responde en menos de 1 s en red local. |
| RNF-M5-05 | Ninguna URL de reproducción aparece en registros o diagnóstico (contiene la cuenta del proveedor). |

---

## 7. Casos límite

| ID | Situación | Comportamiento esperado |
|---|---|---|
| E-M5-01 | Cierre inesperado durante reproducción | Se conserva el último progreso guardado. |
| E-M5-02 | Episodio con menos de 2 minutos restantes | Empieza desde el principio; sin falsa reanudación. |
| E-M5-03 | Varios episodios de la serie a medias | La tarjeta de "Continuar viendo" sigue el más recientemente visto. |
| E-M5-04 | Cuenta atrás interrumpida por buffering o cambio de pista | No se reinicia ni salta dos veces; un solo conteo por finalización real. |
| E-M5-05 | Sin siguiente episodio | Sin cuenta atrás; ficha ofrece la serie completa. |
| E-M5-06 | Stream caído a mitad | Error con causa, reintentar y volver; el progreso queda guardado. |
| E-M5-07 | Entrada marcada no disponible en la plataforma | No se ofrece reproducible; si hay remux (M11), entra la cola de conversión. |
| E-M5-08 | Cuenta vencida del proveedor | Navegar sigue; reproducir explica el vencimiento. |
| E-M5-09 | Sin red | La ficha y el catálogo cacheados se ven; reproducir avisa que requiere conexión. |
| E-M5-10 | Cambio de perfil durante reproducción | Se detiene y se aplican los datos del nuevo perfil. |
| E-M5-11 | Quitar de "Continuar viendo" | Se borra el progreso de reanudación (posición) y deja de ofrecerse; no se desmarcan episodios ya vistos; favoritos e historial intactos. |
| E-M5-12 | Marcar visto manual de un episodio no reproducido | Queda visto; "Continuar viendo" salta al siguiente pendiente. |
| E-M5-13 | Plataforma sin soporte para un salto incrementado | Se usa el salto simple que la plataforma permita; el control de velocidad no existe en ninguna. |
| E-M5-14 | Sinopsis o título largos | Recorte visual con acceso al texto completo. |
| E-M5-15 | Sin carátula ni fondo | Respaldo legible; sin huecos. |
| E-M5-16 | El mismo perfil reproduce la misma entrada en dos dispositivos a la vez | Cada dispositivo guarda su progreso; manda el registro más reciente por hora de guardado y el progreso nunca retrocede (regla de M3/M10); la última sesión en guardar define la posición de reanudación. |

---

## 8. Fuera de alcance de este módulo

- Descargas, grabación, cast o DLNA.
- Miniaturas de fotograma al mover la barra.
- Subtítulos externos o buscados.
- Selector de versiones y calidad preseleccionada (catálogo plano, M2).
- PiP en Android o Roku (Windows sí, heredado).
- Catch-up de programas pasados (M4).
- Lógica de remux (M11; aquí solo sus efectos sobre las marcas).

---

## 9. Dudas abiertas

Ninguna. Las dudas del borrador quedaron cerradas en la revisión:

1. **Cuenta atrás**: configurable y desactivable en Ajustes; 10 s por defecto.
2. **Tráiler**: solo en Windows (abre el navegador del sistema); en Roku y Android el botón
   se omite.
3. **"Velocidad"**: eliminado el control de velocidad en todas las plataformas; lo que se
   mantiene y refuerza es la navegación por saltos incrementales (10 s → 5 min).
4. **"Me gusta"**: aclarado como señal de gusto (no playlist, sin fila en Mi espacio),
   corregido también en M0.
5. **Enmienda por revisión de QA (2026-12-18)**: se corrigió el criterio de "velocidad
   aplicada" por saltos incrementales (RF-M5-04), se precisó que quitar de "Continuar
   viendo" borra la posición de reanudación sin desmarcar episodios vistos (RF-M5-02,
   E-M5-11), se añadió el caso de dos dispositivos reproduciendo a la vez (E-M5-16) y se
   retiró la fila "Saltos" duplicada del §10. Pendiente de decisión del dueño: el
   significado exacto de "desactivable" en la cuenta atrás del siguiente episodio
   (RF-M5-06 vs RF-M8-03).
6. **Decisión del dueño (2026-12-18)**: un único interruptor "salto al siguiente episodio"
   en Ajustes: activado aplica la cuenta atrás de 10 s (configurable); desactivado no hay
   salto automático y el reproductor vuelve a la ficha (RF-M5-06, RF-M8-03). Cierra el
   pendiente del punto 5.
7. **Limpieza de reauditoría (2026-12-18)**: HU-M5-04 dejó de enumerar la velocidad como
   control (no existe en ninguna plataforma, RF-M5-04).

---

## 10. Resumen de decisiones del módulo

| Tema | Decisión |
|---|---|
| Continuar viendo | Tarjeta por serie; manda el episodio visto más recientemente; visto exacto por episodio |
| Siguiente episodio | Salto automático con cuenta atrás configurable (10 s por defecto); interruptor único en M8: desactivado, sin salto y vuelve a la ficha; defecto heredado corregido |
| Saltos | Sin control de velocidad en ninguna plataforma; saltos incrementales 10 s → 5 min |
| Aspecto | Control interno en las 3 plataformas (natural → 16:9 → 4:3 → 2.35:1) más el zoom del dispositivo |
| Me gusta | Señal de gusto para recomendaciones (peso 1,0); sin playlist ni fila; Favorito sí es playlist |
| Políticas | Reanudar >2 % y >2 min; visto al 90 %; guardado cada 5 s; heredadas exactas |
| URLs | Resueltas por el hub; el cliente solo usa; consideración de seguridad anotada (cuenta en la URL) |
| Volumen | Interno en PC; del dispositivo en Android/Roku (sin valor interno) |
| Controles | Superpuestos ocultos a 3 s; audio y subtítulos incluidos; estilo en Windows/Android |
| Buffer | Bajo/medio/alto por dispositivo (5/20/60 s) |
| Fuera | Descargas, grabación, cast, miniaturas, subtítulos externos, selector de versiones |
