# MeXtream Visor — Módulo M8: Ajustes y administración

| Campo | Valor |
|---|---|
| Producto | MeXtream Visor |
| Documento | Especificación del módulo M8 |
| Versión | 0.1 |
| Estado | APROBADO |
| Plataformas | Hub (panel web), Windows/Roku/Android (ajustes locales mínimos) |
| Herencia | MVP y borrador `hub_v1_spec.md`; decisiones de M1 (fuente), M3 (perfiles), M4 (guía), M7 (Inicio) |

---

## 1. Contexto y objetivo

M8 reparte el trabajo de configuración entre dos superficies con funciones distintas:

- **Panel web del hub**: administración de la casa (fuente, sincronías, guía, dispositivos,
  conversiones, catálogo y sagas, diagnóstico). Lo usa el administrador desde cualquier
  navegador de la red local.
- **Ajustes del escritorio**: preferencias del dispositivo y del usuario (reproducción,
  Inicio, biblioteca personal, perfiles y PIN, almacenamiento, actualizaciones). Solo
  heredan las configuraciones que aplican a la versión nueva; idioma y tema ya no son
  ajustes (español y oscuro fijados por M0).

Objetivo: una sola cara por decisión. Ninguna configuración existe en dos sitios, y ninguna
sección de ajustes del escritorio administra cosas del hub.

---

## 2. Actores y roles

| Actor | Alcance en este módulo |
|---|---|
| Administrador | Todo el panel del hub (protegido con el PIN de la casa) |
| Usuario adulto | Ajustes del escritorio (protegidos por el PIN según M3) |
| Perfil infantil | Sin acceso a ajustes ni al panel |
| Roku/Android | Sin ajustes propios en la app; solo los ajustes nativos del propio sistema del dispositivo (volumen, subtítulos del sistema, "reducir movimiento" del sistema; no existe ajuste propio de la app en estas plataformas) |

---

## 3. Historias de usuario

- **HU-M8-01**: Como administrador, quiero abrir el panel desde el navegador y encontrar
  ordenado todo lo que administra la casa, sin tocar archivos de configuración.
- **HU-M8-02**: Como administrador, quiero proteger el panel con el PIN de la casa para que
  ni invitados ni niños toquen la fuente o los dispositivos.
- **HU-M8-03**: Como usuario, quiero ajustes de reproducción y de Inicio que se guarden al
  instante, con la Página de Inicio en modo borrador como antes.
- **HU-M8-04**: Como usuario, quiero diagnosticar problemas (del escritorio o del hub) con un
  diagnóstico exportable sin secretos.

---

## 4. Requisitos funcionales (agrupados por núcleo)

### RF-M8-01 — Panel web del hub (protección y alcance)

- `EL SISTEMA` (hub) sirve un panel web en la red local, íntegramente en español, protegido
  con el **PIN de la casa**; tras validarlo, la sesión queda recordada solo mientras viva la
  sesión del navegador: al cerrarlo, el panel vuelve a pedir el PIN.
- `EL SISTEMA` (panel) aplica el bloqueo de 3 minutos tras 5 fallos de PIN, como las apps
  cliente (alineado con M3).
- `EL SISTEMA` (panel) no responde desde fuera de la red local.
- `EL SISTEMA` (panel) muestra, como mínimo, las secciones: Estado, Fuente,
  Sincronizaciones, Guía, Dispositivos, Conversiones, Catálogo y sagas, Diagnóstico, Acerca de.
- `SI` el PIN de la casa no existe todavía, `ENTONCES EL SISTEMA` (panel) pide definirlo en
  el primer acceso (excepción de arranque para protegerse a sí mismo; toda la gestión
  posterior del PIN vive en el escritorio, RF-M3-02).

**Hecho cuando:**
- El panel abre desde el navegador del PC (y de cualquier navegador de la red local) y pide
  el PIN de la casa en cada nueva sesión del navegador.
- Cinco fallos bloquean 3 minutos con cuenta visible.
- Fuera de la red local el panel no responde.

### RF-M8-02 — Secciones de administración del panel

- `EL SISTEMA` (panel) concentra: la fuente (alta, edición, prueba, campos avanzados), las
  sincronizaciones (disparo, historial, resultado del último intento, antigüedad), la guía
  (mapeo manual, "Mapear todo", lista de sin mapear, refresco), los dispositivos
  (emparejar/revocar, tope de 8), las conversiones (cola, avance, cota de espacio), el
  catálogo y sus sagas (ver §4 RF-M8-04), el diagnóstico (registros, exportación sin
  secretos) y la versión del hub.
