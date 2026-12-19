# MeXtream Visor — Módulo M10: Datos, caché y respaldo

| Campo | Valor |
|---|---|
| Producto | MeXtream Visor |
| Documento | Especificación del módulo M10 |
| Versión | 0.1 |
| Estado | APROBADO |
| Plataformas | Hub (dueño y respaldado), Windows/Roku/Android (caché local) |
| Herencia | MVP (RF-17) y borrador `hub_v1_spec.md` (RFH-05/06, RFH-15) |

---

## 1. Contexto y objetivo

M10 define dónde vive cada dato, qué sobrevive a un desastre y qué pasa cuando el hub no está.
El catálogo y la guía son regenerables (el proveedor los re-entrega); los datos de usuario son
irremplazables y son los que se respaldan. Los clientes guardan su última vista del mundo para
navegar sin hub, y envían sus cambios al volver sin perder nada.

---

## 2. Actores y roles

| Actor | Alcance en este módulo |
|---|---|
| Hub | Respaldado diariamente; acepta cambios offline; exporta/importa datos de usuario |
| Administrador | Gestiona respaldos, exportaciones, importaciones y restablecimientos desde el panel |
| Cliente | Cachea el último estado; encola cambios offline; gestiona su caché de imágenes |

---

## 3. Historias de usuario

- **HU-M10-01**: Como dueño, quiero respaldos automáticos de lo que no se puede regenerar
  (perfiles, progreso, listas) para no perder mi casa si el servidor se daña.
- **HU-M10-02**: Como usuario, quiero que lo que hago sin hub (favorito, progreso) aparezca
  en el resto de dispositivos cuando el hub vuelve.
- **HU-M10-03**: Como usuario, quiero navegar el catálogo aunque el hub esté apagado, sabiendo
  de dónde vienen mis datos.
- **HU-M10-04**: Como administrador, quiero exportar la casa entera (sin credenciales) para
  moverla a otro hub o guardarla fuera del servidor.

---

## 4. Requisitos funcionales (agrupados por núcleo)

### RF-M10-01 — Respaldo del hub

- `EL SISTEMA` (hub) crea un respaldo automático diario de **solo los datos de usuario**:
  perfiles, PIN (solo su hash, nunca en claro: art. 5), reglas de la casa, favoritos, "me gusta", "Ver después", progreso y visto,
  historiales, filas ocultas, colecciones y etiquetas, mapeos EPG manuales y ajustes de
  administración de la casa (sagas, categorías, conversiones configuradas).
- `EL SISTEMA` no respalda catálogo ni guía: se regeneran al sincronizar; por eso las copias
  son ligeras.
- `EL SISTEMA` conserva las 4 copias más recientes y elimina la más antigua al crear una.
- Las copias se guardan en una **carpeta propia del servidor**, sin rutas fuera (decisión
  del dueño 2026-12-18): la v1 no ofrece respaldo a rutas externas ni nube.
- Las copias se guardan **tal cual, sin cifrado** (decisión del dueño 2026-12-18); la
  protección la aporta el propio servidor.
- `EL SISTEMA` (panel) ofrece copia manual en cualquier momento y restauración de una copia
  con confirmación reforzada.
- `CUANDO` se detecta corrupción en la base, `EL SISTEMA` lo informa en el panel y ofrece
  restaurar la última copia válida.
- `SI` un respaldo falla, `ENTONCES EL SISTEMA` lo avisa en el panel y reintenta al día
  siguiente sin bucles.

**Hecho cuando:**
- Tras 5 días existen 4 copias y la más antigua se eliminó.
- Restaurar una copia deja la casa operativa; el catálogo se regenera al primer sync.
- Una base dañada no deja al hub muerto: aviso, restauración ofrecida, clientes con caché.

### RF-M10-02 — Caché offline de los clientes

- `EL SISTEMA` (cliente) guarda su último estado completo del hub: catálogo (con marcas de
  compatibilidad), guía por canal, datos del perfil y filas editoriales.
- `MIENTRAS` el hub no responde, `EL SISTEMA` (cliente) navega ese estado con la antigüedad
  visible; la búsqueda y las URLs nuevas requieren el hub (M6/M5).
