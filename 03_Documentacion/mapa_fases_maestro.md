# Mapa maestro de fases - MeXtream Visor

| Campo | Valor |
|---|---|
| Documento | Mapa maestro de fases (paso 1 de planificación) |
| Identificador activo | `M0` |
| Estado | Mapa aprobado por el dueño; HW-F00 añadida por corrección del servidor Ubuntu (pendiente aprobación humana de esa fase) |
| Base | Constitución APROBADA (10 artículos; arts. 4 y 10 enmendados el 2026-12-18) y specs M0 a M12 APROBADAS, validadas por QA |
| Vocabulario | Módulo = unidad de especificación (`M0` a `M12`). Fase = etapa de implementación que la Arquitecta agrupa en su plan y tareas; puede cubrir uno o varios módulos, o partes de ellos. Las versiones por plataforma avanzan por fases y este mapa maestro registra por fase los módulos y RF incluidos |

## 1. Reglas de lectura y compuerta

1. **Este mapa va antes que cualquier arquitectura detallada.** Cuando el dueño lo apruebe, cada fase generará su propio `<id>_plan.md` y `<id>_task.md`. Nada de eso se genera en esta tarea.
2. **Micro-fases:** cada fase es un corte vertical corto y controlable (100 % código IA). Ningún módulo grande entra entero en una sola fase: M0, M1, M2, M4, M5, M6, M7, M8, M10, M11 y M12 se dividen en entregas pequeñas.
3. **Cierre verificable:** cada fase termina con un resultado ejecutable y con pruebas manuales verificables en la plataforma correspondiente. Una fase no se da por cerrada con solo código compilado.
4. **Contrato antes que código:** el plan de cada fase congela contratos de API y esquema de base de datos antes de programar. El `task` de esa fase separa las tareas `[ ]` estrictamente entre Backend y Frontend, fija los comandos exactos de instalación, compilación, pruebas y lint de su plataforma (regla de la sección 9 de `AGENTS.md`) y cierra con un checklist de verificación manual para el usuario.
5. **Puente técnico en cada kickoff:** antes de diseñar cada fase se lee `03_Documentacion/puente_tecnico.md`; solo se porta lo listado en su sección 1; toda pieza portada lleva la cita `Ported from ViuStream Pro: <ruta>` en el código y en la tarea. Las 274 sagas canónicas de M2 son una portación y esa cita es obligatoria.
6. **Compuerta humana:** los merges a `main`, la publicación y el despliegue siguen exigiendo aprobación explícita. Este mapa no aprueba ningún plan por sí solo.

## 2. Líneas de trabajo

| Línea | Plataformas | Documentos por fase | Ramas |
|---|---|---|---|
| Principal | Hub (`01_mextream_hub`) + Windows (`01_mextream_windows`), acoplados en la misma fase | `faseN_hub_win_plan.md` y `faseN_hub_win_task.md` en `03_Documentacion/linea_principal/` | `dev/winhub` (Windows y Hub juntos); mergea a `main` |
| Independiente Roku | Roku (`01_mextream_roku`) | `faseN_roku_plan.md` y `faseN_roku_task.md` en `03_Documentacion/` | Rama propia de Roku; nunca mergea a `main` |
| Independiente Android | Android (`01_mextream_android`) | `faseN_android_plan.md` y `faseN_android_task.md` en `03_Documentacion/` | Rama propia de Android; nunca mergea a `main` |

Roku y Android avanzan a ritmos distintos, pero mantienen la misma secuencia funcional que la línea principal y consumen los contratos que el Hub congela en cada corte equivalente. Los números de fase de cada línea son correlativos e independientes; la equivalencia funcional es la que manda, no el número.

## 3. Línea Principal: Hub + Windows

Secuencia: preparación del servidor Ubuntu (HW-F00), cimientos y shell, fuente y sync, catálogo, perfiles y emparejamiento, navegación, reproducción, TV, búsqueda y descubrimiento, panel, caché y respaldo, remux, entrega. El Hub corre en Ubuntu Server 24; Windows 11 es solo el cliente.

