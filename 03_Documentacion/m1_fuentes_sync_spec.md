# MeXtream Visor — Módulo M1: Fuentes y sincronización

| Campo | Valor |
|---|---|
| Producto | MeXtream Visor |
| Documento | Especificación del módulo M1 |
| Versión | 0.1 |
| Estado | APROBADO |
| Plataformas | Hub (dueño), Windows (cliente con disparo manual), Roku y Android (solo lectura de estado) |
| Herencia | Reglas del MVP y del borrador `hub_v1_spec.md` tomadas como punto de partida |

---

## 1. Contexto y objetivo

M1 convierte al hub en el único punto que habla con el proveedor: una sola fuente (Xtream o
M3U), sincronizada automáticamente y capaz de servir catálogo actualizado a todos los
dispositivos de la casa. Unifica lo que antes hacía cada instalación por separado y elimina el
riesgo de los límites de conexiones de la cuenta por sincronías simultáneas de varios clientes.

Objetivo: catálogo fresco sin intervención del usuario, con la fuente administrada en un solo
lugar (panel del hub) y clientes que nunca tocan credenciales.

---

## 2. Actores y roles

| Actor | Alcance en este módulo |
|---|---|
| Administrador del hub | Da de alta, edita, prueba y corrige la fuente desde el panel; dispara sync manual |
| Usuario de escritorio | Dispara "Actualizar ahora"; ve antigüedad y estado del catálogo |
| Usuarios de Roku/Android | Ven antigüedad y estado del catálogo; no disparan sync |
| Proveedor | Único interlocutor externo del hub |

---

## 3. Historias de usuario

- **HU-M1-01**: Como dueño, quiero dar de alta la fuente una sola vez en el panel para que
  todos los dispositivos reciban el mismo catálogo sin configurar nada en cada uno.
- **HU-M1-02**: Como usuario, quiero que el catálogo se actualice solo cada 6 horas para no
  pensar nunca en sincronizar.
- **HU-M1-03**: Como usuario del escritorio, quiero un botón "Actualizar ahora" para forzar
  una sincronización cuando sé que el proveedor acaba de subir contenido.
- **HU-M1-04**: Como administrador, quiero saber siempre cuándo fue la última sincronización
  correcta y qué pasó con el último intento, para diagnosticar sin adivinar.
- **HU-M1-05**: Como administrador, quiero corregir la clasificación de un ítem de una lista
  M3U una sola vez en el panel y que la corrección sobreviva a cada resincronización.

---

## 4. Requisitos funcionales (agrupados por núcleo)

### RF-M1-01 — Gestión de la fuente en el panel del hub

- `EL SISTEMA` gestiona una única fuente activa, de tipo Xtream (servidor http/https
  normalizado, usuario y contraseña) o M3U (URL o archivo local del servidor).
- `CUANDO` se da de alta o edita una fuente, `EL SISTEMA` ofrece prueba de conexión con
  resultado diferenciado: éxito, credenciales, cuenta vencida, red, formato inesperado o
  bloqueo del proveedor.
- `EL SISTEMA` valida la cuenta de forma tolerante (acepta `1`/`"1"`/`true`/`Active`/variantes;
  rechaza solo inactividad o vencimiento), como el MVP.
- `EL SISTEMA` ofrece por fuente los 4 campos avanzados: agente de usuario, referente, tiempo
  de espera y límite de conexiones, con valores por defecto si quedan vacíos.
- `CUANDO` se edita la fuente sin cambiar su identidad, `EL SISTEMA` conserva el catálogo y
  los datos de usuario.
- `CUANDO` cambia la identidad de la fuente (tipo+servidor+usuario en Xtream; URL/ruta en
  M3U), `EL SISTEMA` exige confirmación en el panel antes de sustituir el catálogo.
