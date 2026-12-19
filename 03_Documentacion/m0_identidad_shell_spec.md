# MeXtream Visor — Módulo M0: Identidad y shell

| Campo | Valor |
|---|---|
| Producto | MeXtream Visor (antes ViuStream Pro; nuevo repositorio, monorepo de documentación separada) |
| Documento | Especificación del módulo M0 |
| Versión | 0.1 |
| Estado | APROBADO |
| Plataformas | Hub (panel), Windows, Roku, Android (teléfono y tablet) |
| Herencia | Reglas del MVP de ViuStream tomadas como punto de partida, orientativas, no norma |
| Fuente de contexto | `analisis_funcional_windows_roku_hub.md`, auditorías de arquitectura y QA, `hub_v1_spec.md` |

---

## 1. Contexto y objetivo

M0 fija la cara del producto: identidad visual renovada, idioma, shell de navegación por
plataforma y arranque. Es el módulo que todas las demás specs citan: lo que aquí se decide
(español único, oscuro único, 5 pestañas, Inicio aligerado) condiciona M3 (perfiles), M5 (VOD)
y M7 (descubrimiento).

Objetivo: un shell reconocible, calmado y rápido, con la identidad nueva del producto, en el
que el contenido manda y el ruido visual de la versión anterior se reduce de forma explícita.

---

## 2. Actores y roles

| Actor | Alcance en este módulo |
|---|---|
| Usuario adulto | Navega el shell, cambia de perfil, busca, ajusta apariencia local |
| Perfil infantil | Mismo shell con contenido filtrado; no abre ajustes ni perfiles |
| Administrador del hub | Usa el panel web con la misma identidad visual |
| Equipo de diseño | Redacta la guía visual nueva a partir de los principios de esta spec |

---

## 3. Historias de usuario

- **HU-M0-01**: Como usuario, quiero un shell oscuro y cinematográfico en todas las plataformas
  para que el contenido sea el protagonista y la app se sienta de sala.
- **HU-M0-02**: Como usuario, quiero un Inicio calmado con solo lo personal esencial y filas
  de sagas y géneros, para navegar sin sentir una pared de filas.
- **HU-M0-03**: Como usuario, quiero una pestaña "Mi espacio" para encontrar todo lo mío
  (continuar, favoritos, ver después, recomendaciones) en un solo lugar.
- **HU-M0-04**: Como usuario de Windows, quiero arrancar la app con progreso real visible y
  llegar a un shell completo, para saber que la app está lista antes de usarla.
- **HU-M0-05**: Como usuario de Android, quiero navegar las mismas secciones con la barra
  inferior táctil para usar la app con una mano.
- **HU-M0-06**: Como usuario de Roku, quiero movernos por secciones simples con el mando para
  ver TV y catálogo sin complicaciones.

---

## 4. Requisitos funcionales (agrupados por núcleo)

### RF-M0-01 — Identidad visual renovada (todas las plataformas)

**Cubre:** dirección visual nueva del producto, tema único, movimiento y estados de carga.

- `EL SISTEMA` presenta identidad visual exclusivamente oscura, cinematográfica y renovada
  respecto de ViuStream Pro: fondos profundos, carátulas y fondos protagonistas, acento de
  color propio de la marca MeXtream Visor.
- `EL SISTEMA` no ofrece tema claro en la v1.
- `MIENTRAS` cargan filas, fichas o imágenes, `EL SISTEMA` muestra esqueletos legibles, nunca
  huecos ni contenido brincando.
- `CUANDO` el usuario o el sistema activan "reducir movimiento", `EL SISTEMA` elimina las
  animaciones no esenciales.
- `EL SISTEMA` anima transiciones y foco con un presupuesto de fluidez y las simplifica cuando
  la plataforma no rinde.
- Los detalles de la guía visual (paleta, tipografía, iconografía, logo) se desarrollan en la
  documentación de diseño; esta spec fija solo principios verificables.

**Hecho cuando:**
- En las 4 plataformas no existe un solo tema claro activable.
- La marca nueva aparece en ventana principal, splash, panel web e instaladores.
- Con "reducir movimiento" activo, no hay carruseles animados ni transiciones no esenciales.
- Cada pantalla de carga muestra esqueletos y ningún estado vacío queda sin explicación.

### RF-M0-02 — Idioma y formatos (todas las plataformas)

- `EL SISTEMA` presenta toda su interfaz únicamente en español, sin selector de idioma.
- `EL SISTEMA` muestra fechas, horas y números según la región del dispositivo.
- `EL SISTEMA` muestra el contenido del proveedor en su idioma original, sin traducirlo.