| Fase | Alcance y RF que cubre | Resultado ejecutable al cierre | Pruebas manuales verificables |
|---|---|---|---|
| HW-F00 Servidor Ubuntu | Preparación del servidor Ubuntu Server 24 antes de cualquier app: sistema y NTP, usuario de servicio, carpetas, PostgreSQL solo en loopback (rol y base), UFW solo LAN, 5081 reservado, certificado HTTPS de la LAN y unidad systemd instalada pero deshabilitada. Sin RF de producto; habilita RF-M12-02, RF-M9-03 y RF-M10-01 | Servidor verificado sin Hub desplegado: PostgreSQL listo, firewall y certificado en su sitio, salud comprobada por SSH | `03-verify.sh` en verde; desde Windows 11 solo se ve SSH abierto en la LAN y el 5432 no es alcanzable; reiniciar el servidor y repetir la verificación |
| HW-F01 Cimientos | Núcleo sin UI (constitución art. 3), proyecto Hub en Ubuntu Server 24 con PostgreSQL y proyecto cliente Windows 11 WPF + MVVM vacíos. Identidad y formatos base: RF-M0-01, RF-M0-02 | Hub arranca en Ubuntu como servicio systemd y responde en la red local; Windows abre una ventana vacía en español y tema oscuro | Abrir Windows 11: ventana oscura sin textos en otro idioma. Desde otro equipo de la casa, comprobar que el Hub Ubuntu responde. Reiniciar servidor y cliente y repetir |
| HW-F02 Shell Windows y arranque | Las 5 pestañas, splash por etapas con datos locales de prueba, accesibilidad base: RF-M0-03, RF-M0-09, RF-M0-10, RF-M0-11 | Windows navegable por las 5 pestañas (Inicio, Películas, Series, TV en vivo, Espacio personal) con arranque completo antes de retirar el splash | Arrancar con catálogo local de prueba: el splash muestra etapas reales y el shell llega completo. Recorrer toda la app solo con teclado. Cambiar de pestaña durante una TV de prueba y confirmar que el audio se detiene |
| HW-F03 Fuente y primera sync | Gestión de la fuente en el panel mínimo del Hub, ciclo de sincronización y estado visible: RF-M1-01, RF-M1-02, RF-M1-03. Puente: clientes Xtream/M3U, ciclo de sync y reglas de fuentes, sección 1 | El Hub guarda la fuente solo en el servidor, sincroniza contra el proveedor y Windows muestra el estado del catálogo | Configurar la fuente en el Hub. Lanzar la sync y ver el estado avanzar. Confirmar que Windows nunca pide credenciales del proveedor |
| HW-F04 Fuentes M3U y novedades | Novedades tras sync con cambios, clasificación y correcciones de listas M3U, fuente M3U por archivo y comportamiento de clientes ante el Hub: RF-M1-04, RF-M1-05, RF-M1-06, RF-M1-07 | Segunda fuente por archivo operativo; las novedades de la última sync aparecen como dato disponible para Inicio | Añadir una fuente M3U por archivo y sincronizar. Comprobar la fila de novedades con la sync con cambios y su ausencia tras una sync sin cambios |
| HW-F05 Normalización del catálogo | Normalización título, año, calidad y contenedor; catálogo sin desduplicación; categorías del proveedor como eje secundario; etiquetado de contenido adulto: RF-M2-01, RF-M2-02, RF-M2-05, RF-M2-08. Puente: TitleCleaner, normalizadores y GenreHygiene, sección 1 | El Hub sirve el catálogo ya limpio una sola vez; Windows solo lo presenta | Revisar títulos con ruido, años y calidades en Windows. Confirmar que el género mostrado nunca es la categoría basura del proveedor |
| HW-F06 Sagas y compatibilidad | Sagas canónicas congeladas con el matcher portado (274 entradas, cita obligatoria), marcas de compatibilidad por plataforma y títulos retirados: RF-M2-04, RF-M2-03, RF-M2-07 | Las sagas agrupan títulos en el Hub y cada título declara si es reproducible en cada plataforma | Abrir una saga conocida y comprobar su grupo. Buscar un título marcado no compatible para Roku y ver la marca |
| HW-F07 Perfiles y PIN | Perfiles compartidos, PIN parental de la casa, reglas del perfil infantil, ocultación global de adulto y datos personales por perfil: RF-M3-01 a RF-M3-05 | Perfiles creados en el Hub y aplicados en Windows; el PIN se guarda solo como hash | Crear un perfil infantil y uno adulto. Verificar que el infantil no ve contenido bloqueado en ninguna fila y que el PIN incorrecto bloquea según la spec |
| HW-F08 Emparejamiento y red local | Emparejamiento por código de un solo uso, alcance del acceso, red local estricta y revocación con su ciclo de vida: RF-M9-01, RF-M9-02, RF-M9-03, RF-M9-04 | Windows se empareja con código de un solo uso y el Hub revoca al instante | Emparejar Windows con el código. Revocar el dispositivo en el Hub y confirmar que pierde el servicio al instante conservando su última vista cacheada |
| HW-F09 Inicio, hero y Mi espacio | Inicio aligerado, hero rotativo y pestaña Mi espacio con datos del perfil: RF-M0-04, RF-M0-05, RF-M0-06 | Inicio muestra solo hero, continuar, novedades si hay, fila diaria y filas de sagas y géneros; lo personal vive en Mi espacio | Entrar con un perfil sin actividad: no aparecen filas personales en Inicio. Marcar un favorito y comprobar que aparece al instante en Mi espacio |
| HW-F10 Fichas y colecciones | Ficha de película y de serie; colecciones y etiquetas personales del usuario: RF-M5-01, RF-M2-06 | Ficha completa de películas y series con acciones de favorito, me gusta y ver después | Abrir una película y una serie. Añadir y quitar un título de Favoritos y de Ver después desde la ficha |
| HW-F11 Reproducción directa | Reproductor Windows con libmpv y resolución de URLs con errores explicados: RF-M5-04, RF-M5-05. Puente: envoltorio libmpv y políticas de reproducción, sección 1 | Una película y una serie se reproducen en directo desde el proveedor al cliente, sin pasar por el Hub | Reproducir un título compatible. Cambiar pistas de audio y subtítulos. Simular un fallo de URL y leer el mensaje con causa y acción |
| HW-F12 Progreso y siguiente episodio | Continuar viendo, progreso con reanudación exacta y salto automático al siguiente episodio con su ajuste único: RF-M5-02, RF-M5-03, RF-M5-06 | El progreso se comparte por perfil y la serie continúa sola si el ajuste está activo | Reproducir mitad de un episodio, salir y reanudar al segundo exacto. Activar el ajuste y comprobar los 10 segundos de cuenta atrás al terminar un episodio |
| HW-F13 Guía EPG en el Hub | Guía servida por el Hub, ahora y siguiente por canal y mapeo manual solo en el panel: RF-M4-04, RF-M4-03, RF-M4-05. Puente: descubrimiento de guías, parser XMLTV y ranking EPG, sección 1 | El Hub genera y sirve la guía de hoy y mañana para todos los clientes | Abrir la guía de un canal y contrastar el programa actual con el real. Corregir un mapeo en el panel y ver el cambio reflejado |
| HW-F14 TV en vivo en Windows | Pantalla de TV, reproducción de canal en vivo y favoritos e historial de canales: RF-M4-01, RF-M4-02, RF-M4-06 | TV en vivo navegable con guía, favoritos e historial por perfil | Cambiar de canal con la guía visible. Marcar un canal favorito y confirmer su historial al volver |
| HW-F15 Búsqueda central | Buscador global con selector de tipos, criterios insensibles a acentos, búsqueda servida por el Hub y filtros por plataforma: RF-M6-01, RF-M6-02, RF-M6-03, RF-M6-04 | La búsqueda responde desde el Hub filtrada por perfil y por plataforma | Buscar un título sin acentos y con acentos y obtener el mismo resultado. Abrir la búsqueda con el atajo global desde cualquier pestaña |
| HW-F16 Inicio editorial | Composición editorial de Inicio, rotación de filas de sagas y géneros y novedades como fila: RF-M7-01, RF-M7-03, RF-M7-04 | Inicio compone hero, fila diaria y filas rotativas de saga y género según la configuración del perfil | Cambiar la configuración de filas (0 a 8) y comprobar que Inicio se recompone sin huecos |
| HW-F17 Qué ver y similares | Selección diaria con sesgo a gustos y títulos similares en la ficha: RF-M7-02, RF-M7-05 | La ficha ofrece similares calculados en el Hub y la selección diaria cambia por día | Abrir dos fichas distintas y contrastar sus similares. Sin señales de gusto, comprobar que la selección diaria sigue siendo del catálogo filtrado por perfil |
| HW-F18 Panel del Hub | Panel web protegido, secciones de administración y catálogo y sagas administrables desde el panel: RF-M8-01, RF-M8-02, RF-M8-04. Sesión según RF-M8-01 (mientras vive la sesión del navegador) | El panel administra fuente, catálogo y sagas solo dentro de la red local | Entrar al panel desde la red local y definir el primer acceso. Intentar entrar desde fuera de la red y comprobar que no responde |
| HW-F19 Ajustes, diagnóstico y recuperación | Ajustes del escritorio, diagnóstico en dos niveles y restablecimiento local en el servidor con confirmación reforzada: RF-M8-03, RF-M8-05, RF-M8-06 | Ajustes persistentes por dispositivo y recuperación del acceso solo en la consola o archivos del servidor del Hub | Cambiar un ajuste y reiniciar la app. Ejecutar la ruta local de restablecimiento y definir un PIN nuevo en el acceso siguiente |
| HW-F20 Caché offline de Windows | Caché de datos del cliente ante la caída del Hub y caché de imágenes por dispositivo: RF-M10-02, RF-M10-03 | Windows navega con su último estado sin Hub y concilia cambios al volver | Detener el Hub y navegar el catálogo cacheado. Hacer un cambio offline, levantar el Hub y ver la conciliación con la hora de guardado del servidor ganando |
| HW-F21 Respaldo, exportación y borrado | Respaldo del Hub en su carpeta propia sin rutas fuera y sin cifrado (PIN solo como hash), exportación sin secretos y borrado con restablecimientos: RF-M10-01, RF-M10-04, RF-M10-05. Puente: esquema de exportación sin secretos, sección 1 | Copia diaria del Hub, exportación de datos de usuario sin secretos y restablecido que respeta lo definido para conservarse | Generar un respaldo y localizarlo en la carpeta del servidor. Exportar y confirmar que no viajan credenciales ni PIN en claro |
| HW-F22 Remux: conversión | Viabilidad y marcas, remux bajo demanda con servido del convertido solo en la red local (constitución art. 4 enmendado) y qué convierte exactamente sin transcodificar: RF-M11-01, RF-M11-02, RF-M11-04 | Un título no compatible se convierte en el Hub y Windows lo reproduce desde el archivo servido en la LAN | Pedir la conversión de un título no compatible y reproducirlo en Windows. Confirmar que ningún video del proveedor pasa por el Hub |
| HW-F23 Remux: cola y espacio | Conversión manual por título o saga desde escritorio y panel con cola única, cota de espacio de 15 GB mínimo, 50 GB por defecto y 80 GB máximo (nunca sin límite) e interrupciones: RF-M11-03, RF-M11-05, RF-M11-06 | La cola procesa conversiones de ambos orígenes y limpia por la cota ordenando los nunca reproducidos por fecha de conversión | Encolar una conversión desde el panel y otra desde Windows. Bajar la cota y comprobar la limpieza. Interrumpir una conversión y ver el estado explicado |
| HW-F24 Entrega Hub y Windows | Cliente Windows en único MSI por usuario sin administrador, Hub como servicio instalable en Ubuntu 24 del servidor y guías de entrega: RF-M12-01, RF-M12-02, RF-M12-06. Puente: verificación de firmas con claves nuevas, sección 1 | Instaladores limpios de Windows y del Hub, sin almacenes de aplicaciones | Instalar desde cero en un equipo limpio siguiendo solo la guía. Actualizar el Hub en manual con la sync detenida de forma segura |
| HW-F25 Actualización y mapa de fases | Numeración independiente por plataforma con avance por fases, comprobación silenciosa de actualizaciones contra el repositorio público y registro en el mapa maestro: RF-M12-05 y partes de actualización de RF-M12-01 y RF-M12-02 | Cada plataforma comprobó su versión por fase y el mapa maestro refleja los módulos incluidos por fase | Forzar un aviso de versión nueva: Windows lo muestra sin interrumpir una reproducción y el Hub no se actualiza solo |