- `CUANDO` se confirma el reemplazo, `EL SISTEMA` sustituye el catálogo y conserva dormidos
  los datos de usuario del perfil atados al catálogo anterior (favoritos, "Ver después",
  progreso, visto, historial, colecciones y etiquetas, y correcciones M3U), al estilo de
  los retirados (RF-M2-07); reaplican si las entradas reaparecen en la fuente nueva.
- `EL SISTEMA` guarda las credenciales del proveedor únicamente en el almacén seguro del hub;
  nunca las muestra en interfaz, registros, diagnóstico ni las envía a clientes.
- `SI` una lista M3U declara guía (`url-tvg`), `ENTONCES EL SISTEMA` la adopta como fuente
  EPG automáticamente, sin que la configuración manual previa la pise (la manual prevalece).

**Hecho cuando:**
- Alta, edición, prueba y corrección de la fuente ocurren sin reiniciar el hub.
- Los errores de conexión son distintos entre sí y cada uno sugiere una acción.
- Buscar la contraseña en registros, diagnóstico o exportaciones da 0 coincidencias.
- Un cambio de identidad no reemplaza el catálogo hasta que el administrador confirma.

### RF-M1-02 — Ciclo de sincronización

- `CUANDO` el hub arranca sin catálogo, `EL SISTEMA` ejecuta la sincronización inicial
  completa (categorías, películas, series, canales) con etapas y avance visibles en el panel.
- `CUANDO` transcurren más de 6 horas desde la última sincronización correcta, `EL SISTEMA`
  sincroniza automáticamente.
- `CUANDO` el administrador pulsa "Sincronizar ahora" en el panel, o el usuario de escritorio
  pulsa "Actualizar ahora", `EL SISTEMA` ejecuta una sincronización manual (si ya corre una,
  se informa y no se duplica).
- `MIENTRAS` sincroniza, `EL SISTEMA` sigue sirviendo el catálogo anterior a todos los
  clientes, sin cortes ni bloqueos.
- `CUANDO` una sincronización falla, `EL SISTEMA` conserva el último catálogo válido, lo
  mantiene sirviendo y reintenta una sola vez de forma automática.
- `SI` el reintento falla, `ENTONCES EL SISTEMA` registra la causa en el panel y espera la
  siguiente ventana o un disparo manual.
- `EL SISTEMA` no permite cancelar una sincronización en curso (ni desde clientes ni desde
  el panel): corre hasta terminar y sus estados son simples; el panel muestra su avance.

**Hecho cuando:**
- Con datos de más de 6 h al abrir, el hub sincroniza; con menos, no.
- Reproducir en cualquier cliente durante una sync no produce cortes atribuibles a ella.
- Dos peticiones de sync manual seguidas terminan en una sola ejecución.
- Un fallo de red no genera bucle de reintentos y deja el catálogo navegable.

### RF-M1-03 — Estado visible del catálogo y de la cuenta

- `EL SISTEMA` expone a todos los clientes: antigüedad del catálogo ("Actualizado hace X"),
  fecha de la última sincronización correcta, resultado del último intento y conteos por tipo.
- `EL SISTEMA` notifica el estado de la cuenta del proveedor (activa, vencida o a punto de
  vencer) en el panel y en el menú de perfil de los clientes, cuando la fuente lo permite
  detectar; el aviso crítico no se desactiva. El estado permanece visible en el menú de
  perfil también con la cuenta vencida.
- `CUANDO` la cuenta está vencida, `EL SISTEMA` permite navegar con el catálogo vigente y
  difiere el aviso crítico que interrumpe al momento de reproducir (la navegación no se
  bloquea).
- `CUANDO` el proveedor rechaza una operación por límite de conexiones, `EL SISTEMA` registra
  el rechazo y lo expone al cliente con causa y alternativas (cerrar otro stream, esperar,
  reintentar). El cliente detecta el rechazo de su propia reproducción (el stream no pasa
  por el hub, art. 4 de la constitución) y lo reporta al hub, que lo registra y lo expone a
  todos; el mecanismo de reporte se fija en M9/M10.