- `EL SISTEMA` (panel) muestra el estado del servicio: vivo, tiempo encendido, última
  recuperación, uso de espacio y estado de la cuenta del proveedor.
- `EL SISTEMA` (panel) no gestiona perfiles ni datos personales de usuarios (todo eso vive en
  el escritorio, M3).

**Hecho cuando:**
- Cada acción de administración existe en un único lugar: el panel.
- El diagnóstico descargado no contiene credenciales ni datos personales.
- Ninguna sección del panel repite funciones de los ajustes del escritorio.

### RF-M8-03 — Ajustes del escritorio (secciones vigentes)

- `EL SISTEMA` (escritorio) ofrece las secciones: General, Reproducción, Página de Inicio,
  Biblioteca, Perfiles y PIN, Almacenamiento, Actualizaciones, Diagnóstico y Acerca de.
  Secciones eliminadas respecto del MVP: Fuentes, EPG/Guía y lo de idioma/tema (fijados por M0).
- `EL SISTEMA` (General) mantiene: instancia única, bandeja, inicio con Windows y recordar
  tamaño/posición de la ventana.
- `EL SISTEMA` (Reproducción) mantiene: decodificación por hardware, tone mapping,
  passthrough, subtítulos (estilo), el interruptor "salto al siguiente episodio" (antes
  "autoplay del siguiente episodio"; RF-M5-06) y comportamiento de reanudación; el buffer
  es por dispositivo (M5).
- `EL SISTEMA` (Página de Inicio) gestiona: visibilidad de filas con "Restaurar filas"
  (incluida la fila "Qué ver"), cupo de filas de sagas y de géneros (0–8), anclaje de
  géneros y rotación diaria (M7). Trabaja
  con borrador: Aplicar persiste, Descartar revierte; las demás secciones guardan al instante.
- `EL SISTEMA` (Biblioteca) gestiona solo lo personal del perfil: colecciones y etiquetas, y
  "Ocultar vistos". La gestión de sagas y la visibilidad de categorías del proveedor viven en
  el panel (administración de la casa).
- `EL SISTEMA` (Perfiles y PIN) es la única superficie de gestión de perfiles (M3), protegida
  por el PIN.
- `EL SISTEMA` (Almacenamiento) gestiona la caché de imágenes local del cliente (cota
  configurable 0,5–10 GB, descarte LRU, limpieza y reconstrucción).
- `EL SISTEMA` (Actualizaciones) mantiene: comprobar ahora, automática sí/no, canal estable.
- `EL SISTEMA` ofrece restablecer una sección a sus valores por defecto sin afectar a las
  demás, y el restablecimiento de fábrica del **dispositivo** (ajustes locales, caché), que
  nunca toca los datos de la casa en el hub.

**Hecho cuando:**
- Ningún ajuste del escritorio administra la fuente, la guía o los dispositivos.
- Cambiar el cupo de filas con Aplicar persiste; cerrar sin aplicar no guarda nada.
- El restablecimiento de fábrica del escritorio deja al hub y a los demás dispositivos intactos.

### RF-M8-04 — Catálogo y sagas en el panel

- `EL SISTEMA` (panel) permite administrar las sagas canónicas de la casa: renombrar, ocultar
  o mostrar, suprimir, excluir títulos de una saga y fijar portada.
- `EL SISTEMA` (panel) permite gestionar la visibilidad de las categorías del proveedor como
  eje de navegación (decisiones de la casa, aplican a todos).
- `CUANDO` un ajuste de saga cambia en el panel, `EL SISTEMA` (hub) lo aplica al recálculo
  posterior y lo replica en los clientes al resincronizar sus datos.
- `EL SISTEMA` (panel) nunca edita entradas del catálogo una a una (el catálogo es del
  proveedor); administra solo agrupaciones y visibilidad.

**Hecho cuando:**
- Renombrar una saga en el panel se ve en los clientes tras la resincronía de datos.
- Ocultar una saga la quita de Inicio en todas las plataformas.
- Ningún cliente ofrece edición de sagas.

### RF-M8-05 — Diagnóstico en dos niveles

- `EL SISTEMA` (escritorio) exporta diagnóstico del cliente: versión, estado de emparejamiento,
  caché, errores y registros rotativos, sin secretos.
- `EL SISTEMA` (panel) exporta diagnóstico del hub: versión, estado del servicio, historial
  de sincronizaciones, guía, conversiones y registros, sin credenciales ni datos personales.