**Hecho cuando:**
- No existe ninguna cadena de interfaz en otro idioma ni opción de idioma en ajustes.
- Un dispositivo en región distinta muestra fechas y horas en su formato local.

### RF-M0-03 — Shell de Windows: 5 pestañas fijas

- `EL SISTEMA` organiza la app en 5 pestañas fijas y en este orden: Inicio, Películas, Series,
  TV en vivo, Mi espacio.
- `EL SISTEMA` muestra en la barra superior el buscador global y el menú de perfil.
- `EL SISTEMA` mantiene el cambio de pestaña sin detener la navegación previa (pilas
  independientes por pestaña), tal como hoy.
- `MIENTRAS` se reproduce en TV en vivo, `EL SISTEMA` detiene el audio al cambiar de pestaña
  (sin mini reproductor persistente).
- `EL SISTEMA` mantiene ventana mínima de 960×600, tamaño/posición recordados y una única
  instancia de la app.

**Hecho cuando:**
- Las 5 pestañas existen en ese orden y ninguna cambia de nombre según el perfil.
- El buscador abre con el atajo global desde cualquier pestaña.
- Cambiar de pestaña durante TV detiene el audio de inmediato.
- Con la ventana en el mínimo, la navegación y los controles siguen accesibles.

### RF-M0-04 — Inicio aligerado

**Cubre:** la limpieza visual del Inicio estilo Netflix; lo personal migró a Mi espacio.

- `EL SISTEMA` muestra en Inicio, en orden fijo: hero, Continuar viendo (si hay), Novedades
  (mientras existan novedades vigentes: ventana fija de 7 días desde su detección,
  acumuladas entre sincronizaciones, RF-M1-04), la fila "Qué ver" de recomendación y las
  filas de sagas y géneros.
- `EL SISTEMA` NO muestra en Inicio: Favoritos, "Ver después", "Me gusta", "Mejor valoradas"
  ni "Recomendaciones" de semillas (viven en Mi espacio).
- `EL SISTEMA` muestra por defecto 2 filas de sagas y 3 de géneros, con orden configurable;
  cada tipo admite de 0 a 8 filas (0 elimina la fila).
- `CUANDO` una fila no tiene contenido para el perfil, `EL SISTEMA` la omite sin dejar hueco.
- Los géneros provienen de la taxonomía normalizada; nunca de categorías basura del proveedor.

**Hecho cuando:**
- Inicio sin actividad previa del perfil muestra: hero, fila "Qué ver" y las filas de sagas y
  géneros; sin Continuar viendo ni Novedades si no corresponden.
- El conjunto configurable de filas de sagas y géneros se restaura y persiste por perfil.
- Ningún título bloqueado por el perfil aparece en ninguna fila, incluido el hero.

### RF-M0-05 — Hero redefinido (Inicio, Películas y Series)

- `EL SISTEMA` muestra el hero en Inicio, Películas, Series y Mi espacio; TV en vivo no
  tiene hero.
- `EL SISTEMA` llena el hero de Inicio con las **novedades vigentes** (lo recién añadido) y
  la selección de la fila "Qué ver"; los heroes de Películas y Series usan lo recién
  añadido y la selección "Qué ver" de su tipo; todos excluyen lo visto, lo bloqueado y
  Continuar viendo.
- `EL SISTEMA` llena el hero de Mi espacio con las **Recomendaciones** del perfil (semillas
  de "Me gusta" y Favoritos); sin señales suficientes (menos de 5 elegibles), ese hero no
  existe y el contenido empieza en las filas.
- `EL SISTEMA` rota automáticamente cada 9 segundos, pausa al interactuar y permite navegación
  manual.
- `EL SISTEMA` usa imágenes estáticas en el hero, sin reproducir video ni consumir conexiones.
- `SI` hay menos de 5 títulos elegibles para el hero, `ENTONCES EL SISTEMA` muestra los
  disponibles y, con ninguno, lo sustituye por la fila superior.

**Hecho cuando:**
- El hero de Películas no muestra series ni canales, y viceversa.
- El hero de Mi espacio solo aparece con señales de gusto; sin ellas no hay hueco.
- La selección del hero cambia con la fila "Qué ver" (no por arranque) y respeta el perfil.
- Con catálogo recién sincronizado, lo nuevo aparece en el hero sin reiniciar la app.

### RF-M0-06 — Mi espacio