- `EL SISTEMA` trata los avisos críticos de cuenta como no desactivables; los demás avisos se
  agrupan sin repetirse en bucle.

**Hecho cuando:**
- Un cliente sin conexión muestra la antigüedad del último catálogo guardado.
- Un vencimiento reciente no bloquea la navegación, y reproducir explica el vencimiento.
- Varios rechazos seguidos por límite de conexiones producen un solo aviso con alternativas.

### RF-M1-04 — Novedades

- `CUANDO` concluye una sincronización con cambios, `EL SISTEMA` detecta títulos y episodios
  nuevos y los publica como novedades compartidas.
- `EL SISTEMA` no genera novedades en la primera sincronización de cada fuente: la inicial
  del hub y la primera tras un reemplazo de identidad confirmado; dentro de una fuente
  viva, cada sincronización con cambios sí genera novedades.
- `EL SISTEMA` mantiene la fila de novedades en una ventana fija de 7 días desde su
  detección, sin depender de que el usuario abra la app; al expirar, la fila desaparece.
- `EL SISTEMA` acumula dentro de la ventana las novedades de varias sincronizaciones
  consecutivas.
- `CUANDO` un cliente pide novedades, `EL SISTEMA` entrega el conjunto ya filtrado por las
  restricciones del perfil solicitante.
- `EL SISTEMA` no cuenta como novedad cambios de sinopsis, carátula o categoría.

**Hecho cuando:**
- Tras la primera sync no aparece nada como novedad; tras la segunda con altas, sí.
- Un perfil infantil no ve novedades adultas ni bloqueadas.
- Cambios solo de imagen o descripción no activan la fila de novedades.

### RF-M1-05 — Clasificación y correcciones de listas M3U

- `EL SISTEMA` clasifica automáticamente los ítems de una lista M3U en canales, películas y
  series por grupo, URL y extensión, y detecta contenido adulto por categoría o género.
- `CUANDO` el administrador corrige la clasificación de un ítem en el panel, `EL SISTEMA`
  aplica la corrección al catálogo del hub y la conserva tras cada resincronización.
- `EL SISTEMA` aplica las correcciones a todos los clientes sin acción adicional de su parte.

**Hecho cuando:**
- Un ítem mal clasificado cambia de tipo en el panel y lo ven todos los clientes al resincronizar.
- La corrección manual prevalece sobre la automática en cada sync.
- La marca de contenido adulto manual prevalece sobre la detección automática.

### RF-M1-06 — Fuente M3U por archivo

- `EL SISTEMA` referencia la ruta del archivo M3U en el disco del servidor.
- `SI` el archivo se mueve o borra, `ENTONCES EL SISTEMA` marca la fuente como no disponible,
  conserva el catálogo anterior y ofrece volver a localizar el archivo desde el panel.
- `SI` la URL M3U está bloqueada por el proveedor o muy mal formada, `ENTONCES EL SISTEMA` lo
  explica y conserva el catálogo anterior.
- `CUANDO` una lista es muy grande, `EL SISTEMA` la importa con progreso y, si excede el
  límite soportado, lo informa sin corromper nada.

**Hecho cuando:**
- Mover el archivo deja de actualizar el catálogo pero no lo borra ni rompe los clientes.
- Relocalizar el archivo restablece la sincronización sin perder datos de usuario.

### RF-M1-07 — Clientes ante el hub

- `EL SISTEMA` (cliente escritorio) ofrece "Actualizar ahora" que dispara al hub una sync
  manual y muestra el estado del intento.
- `EL SISTEMA` (clientes) muestra la antigüedad del catálogo y el estado de sincronización;
  Roku y Android no disponen de disparo de sync.