- `EL SISTEMA` marca los registros con retención heredada (7 días, tope de tamaño).

**Hecho cuando:**
- Los dos diagnósticos se abren sin secretos y sirven para localizar el fallo de su capa.
- Buscar la contraseña del proveedor o el PIN en cualquier exportación da 0 coincidencias.

### RF-M8-06 — Restablecimiento del hub con confirmación reforzada (ruta local, decisión del dueño)

- `EL SISTEMA` ofrece el restablecimiento del hub como acción **local en la máquina del
  servidor**, no en el panel web: se ejecuta desde la consola del hub o accediendo a los
  archivos/datos donde el hub esté instalado (p. ej. su contenedor); el mecanismo exacto lo
  precisa la Arquitecta. No existe ruta de restablecimiento por la red.
- `CUANDO` se ejecuta, `EL SISTEMA` restablece el PIN de la casa y avisa de que se pierden
  los ajustes protegidos por él; la operación queda registrada en el diagnóstico.
- `EL SISTEMA` nunca borra por esta vía el catálogo ni los datos de usuario de la casa
  (respaldo y datos en M10): el restablecimiento cubre el PIN y los ajustes protegidos.
- `EL SISTEMA` nunca revela el PIN anterior (vive solo con hash): el restablecimiento deja
  el PIN vacío y el siguiente acceso pide definir uno nuevo.
- `CUANDO` termina, el panel y las apps cliente piden definir un PIN nuevo en el siguiente
  acceso (el panel, en su primera pantalla sin PIN, RF-M8-01).

**Hecho cuando:**
- El restablecimiento solo es posible desde la propia máquina del servidor; desde el panel
  o desde cualquier cliente no existe esa acción.
- Tras restablecer, el PIN anterior y su código de recuperación quedan inservibles y el
  catálogo y los datos de usuario siguen intactos.

---

## 5. Propuestas de valor añadido (aceptadas vs. descartadas)

| Propuesta | Decisión |
|---|---|
| Panel protegido con el PIN de la casa | **Aceptada** |
| Panel solo en español | **Aceptada** (coherencia con M0) |
| Fuentes y EPG fuera de los ajustes del escritorio | **Aceptada** (viven en el panel) |
| Gestión de sagas y visibilidad de categorías en el panel (administración) | **Aceptada** (evaluación pedida por el usuario) |
| Colecciones, etiquetas y "Ocultar vistos" en el escritorio (por perfil) | **Aceptada** |
| Secciones de ajustes solo con lo que aplica a la versión nueva | **Aceptada** |
| Tope de 8 dispositivos | **Aceptada** |
| Borrador Aplicar/Descartar en Página de Inicio | **Aceptada** (heredado) |
| Restablecimiento de fábrica del escritorio que toque el hub | **Descartado**: fábrica es solo del dispositivo |
| Perfiles en el panel | **Descartado**: perfiles solo en el escritorio (M3) |

---

## 6. Requisitos no funcionales

| ID | Criterio verificable |
|---|---|
| RNF-M8-01 | El panel responde en menos de 1 s en red local y funciona en navegadores modernos sin plugins. |
| RNF-M8-02 | El PIN del panel comparte hash y bloqueo con el PIN de la casa; nunca se almacena en claro. |
| RNF-M8-03 | El diagnóstico completo (cliente + hub) pesa menos de 10 MB y no contiene secretos. |
| RNF-M8-04 | Cada configuración tiene exactamente una superficie de gestión; ninguna duplicada. |

---

## 7. Casos límite

| ID | Situación | Comportamiento esperado |
|---|---|---|
| E-M8-01 | Cinco fallos de PIN en el panel | Bloqueo de 3 minutos con cuenta; luego reinicio del contador. |
| E-M8-02 | Hub caído al abrir el panel | Mensaje de servicio no disponible; sin panel fantasma. |
| E-M8-03 | Acceso al panel desde fuera de la red | Sin respuesta; sin rutas de acceso remoto. |
| E-M8-04 | Sesión del panel vencida | Pide el PIN de nuevo; nada queda abierto. |
| E-M8-05 | Cambio de cupo de filas sin Aplicar | Se descarta al cerrar; nada persiste. |
| E-M8-06 | "Restaurar filas" | Devuelve las filas ocultas y los checks; no toca cupo, anclaje ni rotación. |
| E-M8-07 | Restablecimiento de fábrica del escritorio | Solo ajustes y caché locales; hub y otros dispositivos intactos. |
| E-M8-08 | Restablecer una sección | Esa sección a sus defectos; las demás intactas. |
| E-M8-09 | Saga renombrada en el panel y luego recálculo | El nombre se conserva; el recálculo no lo pisa. |
| E-M8-10 | Categoría del proveedor renombrada tras fijar su visibilidad | La decisión de visibilidad se conserva para el eje. |
| E-M8-11 | Panel abierto en dos navegadores a la vez | Ambas sesiones funcionan; los cambios se ven en la siguiente consulta. |
| E-M8-12 | Perfil infantil intenta abrir el panel | No sabe del panel; no hay acceso desde las apps cliente a la administración. |
| E-M8-13 | Restablecimiento del hub ejecutado desde la máquina del servidor | El PIN queda vacío y se pide definirlo en el siguiente acceso; la operación quedó registrada y los ajustes protegidos vuelven a su estado inicial; catálogo y datos de usuario intactos (RF-M8-06). |