- `CUANDO` el cliente cambia datos personales sin conexión (favoritos, "me gusta", "Ver
  después", progreso, visto, historiales y filas ocultas; lista cerrada, RF-M3-05), los
  guarda localmente y los encola.
- `CUANDO` el hub vuelve, `EL SISTEMA` (cliente) envía los cambios pendientes y el hub los
  aplica respetando "el más reciente gana": la recencia la decide la hora de guardado que
  registra el servidor al recibir cada cambio, no el reloj del cliente (coherente con
  E-M5-16; decisión del dueño 2026-12-18); nunca se duplican listas ni retrocede progreso.
- `EL SISTEMA` (cliente) distingue en la interfaz el estado: conectado, navegando con caché,
  con cambios pendientes de enviar.

**Hecho cuando:**
- Sin hub, el catálogo, TV (sin reproducir), fichas y espacio personal siguen visibles.
- Un favorito hecho offline llega al resto de dispositivos tras la reconciliación.
- Dos dispositivos cambian lo mismo offline: gana el más reciente sin duplicados.

### RF-M10-03 — Caché de imágenes por dispositivo

- `EL SISTEMA` (cliente) descarga carátulas y fondos **directo del proveedor** (sus URLs
  van en el catálogo) con caché local propia; el hub no sirve ni intermedia imágenes.
- `EL SISTEMA` (Windows y Android) configura la caché de imágenes con cota de 0,5 a 10 GB
  (1 GB por defecto), descarte LRU, limpieza y reconstrucción.
- `EL SISTEMA` (Roku) usa la persistencia que su plataforma ofrezca; si no hay
  almacenamiento permanente de caché, mantiene una caché de sesión. La capacidad real de Roku
  se valida con la app de reconocimiento (insumo para `roku_v1`).
- `CUANDO` la caché se limpia, las imágenes vuelven a descargarse al navegar.

**Hecho cuando:**
- Limpiar la caché libera espacio y las carátulas regresan al navegar.
- Navegar sin hub muestra las imágenes ya cacheadas y respaldos legibles para las faltantes.
- La cota configurable se respeta con descarte de lo menos usado.

### RF-M10-04 — Exportación e importación de datos de usuario

- `EL SISTEMA` (panel) exporta los datos de usuario de la casa a un archivo portable
  **sin credenciales**: perfiles, PIN y reglas (sin el PIN en claro ni el hash; distinto
  del respaldo, que sí contiene el hash del PIN, RF-M10-01), listas,
  progreso, historiales, filas ocultas, colecciones, mapeos EPG y ajustes de administración.
- `EL SISTEMA` (panel) importa con dos modos: **combinar** (añade lo que falta y conserva lo
  local en conflictos, sin duplicar) o **reemplazar** el conjunto elegido, con confirmación.
- `CUANDO` se importa en un hub nuevo, `EL SISTEMA` pide dar de alta la fuente de nuevo (la
  exportación no contiene credenciales) y vincula los datos importados.
- `EL SISTEMA` (panel) restaura respaldos con el mismo tratamiento.

**Hecho cuando:**
- Buscar la contraseña del proveedor, el PIN o tokens en una exportación da 0 coincidencias.
- Combinar no duplica listas; reemplazar sustituye el conjunto con confirmación.
- Importar en otro hub deja la casa operativa tras configurar la fuente.

### RF-M10-05 — Borrado y restablecimientos

- `EL SISTEMA` ofrece borrado de datos por perfil (desde el escritorio), con confirmación,
  sin afectar a los demás perfiles.
- `EL SISTEMA` (panel) ofrece borrado de todos los datos de usuario y **restablecimiento de
  fábrica del hub** con confirmación reforzada: borra catálogo, guía, perfiles y datos de
  usuario, e invalida todas las credenciales de dispositivos (M9).
- `EL SISTEMA` avisa antes del restablecimiento que los datos de la casa se perderán salvo
  exportaciones guardadas fuera del servidor; los respaldos viven en la carpeta propia del
  servidor y quedan sujetos al restablecimiento.
- `EL SISTEMA` (cliente) permite limpiar su caché local sin tocar los datos de la casa.
- Al eliminar una fuente (cambio de proveedor), los datos de usuario se conservan hasta el
  borrado manual.

**Hecho cuando:**
- Borrar un perfil no deja huella en los demás ni en el panel.
- La fábrica del hub deja el sistema como nuevo: sin perfiles, sin credenciales, sin catálogo.
- La caché de un dispositivo se limpia sin pérdida de datos de la casa.

---

## 5. Propuestas de valor añadido (aceptadas vs. descartadas)

| Propuesta | Decisión |
|---|---|
| Respaldo diario de solo datos de usuario, 4 copias | **Aceptada** (copia ligera, catálogo regenerable) |
| Exportación/importación mantenida, ahora en el panel | **Aceptada** |
| Imágenes directo del proveedor con caché por dispositivo | **Aceptada** |
| Capacidad de caché de Roku | **A validar** en la app de reconocimiento; spec condicional |
| Hub respaldando catálogo y guía | **Descartado**: regenerables, copias pesadas |
| Caché de imágenes servida por el hub | **Descartado**: el hub no intermedia contenido |
| Sincronía en tiempo real entre dispositivos (push) | **Descartado** para v1: los clientes consultan; push evaluado a futuro |

---

## 6. Requisitos no funcionales

| ID | Criterio verificable |
|---|---|
| RNF-M10-01 | Cada copia de respaldo pesa menos de 200 MB con catálogos del orden de 150.000 ítems (solo datos de usuario). |
| RNF-M10-02 | La restauración de una copia deja el hub operativo en menos de 1 minuto. |
| RNF-M10-03 | La reconciliación de cambios offline es idempotente: enviar dos veces el mismo cambio no duplica nada. |
| RNF-M10-04 | La caché de imágenes respeta su cota con descarte LRU verificable. |
| RNF-M10-05 | Un corte de energía durante escritura no corrompe la base del hub ni la caché del cliente. |

---

## 7. Casos límite

| ID | Situación | Comportamiento esperado |
|---|---|---|
| E-M10-01 | Respaldo diario falla por disco lleno | Aviso en el panel; se detiene la escritura sin corromper; reintento al día siguiente. |
| E-M10-02 | Restauración de copia fallida | Se conserva el estado actual; se ofrece intentar otra copia. |
| E-M10-03 | Base del hub dañada | Detección, aviso y oferta de restaurar la última copia válida; clientes navegan con caché mientras. Si la corrupción impide servir el panel, la indicación queda accesible por la vía local del servidor (la misma ruta que RF-M8-06), con la guía. |
| E-M10-04 | Cliente con muchos cambios offline acumulados | Se envían todos al volver; sin duplicados; sin pérdida. |
| E-M10-05 | Conflicto de "visto" entre dos dispositivos | Gana el más reciente; el menos reciente no se pierde de la historia. |
| E-M10-06 | Importación con datos duplicados | Combinar conserva lo local y añade lo que falta; reemplazar sustituye con confirmación. |
| E-M10-07 | Importación en hub con otra fuente | Se vinculan los datos tras dar de alta la fuente; sin mezclar catálogos. |
| E-M10-08 | Roku sin almacenamiento permanente | Caché de sesión; aviso de antigüedad normal; nada se rompe. |
| E-M10-09 | Desinstalar un cliente | Los datos de la casa quedan en el hub; su caché local se va con el dispositivo. |
| E-M10-10 | Fábrica del hub con respaldos dentro del servidor | Se avisa la pérdida de lo que vive en el servidor (respaldos incluidos); lo guardado fuera del servidor (exportaciones) sobrevive. |
| E-M10-11 | Cambio offline de un perfil eliminado en otro dispositivo | Se descarta el cambio al reconciliar; el dispositivo vuelve al selector. |
| E-M10-12 | Hub restaurado con datos más viejos que la caché de un cliente | El cliente re-sincroniza y envía sus cambios pendientes; gana el cambio más reciente y el progreso nunca retrocede (RF-M10-02; decisión del dueño 2026-12-18, la misma regla de RF-M3-05/E-M5-16, no "la casa manda"). |
| E-M10-13 | Disco del servidor lleno durante la sync | Se informa, se detiene la escritura y nada se corrompe. |

---

## 8. Fuera de alcance de este módulo

- Respaldo del catálogo y de la guía (regenerables).
- Servir imágenes o video desde el hub.
- Sincronía en tiempo real (push) entre dispositivos.
- Cifrado de las copias de respaldo con clave de terceros (la protege el servidor; decisión
  de cifrado del respaldo con la Arquitecta si se desea).
- Distribución multi-hub o respaldo en la nube.

---

## 9. Dudas abiertas

1. **Cerrada — Decisión del dueño (2026-12-18)**: las copias de respaldo se guardan en una
   carpeta propia del servidor, sin rutas fuera (RF-M10-01).
2. **Cerrada — Decisión del dueño (2026-12-18)**: las copias se guardan tal cual, sin
   cifrado (RF-M10-01); la protección la aporta el propio servidor.
3. **En verificación con la app de reconocimiento**: la persistencia de caché en Roku se
   responde con la app de reconocimiento (insumo para `roku_v1`); la spec queda condicional
   para esa plataforma (RF-M10-03, E-M10-08). No bloquea la aprobación.
4. **Cerradas — Decisión del dueño y alineamiento de reauditoría (2026-12-18)**: en la
   reconciliación gana el cambio más reciente, también ante un respaldo viejo restaurado
   (E-M10-12 corregido); el respaldo contiene el PIN solo como hash, nunca en claro
   (RF-M10-01); la recencia la decide la hora de guardado del servidor (RF-M10-02); la
   lista de cambios offline es cerrada (RF-M10-02); y la oferta de restauración tiene vía
   local si el panel no responde (E-M10-03).

---

## 10. Resumen de decisiones del módulo

| Tema | Decisión |
|---|---|
| Respaldo | Diario automático de solo datos de usuario; 4 copias en carpeta propia del servidor, sin rutas fuera y sin cifrado; manual y restauración desde el panel |
| Catálogo/guía | No se respaldan; se regeneran al sync |
| Offline | Clientes navegan su último estado; cambios encolados con fecha; "más reciente gana" |
| Búsqueda sin hub | No existe (M6); navegación sí |
| Imágenes | Directo del proveedor; caché LRU por dispositivo; PC y Android configurables; Roku a validar |
| Export/Import | En el panel; sin credenciales; combinar o reemplazar; import pide re-configurar la fuente |
| Borrado | Por perfil (escritorio); de todo y fábrica del hub (panel, confirmación reforzada, revoca credenciales) |
| Corrupción | Detección + restauración de la última copia válida |