- `EL SISTEMA` (clientes) nunca guarda credenciales del proveedor y no gestiona la fuente.
- `CUANDO` el hub no responde, los clientes navegan con su caché (comportamiento definido en
  M9/M10; aquí solo aplica la regla de antigüedad visible).

**Hecho cuando:**
- "Actualizar ahora" en el escritorio produce una sync real en el hub y refleja su resultado.
- Ningún cliente muestra, pide ni almacena credenciales del proveedor.
- Un catálogo desactualizado queda señalado con su antigüedad en todas las plataformas.

---

## 5. Propuestas de valor añadido (aceptadas vs. descartadas)

| Propuesta | Decisión |
|---|---|
| Campos avanzados completos (4) en el panel | **Aceptada** |
| Correcciones de clasificación M3U solo en el panel | **Aceptada** |
| Sync manual desde panel y escritorio; no desde Roku/Android | **Aceptada** |
| Sync no cancelable desde clientes (corre en segundo plano sin molestar) | **Aceptada** (valor por defecto aplicado) |
| Heredar M3U por archivo con relocalización y `url-tvg` automático | **Aceptada** (herencia explícita) |
| Varias fuentes en el hub | **Descartada** para v1: una sola activa |
| Sincronización en push a los clientes (notificación de catálogo nuevo) | **Descartada** para v1: los clientes consultan al abrir y según su ciclo; push se evaluará a futuro |

---

## 6. Requisitos no funcionales

| ID | Criterio verificable |
|---|---|
| RNF-M1-01 | Sincronización completa en menos de 60 s a 50 Mbps sobre catálogo del orden de 150.000 ítems, sin interrumpir el servicio. |
| RNF-M1-02 | Toda petición al proveedor tiene tiempo de espera, cancelación interna y como máximo un reintento automático; ninguna bloquea el panel ni a los clientes. |
| RNF-M1-03 | Los registros y el diagnóstico del hub nunca contienen credenciales ni datos personales. |
| RNF-M1-04 | El estado de la fuente y de la cuenta se consulta sin coste perceptible para el cliente (respuesta en menos de 1 s en red local). |

---

## 7. Casos límite

| ID | Situación | Comportamiento esperado |
|---|---|---|
| E-M1-01 | El proveedor no responde en la sync periódica | Se conserva el catálogo, se registra en el panel y se reintenta una vez; sin bucle. |
| E-M1-02 | El panel devuelve HTML o formato inesperado | Se detecta, se informa en el panel y no se propaga; catálogo anterior vigente. |
| E-M1-03 | Credenciales incorrectas tras editar la fuente | Error específico en la prueba; el catálogo anterior se mantiene hasta conectar bien. |
| E-M1-04 | La cuenta vence durante la sesión | La reproducción en curso termina; las siguientes explican el vencimiento. |
| E-M1-05 | Catálogo entregado vacío por el proveedor | Se conserva el anterior y se registra la anomalía; no se interpreta como catálogo real vacío sin aviso. |
| E-M1-06 | Identificadores duplicados del proveedor | Excepción estrecha: solo cuando la entrega repite el mismo identificador exacto (misma entrada dos veces) se conserva el primero y se registra; las entradas distintas (mismo título con otro identificador u otro año) siempre se muestran (RF-M2-02); la navegación no se rompe. |
| E-M1-07 | Credenciales con caracteres especiales | La conexión y la reproducción funcionan; todo se codifica correctamente. |
| E-M1-08 | Servidor sin protocolo o con barra final | Se normaliza y la prueba de conexión funciona. |
| E-M1-09 | Dos "Actualizar ahora" casi simultáneos | Una sola ejecución; el segundo pedido se informa como ya en curso. |
| E-M1-10 | Lista M3U muy grande | Importación con progreso; si excede el límite, se informa sin corromper. |
| E-M1-11 | La fuente no tiene canales en vivo | TV queda en estado vacío explicativo; VOD funciona. |
| E-M1-12 | La fuente solo tiene TV en vivo | Películas y Series muestran estado vacío explicativo; TV funciona. |
| E-M1-13 | Rechazo por límite de conexiones durante la sync manual | Se registra, se informa y no afecta a los clientes ya servidos. |
| E-M1-14 | El reloj del servidor está desviado | La cadencia de 6 h se calcula con el reloj interno y no depende del proveedor. |
| E-M1-15 | Corrección de clasificación sobre un ítem que desaparece | La corrección queda dormida; si el ítem vuelve, reaplica. |
| E-M1-16 | Caída o reinicio del hub a mitad de sincronización | La sync queda marcada como interrumpida; el hub conserva y sigue sirviendo el último catálogo válido y, al arrancar, reinicia la sincronización desde el principio (proceso idempotente); nunca sirve un catálogo parcial. |