- `EL SISTEMA` ofrece una pestaña "Mi espacio" con, en orden: Continuar viendo,
  "Ver después", Recomendaciones y Favoritos. ("Me gusta" no va aquí: es una señal de
  gusto sin lista propia, aclarado en M5.)
- `EL SISTEMA` muestra cada bloque como fila con "Ver todo" que abre el conjunto completo con
  filtros y orden.
- `CUANDO` un bloque queda vacío, `EL SISTEMA` lo omite y, si la pestaña entera queda vacía,
  explica cómo llenarla (agregar favoritos).
- `EL SISTEMA` aplica las restricciones del perfil (infantil, adulto oculto) a todo el espacio.

**Hecho cuando:**
- Quitar un título de favoritos lo retira de la fila al instante en el dispositivo donde se
  hizo, sin recargar la pestaña; los demás clientes lo ven al resincronizar sus datos (M4).
- Un perfil infantil no ve nunca contenido adulto ni de terror/erótico bloqueado, y su
  Mi espacio se llena con su propio historial de gustos.
- "Ver todo" de Continuar viendo muestra las series con su episodio pendiente, no títulos sueltos.

### RF-M0-07 — Shell de Android (teléfono y tablet)

- `EL SISTEMA` navega con barra inferior fija de 5 destinos, idénticos a las pestañas de
  Windows, con buscador y menú de perfil en la barra superior.
- `EL SISTEMA` funciona en orientación vertical y horizontal y respeta las pausas e
  interrupciones del sistema (llamada, cambio de app) conservando la posición de reproducción.
- `MIENTRAS` la app está en segundo plano, `EL SISTEMA` no consume red ni reproduce.

**Hecho cuando:**
- Las 5 secciones son alcanzables con el pulgar y el destino activo queda marcado.
- Girar el dispositivo no pierde la posición ni el estado de la pantalla.
- Volver tras una interrupción reanuda donde estaba, con aviso si la reproducción se cortó.

### RF-M0-08 — Shell de Roku

- `EL SISTEMA` se organiza en secciones simples navegables con el mando, con foco siempre
  visible y orden lógico de recorrido.
- `EL SISTEMA` mantiene textos y controles legibles a distancia de visionado.
- `EL SISTEMA` expone las mismas 5 secciones del producto (Inicio, TV en vivo, Películas,
  Series y Mi espacio) adaptadas a la profundidad de navegación que la plataforma tolera; el
  detalle por plataforma se fija en la spec `roku_v1` (pendiente de redacción; la app de
  reconocimiento Roku es su insumo previo).
- `EL SISTEMA` (Roku) compone su Inicio igual que las demás plataformas: filas de sagas,
  géneros rotando y la selección diaria, manteniendo la ligereza definida en M0.

**Hecho cuando:**
- Todas las acciones principales se completan solo con flechas y OK, sin ratón ni teclado.
- El foco nunca desaparece ni queda sobre un elemento no accionable.
- La primera pantalla tras emparejar explica qué puede hacerse desde ahí.

### RF-M0-09 — Arranque de Windows con contrato de carga completa

- `MIENTRAS` la app arranca, `EL SISTEMA` muestra splash con progreso real por etapas.
- `EL SISTEMA` retira el splash solo cuando el shell está completo y navegable (contrato
  heredado; objetivo de referencia ~5 s con catálogo guardado, no un objetivo nuevo más
  agresivo).
- `CUANDO` el arranque falla a mitad de carga, `EL SISTEMA` informa la causa con acción
  posible en lugar de abrir la app a medias.
- `EL SISTEMA` no permite una segunda instancia mientras la primera corre.

**Hecho cuando:**
- El splash muestra etapas reales, no un temporizador.
- Con catálogo guardado, el shell completo aparece con todos los datos ya listos.
- Un fallo de base o de disco se explica en el splash con causa y acción.

### RF-M0-10 — Accesibilidad transversal

- `EL SISTEMA` permite completar toda la app de Windows con teclado, con foco visible y orden
  lógico de recorrido.
- `EL SISTEMA` cumple contraste AA y no comunica estados solo con color.
- `EL SISTEMA` respeta "reducir movimiento" propio y del sistema (RF-M0-01).
- En Android y Roku, el tamaño tipográfico y los objetivos táctiles cumplen los mínimos de
  plataforma.

**Hecho cuando:**
- Se llega a cualquier acción principal sin ratón en Windows.
- Un revisor de contraste no reporta incumplimientos AA en las pantallas principales.
- Las pantallas de las 4 plataformas pasan la misma lista de verificación de accesibilidad.