## 4. Línea Independiente Roku

El canal consume los contratos del Hub. No sincroniza contra el proveedor ni guarda credenciales. La app de reconocimiento va primero, en su propia rama y en una subcarpeta de `01_mextream_roku`, separada del canal definitivo.

| Fase | Alcance y RF que cubre | Resultado ejecutable al cierre | Pruebas manuales verificables |
|---|---|---|---|
| R-F00 App de reconocimiento | Verificación externa previa al canal: persistencia de caché de Roku, códecs, memoria e instalación en modo desarrollador. Sin RF de producto; alimenta RF-M10-03 y RF-M12-03 | Informe corto con respuestas verificadas en el hardware real y guardado en el tablero del proyecto | Instalar la app en modo desarrollador, persistir y recuperar un dato tras reiniciar el canal, y anotar el resultado |
| R-F01 Esqueleto del canal | Identidad, idioma y shell con mando, foco siempre visible y textos legibles a distancia: RF-M0-01, RF-M0-02, RF-M0-08, RF-M0-10 (parte Roku) | Canal instalable que abre en una primera pantalla modelo con las secciones del producto | Recorrer el canal solo con flechas y OK. Girar el foco por todas las pantallas sin que desaparezca |
| R-F02 Emparejamiento Roku | Cliente emparejado por código, alcance de acceso y revocación según el Hub: RF-M9-01, RF-M9-02, RF-M9-04 (parte cliente) | El Roku queda emparejado al Hub y obedece la revocación | Emparejar con el código mostrado en el Hub. Revocar el dispositivo y comprobar la pérdida del servicio conservando la última vista |
| R-F03 Catálogo y fichas | Navegación de Películas y Series con la marca de compatibilidad visible y ficha básica: RF-M5-01 (parte Roku), RF-M2-03 (presentación) | El catálogo se explora con mando y la ficha se abre por título | Abrir una película y una serie. Identificar un título marcado no compatible para Roku |
| R-F04 Espacio personal y perfil | Interpretación Roku de Inicio y Mi espacio, contenido filtrado por perfil infantil y adulto oculto, y datos personales del perfil: RF-M0-04, RF-M0-06, RF-M3-03, RF-M3-04, RF-M3-05 (partes cliente) | El perfil infantil no ve contenido bloqueado en Roku y favoritos y progreso coinciden con Windows | Entrar con perfil infantil y recorrer todas las secciones. Marcar un favorito en Roku y verlo en Windows |
| R-F05 TV en vivo | Pantalla de TV con mando, reproducción de canal, ahora y siguiente, favoritos e historial: RF-M4-01, RF-M4-02, RF-M4-03, RF-M4-06 (partes cliente) | TV en vivo completa desde el Hub | Cambiar de canal solo con el mando y comprobar el programa actual de la guía |
| R-F06a Reproducción VOD | Reproductor del canal y resolución de URLs del cliente: RF-M5-04, RF-M5-05 (partes Roku) | Película y serie reproducibles en Roku en directo desde el proveedor | Reproducir un título compatible y leer el error explicado ante un fallo de URL |
| R-F06b Progreso en Roku | Continuar viendo, reanudación y siguiente episodio en el cliente: RF-M5-02, RF-M5-03, RF-M5-06 (partes cliente) | El progreso iniciado en Roku continúa en Windows y viceversa | Dejar un episodio a la mitad en Roku y reanudarlo en Windows en el segundo exacto |
| R-F07 Búsqueda con teclado del mando | Buscador global servido por el Hub y teclado en pantalla de Roku: RF-M6-01, RF-M6-02, RF-M6-03, RF-M6-04, RF-M6-05 | La búsqueda funciona sin ratón ni teclado físico, insensible a acentos | Buscar escribiendo con el mando y obtener resultados filtrados por perfil |
| R-F08 Descubrimiento Roku | Equivalente Roku de composición de Inicio, qué ver, rotación de filas, novedades y similares: RF-M7-01 a RF-M7-05 (partes cliente, según la profundidad que tolere Roku) | Inicio de Roku con selección diaria y similares en la ficha | Abrir una ficha y comprobar sus similares. Confirmar que las filas sin contenido para el perfil se omiten sin huecos |
| R-F09 Caché offline Roku | Caché de navegación e imágenes del dispositivo, condicionada al resultado de R-F00: RF-M10-02, RF-M10-03 (partes Roku) | Sin Hub, el canal navega su último estado y concilia al volver | Detener el Hub, navegar el canal y levantarlo de nuevo para ver la conciliación |
| R-F10 Consumo del remux | El cliente recibe el archivo convertido servido por el Hub solo en la red local y respeta la marca de viabilidad: RF-M11-01, RF-M11-02 (partes cliente) | Un título convertido por el Hub se reproduce en Roku | Convertir un título desde Windows y reproducirlo en Roku |
| R-F11 Entrega del canal | Canal en modo desarrollador, su línea de versiones por fases y la guía de entrega de Roku: RF-M12-03, RF-M12-05 (parte Roku), RF-M12-06 (parte Roku) | Canal instalable de punta a punta siguiendo solo la guía, sin paso por tiendas | Instalar el canal desde cero con la guía y comprobar su versión dentro del canal |