---

## 8. Fuera de alcance de este módulo

- Estructura y reglas del catálogo normalizado (M2).
- Guía EPG y su mapeo (M4; aquí solo entra el autodescubrimiento de `url-tvg`).
- Emparejamiento y seguridad de clientes (M9).
- Administración general del panel (M8).
- Comportamiento offline completo de los clientes (M10).
- Catch-up, varias fuentes, push de catálogo a clientes (descartados en §5).

---

## 9. Dudas abiertas

Ninguna. Las dudas del borrador quedaron cerradas en la revisión:

1. **Cancelación de sync**: sin cancelación en ninguna superficie; corre hasta terminar.
2. **Aviso de cuenta**: en el panel y en el menú de perfil de los clientes.
3. **Límite de tamaño de lista M3U**: se fija en la planificación técnica (Arquitecta); la
   spec exige importación con progreso y aviso al exceder, sin corromper nada.
4. **Enmienda por revisión de QA (2026-12-18)**: se precisó el aviso de cuenta vencida (el
   estado sigue visible en el menú de perfil; el aviso que interrumpe se difiere a la
   reproducción, RF-M1-03), se asignó la detección de rechazos por límite de conexiones al
   cliente con reporte al hub (RF-M1-03; mecanismo en M9/M10) y se añadió el caso límite de
   hub caído a mitad de sincronización (E-M1-16). Pendientes de decisión del dueño: el
   destino de los datos personales tras un reemplazo de identidad y qué cuenta como
   "primera sincronización" (RF-M1-01/RF-M1-04), y el alcance de E-M1-06 ante
   identificadores duplicados.
5. **Decisión del dueño (2026-12-18)**: al confirmar el reemplazo de la fuente por cambio
   de identidad, los datos de usuario atados al catálogo anterior se conservan dormidos y
   reaplican si las entradas reaparecen (RF-M1-01; patrón de RF-M2-07); "primera
   sincronización" sin novedades es la primera de cada fuente, la inicial del hub y la
   primera tras un reemplazo (RF-M1-04); y E-M1-06 queda como excepción estrecha al repetir
   el mismo identificador exacto, mostrándose siempre las entradas distintas. Cierra los
   pendientes del punto 4.

---

## 10. Resumen de decisiones del módulo

| Tema | Decisión |
|---|---|
| Fuente | Una sola; credenciales solo en el hub |
| Ciclo | Automática cada 6 h + manual (panel y escritorio); sin cancelación en ninguna superficie |
| Fallo | Retención del último catálogo válido; un reintento automático |
| Campos avanzados | Agente de usuario, referente, timeout y límite de conexiones |
| M3U archivo | Ruta referenciada; relocalización si falta; `url-tvg` automático, manual por encima |
| Correcciones M3U | Solo en el panel; persisten y aplican a todos |
| Novedades | Hub las detecta y comparte; ventana fija de 7 días acumulada; filtradas por perfil; nada en la primera sync de cada fuente |
| Estado | Antigüedad visible en todos los clientes; cuenta del proveedor en el panel |
| Disparo | Panel y escritorio; Roku/Android solo lectura |