### RF-M0-11 — Shell funcional desde el primer plan

- `EL SISTEMA` (cada plataforma) incluye, como parte del primer plan de implementación de la
  plataforma, un shell navegable con catálogo de prueba: datos ficticios incluidos en el
  proyecto, sin depender del Hub ni del proveedor.
- `EL SISTEMA` marca los datos de prueba como claramente ficticios y los sustituye por datos
  reales al integrar M1/M2, sin cambiar la estructura de la interfaz.
- `EL SISTEMA` permite así revisar y vigilar la interfaz de cada plataforma desde los
  primeros avances, antes de que exista el ecosistema completo.

**Hecho cuando:**
- Cada plataforma muestra un shell navegable completo con datos de prueba antes de que el
  Hub sirva catálogo real.
- Ningún dato de prueba llega a un entorno con datos reales ni se confunde con él.

---

## 5. Propuestas de valor añadido (aceptadas vs. descartadas)

| Propuesta | Decisión |
|---|---|
| Inicio aligerado estilo Netflix (solo Continuar viendo + diario + sagas/géneros) | **Aceptada** (motiva este módulo) |
| Pestaña nueva "Mi espacio" con lo mío concentrado | **Aceptada** |
| Hero redefinido: recién añadido + selección diaria con sesgo | **Aceptada** |
| 2 filas de sagas + 3 de géneros por defecto, configurable 0–8 | **Aceptada** |
| Idioma solo español (adiós capa es/en) | **Aceptada** |
| Identidad visual renovada, solo tema oscuro | **Aceptada** |
| Contrato de arranque mantenido (~5 s, shell completo antes del splash fuera) | **Aceptada** |
| Android TV en la primera ola | **Descartada**: solo teléfono y tablet; TV después |
| Mantener "Mejor valoradas" y "Recomendaciones de semillas" en Inicio | **Descartada**: migran a Mi espacio y fichas |

---

## 6. Requisitos no funcionales

| ID | Criterio verificable |
|---|---|
| RNF-M0-01 | Arranque de Windows: shell completo y navegable antes de retirar el splash (criterio de aceptación); la referencia ~5 s con catálogo guardado es orientativa, no criterio de aceptación; sin pantallas a medio cargar. |
| RNF-M0-02 | Fluidez: transiciones y foco sin bloqueo de interacción; degradación automática si la plataforma no sostiene el presupuesto. |
| RNF-M0-03 | Contraste AA y objetivos táctiles mínimos de plataforma en todas las pantallas. |
| RNF-M0-04 | Consistencia de identidad: las 4 plataformas comparten tokens visuales; ninguna define su propia paleta. |
| RNF-M0-05 | El shell responde a navegación inmediatamente, incluso con la carga de filas en curso (carga progresiva interna permitida). |

---

## 7. Casos límite

| ID | Situación | Comportamiento esperado |
|---|---|---|
| E-M0-01 | Catálogo vacío (sin fuente o sin sync) | Inicio explica el estado con acción de configurar; sin filas vacías ni hero roto. |
| E-M0-02 | Sin novedades tras una sync | La fila Novedades desaparece en Inicio y en las pestañas. |
| E-M0-03 | Sin señales de gusto (nada favorito, nada "me gusta") | La fila "Qué ver" y el hero son selección aleatoria del catálogo, filtrada por perfil. |
| E-M0-04 | Perfil infantil | Ningún contenido bloqueado en hero, filas, Mi espacio ni búsqueda; el shell es idéntico. |
| E-M0-05 | Título sin carátula o sin fondo | Respaldo legible (iniciales, color); sin huecos ni imágenes rotas. |
| E-M0-06 | "Reducir movimiento" activo | Sin rotación automática del hero ni animaciones no esenciales; navegación manual intacta. |
| E-M0-07 | Ventana al mínimo (Windows) | Navegación, buscador y controles accesibles; sin elementos recortados. |
| E-M0-08 | Segundo intento de abrir la app | Se enfoca la instancia existente; no se duplica el proceso. |
| E-M0-09 | Pantalla interrumpida (Android: llamada/cambio de app) | Estado conservado; reproducción se pausa y avisa al volver. |
| E-M0-10 | Pantalla de Roku con pocos elementos | Navegación con mando sigue siendo ordenada y el foco visible. |
| E-M0-11 | Filas de sagas/géneros en 0 | Inicio se compone solo de hero, Continuar viendo, Novedades y fila "Qué ver". |
| E-M0-12 | Cambio de perfil | El shell se re-renderiza con las filas y restricciones del perfil; sin datos cruzados. |