## 5. Línea Independiente Android

App nativa de teléfono y tablet, sin Android TV en esta ola. No guarda credenciales del proveedor y consume los contratos del Hub.

| Fase | Alcance y RF que cubre | Resultado ejecutable al cierre | Pruebas manuales verificables |
|---|---|---|---|
| A-F01 Esqueleto y shell | Identidad, idioma, barra inferior de 5 destinos, orientación vertical y horizontal y mínimos táctiles: RF-M0-01, RF-M0-02, RF-M0-07, RF-M0-10 (parte Android) | App instalable por paquete directo que abre con la barra de 5 destinos | Navegar las 5 secciones con el pulgar en vertical y en horizontal sin perder el estado al girar |
| A-F02 Emparejamiento y perfil | Cliente emparejado, acceso al perfil activo con contenido filtrado y datos personales del perfil: RF-M9-01, RF-M9-02, RF-M9-04, RF-M3-01, RF-M3-03, RF-M3-04, RF-M3-05 (partes cliente) | El teléfono queda emparejado y respeta el perfil infantil y la ocultación de adulto | Emparejar con código. Entrar como perfil infantil y comprobar que ningún bloqueado aparece en el Inicio |
| A-F03 Inicio y Mi espacio | Inicio aligerado, hero y pestaña de espacio personal en móvil: RF-M0-04, RF-M0-05, RF-M0-06 (partes Android) | Inicio sin filas personales y Mi espacio con continuar, favoritos, me gusta y ver después | Con un perfil nuevo, confirmar la ausencia de Continuar viendo y Novedades cuando no corresponden |
| A-F04 Fichas y colecciones | Ficha de película y serie y acciones personales en el cliente: RF-M5-01, RF-M2-06 (partes cliente) | Ficha completa en teléfono y tablet | Abrir una serie, marcar ver después en el teléfono y verlo en Windows |
| A-F05 Reproducción VOD | Reproductor Android y resolución de URLs con pausa ante interrupciones del sistema: RF-M5-04, RF-M5-05 (partes Android) | Reproducción en directo desde el proveedor con la posición conservada tras una llamada o cambio de app | Recibir una llamada durante la reproducción, volver y comprobar el aviso y la posición |
| A-F06 Progreso y siguiente episodio | Continuar viendo, reanudación y salto al siguiente episodio en el cliente: RF-M5-02, RF-M5-03, RF-M5-06 (partes cliente) | El progreso se comparte con Windows y Roku por perfil | Dejar un episodio a la mitad en Android y reanudarlo en Windows |
| A-F07 TV en vivo | Pantalla de TV, canal en vivo, ahora y siguiente, favoritos e historial en el cliente: RF-M4-01, RF-M4-02, RF-M4-03, RF-M4-06 (partes cliente) | TV en vivo desde el Hub en el teléfono | Cambiar de canal y contrastar el programa actual con la guía |
| A-F08 Búsqueda | Buscador global servido por el Hub con filtros por plataforma: RF-M6-01, RF-M6-02, RF-M6-03, RF-M6-04 (partes cliente) | Búsqueda filtrada por perfil desde el Hub | Buscar sin acentos y comprobar los resultados por tipo |
| A-F09 Descubrimiento | Inicio editorial, selección diaria, rotación de filas, novedades y similares en el cliente: RF-M7-01 a RF-M7-05 (partes cliente) | Inicio editorial equivalente con similar en la ficha | Abrir una ficha y comprobar sus similares compartidos con Windows |
| A-F10 Caché offline | Caché de navegación e imágenes del dispositivo sin consumir red en segundo plano: RF-M10-02, RF-M10-03 (partes Android) | Sin Hub, la app navega el último estado y no gasta red en segundo plano | Detener el Hub, navegar y dejar la app en segundo plano comprobando que no reproduce ni consume |
| A-F11 Consumo del remux | Recepción del archivo convertido servido por el Hub solo en la red local y respeto de la marca de viabilidad: RF-M11-01, RF-M11-02 (partes cliente) | Un título convertido se reproduce en Android | Convertir un título en el Hub y reproducirlo en el teléfono |
| A-F12 Entrega Android | Paquete directo firmado, versión visible en la pantalla de emparejamiento (sin ajustes en la app, coherente con M8), línea de versiones por fases y guía: RF-M12-04, RF-M12-05 (parte Android), RF-M12-06 (parte Android) | Instalación de punta a punta sin tiendas, con su versión localizable | Instalar desde cero con la guía y localizar la versión en la pantalla de emparejamiento |