---

## 8. Fuera de alcance de este módulo

- Gestión de perfiles en el panel (M3: solo escritorio).
- Editor de entradas individuales del catálogo (el catálogo es del proveedor).
- Exposición del panel a Internet o acceso remoto.
- Tema claro, selector de idioma o cualquier ajuste ya fijado por M0.
- Mecanismo de actualización del propio hub (se fija en M12).
- Política de respaldo de la base del hub (se fija en M10).

---

## 9. Dudas abiertas

Ninguna. Las dudas del borrador quedaron cerradas en la revisión:

1. **Visibilidad de categorías del proveedor**: decisión de la casa, gestionada en el panel
   y aplicada a todos los perfiles.
2. **Acceso al panel**: se abre desde cualquier navegador dentro de la red local
   (escritorio, teléfono o cualquier equipo de la casa).
3. **Enmienda por revisión de QA (2026-12-18)**: se precisó que Roku y Android no tienen
   ajustes en la app (solo los nativos del sistema del dispositivo, §2). Pendientes de
   decisión del dueño: la duración de la sesión recordada del panel (RF-M8-01) y el
   restablecimiento del PIN de la casa citado por M3 (E-M3-03).
4. **Decisión del dueño (2026-12-18)**: la sesión del panel queda recordada solo mientras
   viva la sesión del navegador; al cerrarlo vuelve a pedir el PIN (RF-M8-01); el panel
   define el primer PIN en su primer acceso como excepción de arranque y toda la gestión
   posterior del PIN queda en el escritorio (RF-M3-02); se añadió el restablecimiento del
   hub con confirmación reforzada (RF-M8-06), que da destino a la referencia de E-M3-03; y
   el ajuste de reproducción se renombra "salto al siguiente episodio" (RF-M8-03, con
   RF-M5-06). Cierra los pendientes del punto 3.
5. **Limpieza de reauditoría (2026-12-18)**: §2 aclara que en Roku y Android el "reducir
   movimiento" solo proviene del sistema del dispositivo (no existe ajuste propio de la
   app en esas plataformas).
6. **Decisión del dueño (2026-12-18)**: la ruta de restablecimiento (RF-M8-06) es **local
   en la máquina del servidor** — consola del hub o acceso a los archivos/datos donde el
   hub esté instalado (p. ej. su contenedor) —, nunca por la red ni desde el panel; así
   E-M3-03 (PIN y código perdidos) tiene salida sin abrir rutas sin autenticar. Cierra el
   bloqueo de la reauditoría.

---

## 10. Resumen de decisiones del módulo

| Tema | Decisión |
|---|---|
| Panel | Web local, español, protegido con el PIN de la casa; sesión recordada solo durante la sesión del navegador |
| Alcance del panel | Estado, fuente, syncs, guía, dispositivos (tope 8), conversiones, catálogo y sagas, diagnóstico, versión |
| Ajustes escritorio | General (sin idioma/tema), Reproducción, Página de Inicio (borrador), Biblioteca (solo personal), Perfiles y PIN, Almacenamiento, Actualizaciones, Diagnóstico, Acerca de |
| Biblioteca repartida | Sagas y categorías → panel (casa); colecciones/etiquetas/"Ocultar vistos" → escritorio (perfil) |
| Fábrica | Solo del dispositivo; el hub no se toca |
| Diagnóstico | Dos niveles (cliente y hub), ambos sin secretos |
| Restablecimiento del hub | Acción local en la máquina del servidor (consola del hub o sus archivos; nunca por red ni por el panel); restablece el PIN y los ajustes protegidos; catálogo y datos de usuario intactos (RF-M8-06) |
| Regla de oro | Cada configuración vive en un único lugar |