---

## 8. Fuera de alcance de este módulo

- Contenido y lógica de las filas de descubrimiento profunda (M7), catálogo (M2), TV (M4),
  búsqueda (M6), reproducción (M5), perfiles (M3) y emparejamiento (M9).
- Pantallas y flujos del panel web del hub (M8), salvo compartir identidad visual.
- Guía visual detallada, logo, paleta y tipografía (documentación de diseño; esta spec fija
  principios y criterios verificables).
- Instaladores, iconos de paquetes y distribución (M12).
- Android TV, tema claro y selector de idioma (descartados para la v1).

---

## 9. Dudas abiertas

Ninguna. Las dudas del borrador quedaron cerradas en la revisión:

1. **Orden de Mi espacio**: Continuar viendo, Ver después, Recomendaciones y Favoritos;
   "Me gusta" no va en la lista (es señal de gusto sin fila propia; ver la duda 4).
2. **Inicio en Roku**: igual al resto de plataformas, con filas de sagas, géneros y
   selección diaria (RF-M0-08).
3. **Detalles de identidad visual** (paleta, acento, logo): se definen con la Arquitecta
   durante la planificación; esta spec los cubre como principios en RF-M0-01.
4. **Enmienda por revisión de M5**: "Me gusta" retirado de las filas de Mi espacio por ser
   señal de gusto (no playlist, sin fila propia); corregido en HU-M0-03, RF-M0-06 y el
   resumen de este módulo.
5. **Enmienda por revisión de M3**: el acento de color no es una paleta fija de marca: es el
   color elegido del perfil, que viaja con él y pinta los toques del tema en cada
   dispositivo (detalles en M3, RF-M3-01). La paleta es predefinida: 9 colores más "Por
   defecto" (neutro, círculo gris); sin selector de color libre.
6. **Enmienda por revisión de M7**: la fila diaria de Inicio se renombra **"Qué ver"**;
   el resto de su definición no cambia.
7. **Enmienda por revisión de M7 (hero)**: el hero de Inicio se alimenta de novedades y
   "Qué ver"; Mi espacio estrena hero propio alimentado por Recomendaciones, que solo
   existe con señales de gusto (RF-M0-05).
8. **Enmienda por revisión de QA (2026-12-18)**: se precisó la fila de Novedades (ventana
   fija de 7 días acumulada entre sincronizaciones, RF-M0-04), el orden de Mi espacio sin
   "Me gusta" (duda 1), las 5 secciones de Roku y la referencia a `roku_v1` como spec
   pendiente (RF-M0-08), el carácter orientativo de los ~5 s (RNF-M0-01) y la latencia de
   propagación de cambios personales (RF-M0-06: al instante en el dispositivo de origen;
   los demás clientes la ven al resincronizar sus datos).

---

## 10. Resumen de decisiones del módulo

| Tema | Decisión |
|---|---|
| Nombre | MeXtream Visor (exacto, con esa capitalización) |
| Idioma | Solo español; contenido del proveedor en su idioma original |
| Tema | Solo oscuro; identidad renovada |
| Shell Windows | 5 pestañas: Inicio, Películas, Series, TV en vivo, Mi espacio |
| Inicio | Hero + Continuar viendo + Novedades (si hay) + fila "Qué ver" + 2 sagas + 3 géneros (defecto, 0–8 configurable) |
| Lo personal | Favoritos, Ver después, Recomendaciones: solo en Mi espacio |
| Me gusta | Señal de gusto para recomendaciones, no playlist y sin fila en Mi espacio (aclaración de la revisión de M5) |
| Hero | Inicio: novedades + Qué ver; Películas/Series: recién añadido + Qué ver de su tipo; Mi espacio: Recomendaciones (solo con señales); TV sin hero |
| Fila "Qué ver" | Cambia por día, sesgada a gustos si existen señales; sin señales, aleatoria filtrada |
| Arranque | Contrato heredado: shell completo antes de retirar splash (~5 s referencia) |
| Accesibilidad | Paquete completo heredado: teclado, AA, foco, reducir movimiento |
| Android | Teléfono y tablet; barra inferior de 5 destinos; TV descartada por ahora |
| Roku | Secciones simples con mando; Inicio igual al resto (sagas, géneros, selección diaria) |
| Primer plan | Cada plataforma arranca con shell navegable y datos de prueba (RF-M0-11) |