## 6. Puente técnico por fase de kickoff

| Pieza portada (sección 1 del puente) | Fase que la consume | Cita obligatoria en código y en la tarea |
|---|---|---|
| Catálogo de sagas firmado y su matcher (274 entradas) | HW-F06 | `Ported from ViuStream Pro: <ruta>` |
| TitleCleaner y reglas de ruido | HW-F05 | `Ported from ViuStream Pro: <ruta>` |
| Normalizadores título, año, calidad, contenedor y orden | HW-F05 | `Ported from ViuStream Pro: <ruta>` |
| GenreHygiene como saneo único en la frontera del Hub | HW-F05 | `Ported from ViuStream Pro: <ruta>` |
| Clientes Xtream y M3U, reglas de fuentes y ciclo de sync | HW-F03, HW-F04 | `Ported from ViuStream Pro: <ruta>` |
| Descubrimiento de guías, parser XMLTV y ranking EPG | HW-F13 | `Ported from ViuStream Pro: <ruta>` |
| Envoltorio libmpv y políticas de reproducción | HW-F11, HW-F12 | `Ported from ViuStream Pro: <ruta>` |
| Esquema de exportación sin secretos | HW-F21 | `Ported from ViuStream Pro: <ruta>` |
| Verificación de firmas con claves nuevas de MeXtream | HW-F24, HW-F25 | `Ported from ViuStream Pro: <ruta>` |

Ninguna otra pieza del proyecto anterior se porta sin pasar por la Arquitecta. Leer el puente antes de diseñar es tarea obligatoria del kickoff de cada fase: se anota qué se porta y qué se descarta.

## 7. Trazabilidad completa de requisitos

Cada RF de las 13 specs tiene una fase principal responsable. Las líneas Roku y Android consumen el mismo RF como parte cliente donde la spec lo define para esa plataforma; no duplican la lógica del Hub.

| Módulo | RF cubiertos y su fase principal |
|---|---|
| M0 Identidad y shell | RF-M0-01 a RF-M0-03 y RF-M0-09 a RF-M0-11 en HW-F01/HW-F02; RF-M0-04 a RF-M0-06 en HW-F09; RF-M0-07 en A-F01; RF-M0-08 en R-F01; RF-M0-10 transversal en HW-F02, A-F01 y R-F01 |
| M1 Fuente y sync | RF-M1-01 a RF-M1-03 en HW-F03; RF-M1-04 a RF-M1-07 en HW-F04 |
| M2 Catálogo | RF-M2-01, RF-M2-02, RF-M2-05 y RF-M2-08 en HW-F05; RF-M2-03 y RF-M2-04 en HW-F06; RF-M2-06 en HW-F10 (cliente en A-F04 y R-F03); RF-M2-07 en HW-F06 |
| M3 Perfiles | RF-M3-01 a RF-M3-05 en HW-F07; consumo en A-F02 y R-F04 |
| M4 TV y EPG | RF-M4-03 a RF-M4-05 en HW-F13; RF-M4-01, RF-M4-02 y RF-M4-06 en HW-F14 (cliente en A-F07 y R-F05) |
| M5 VOD | RF-M5-01 en HW-F10; RF-M5-04 y RF-M5-05 en HW-F11; RF-M5-02, RF-M5-03 y RF-M5-06 en HW-F12 (cliente en A-F05/A-F06 y R-F06a/R-F06b) |
| M6 Búsqueda | RF-M6-01 a RF-M6-04 en HW-F15; RF-M6-05 en R-F07 |
| M7 Descubrimiento | RF-M7-01, RF-M7-03 y RF-M7-04 en HW-F16; RF-M7-02 y RF-M7-05 en HW-F17 (cliente en A-F09 y R-F08) |
| M8 Ajustes y panel | RF-M8-01, RF-M8-02 y RF-M8-04 en HW-F18; RF-M8-03, RF-M8-05 y RF-M8-06 en HW-F19 |
| M9 Seguridad | RF-M9-03 (base de red local) en HW-F00; RF-M9-01 a RF-M9-04 en HW-F08 (cliente en A-F02 y R-F02) |
| M10 Datos | RF-M10-02 y RF-M10-03 en HW-F20 (cliente en A-F10 y R-F09); RF-M10-01, RF-M10-04 y RF-M10-05 en HW-F21 |
| M11 Remux | RF-M11-01, RF-M11-02 y RF-M11-04 en HW-F22; RF-M11-03, RF-M11-05 y RF-M11-06 en HW-F23 (consumo en A-F11 y R-F10) |
| M12 Entrega | Base del servicio en Ubuntu 24 (RF-M12-02) preparada en HW-F00; RF-M12-01 y RF-M12-02 en HW-F24 con su actualización en HW-F25; RF-M12-03 en R-F11; RF-M12-04 en A-F12; RF-M12-05 en HW-F25 con partes en R-F11 y A-F12; RF-M12-06 en HW-F24 con partes en R-F11 y A-F12 |

## 8. Verificaciones externas ya asignadas (no bloquean este mapa)

| Tema | Dónde se resuelve | Fase afectada |
|---|---|---|
| Datos concretos del servidor (IP/nombre en LAN, subred, usuario SSH, espacio en disco, servicios previos a respetar) | Los aporta el dueño al ejecutar la fase; el plan usa marcadores y no inventa valores | HW-F00 |
| Modelo de transporte seguro Hub y cliente | La Arquitecta lo verifica en el plan de la fase | HW-F08, A-F02, R-F02 |
| Persistencia de caché de Roku | App de reconocimiento en hardware real | R-F00 antes de R-F09 |
| Identificadores de paquete Roku y Android | El plan técnico de la primera fase de cada plataforma (spec M12, pendiente de planificación técnica) | R-F01, A-F01 |
| Mecanismo local de restablecimiento del PIN (consola del servidor o archivos del contenedor) y confirmación reforzada | Lo fija la Arquitecta en el plan de la fase | HW-F19 |
| Línea espejo en RF-M5-05 para el título convertido | Pase aparte de una frase sobre M5; la coherencia vigente ya quedó en el art. 4 constitucional y en RF-M11-02 | HW-F22 |

## 9. Siguiente paso tras la aprobación

Con la aprobación humana de este mapa, la Arquitecta genera fase por fase, empezando por HW-F00 (servidor Ubuntu) y siguiendo por HW-F01 (cimientos Hub en Ubuntu + cliente Windows 11): primero el `plan` con contratos de API y base de datos congelados y comandos exactos de su plataforma, después el `task` con tareas `[ ]` separadas entre Backend y Frontend y el checklist manual de cierre. QA audita las tareas antes de programar.
