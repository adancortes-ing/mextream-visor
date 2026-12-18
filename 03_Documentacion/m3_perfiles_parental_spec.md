# MeXtream Visor — Módulo M3: Perfiles y parental

| Campo | Valor |
|---|---|
| Producto | MeXtream Visor |
| Documento | Especificación del módulo M3 |
| Versión | 0.1 |
| Estado | BORRADOR |
| Plataformas | Hub (dueño de perfiles, PIN y reglas), Windows (gestión), Roku/Android (solo selección) |
| Herencia | Reglas del MVP y del borrador `hub_v1_spec.md` |

---

## 1. Contexto y objetivo

M3 define quiénes usan el producto y con qué límites: perfiles compartidos por la casa, un
único PIN parental que protege igual en todas las plataformas, y reglas de contenido infantil
aplicadas por el hub antes de servir cualquier dato. En ViuStream cada escritorio tenía sus
propios perfiles; ahora la casa tiene un conjunto único visible en Windows, Roku y Android,
con el mismo progreso y las mismas restricciones.

Objetivo: la seguridad parental deja de depender de la plataforma (el hub aplica las reglas al
servir) y la experiencia personal viaja completa entre dispositivos.

---

## 2. Actores y roles

| Actor | Alcance en este módulo |
|---|---|
| Usuario adulto | Gestiona perfiles y PIN desde el escritorio; alterna perfiles; administra reglas infantiles |
| Perfil infantil | Consume contenido permitido; no gestiona nada |
| Hub | Almacena perfiles, PIN (con hash), reglas y validación; aplica restricciones al servir catálogo y datos |
| Panel del hub | No gestiona perfiles (solo dispositivos y diagnóstico) |

---

## 3. Historias de usuario

- **HU-M3-01**: Como usuario, quiero los mismos perfiles, favoritos y progreso en el PC, la TV
  y el teléfono para que mi experiencia me siga a todas partes.
- **HU-M3-02**: Como padre, quiero un único PIN de la casa para que el bloqueo infantil sea
  igual de fuerte en cualquier dispositivo.
- **HU-M3-03**: Como padre, quiero reglas de contenido por etiquetas y listas manuales para el
  perfil infantil, con adulto/terror/erótico bloqueado de fábrica.
- **HU-M3-04**: Como usuario, quiero elegir mi perfil al abrir la app (o entrar directo si soy
  el único) sin re-entrar el PIN cuando ya desbloqueé la sesión adulta.
- **HU-M3-05**: Como padre, quiero que al convertir un perfil adulto en infantil se oculte su
  contenido no permitido sin borrarlo, por si vuelve a adulto.

---

## 4. Requisitos funcionales (agrupados por núcleo)

### RF-M3-01 — Perfiles compartidos y su gestión

- `EL SISTEMA` (hub) mantiene hasta 5 perfiles con nombre (1–20 caracteres, único), avatar
  predefinido de la nueva colección de diseño y color personalizado con la inicial; no admite
  imágenes propias subidas.
- `EL SISTEMA` gestiona perfiles (crear, editar, cambiar tipo adulto↔infantil, eliminar)
  únicamente desde el escritorio, protegido por el PIN según RF-M3-02.
- `CUANDO` existe más de un perfil, `EL SISTEMA` (cada cliente) muestra el selector al abrir;
  con uno solo entra directo a Inicio.
- `CUANDO` se cambia de perfil en cualquier plataforma, `EL SISTEMA` detiene la reproducción
  en curso y aplica los datos y restricciones del nuevo perfil.
- `EL SISTEMA` impide eliminar el último perfil adulto con mensaje explicativo.
- `CUANDO` se elimina un perfil, `EL SISTEMA` (hub) borra sus datos compartidos y replica la
  baja en todos los clientes, sin afectar a los demás.
- `CUANDO` el hub arranca sin ningún perfil, `EL SISTEMA` exige crear el primer perfil adulto
  desde el escritorio (única plataforma con gestión) antes de operar con datos.
- `EL SISTEMA` guarda el PIN con hash robusto (herencia PBKDF2) y nunca lo muestra ni lo
  registra.

**Hecho cuando:**
- Un perfil creado en el escritorio aparece en Roku y Android sin tocar nada.
- Eliminar un perfil no deja datos huérfanos ni aparece en ningún cliente.
- Con dos o más perfiles, el selector es lo primero que se ve en las 3 plataformas.
- Ningún cliente que no sea el escritorio ofrece crear o editar perfiles.

### RF-M3-02 — PIN parental de la casa

- `EL SISTEMA` (hub) mantiene un único PIN numérico de 4 a 6 dígitos para toda la casa, con su
  código de recuperación de un solo uso mostrado al crearlo.
- `CUANDO` se crea el primer perfil infantil sin PIN, `EL SISTEMA` exige definirlo antes de
  guardar; también puede definirse desde Ajustes sin perfil infantil (protege la configuración).
- `EL SISTEMA` solicita el PIN al entrar a un perfil adulto cuando existe PIN y al menos un
  perfil infantil, y al abrir Ajustes; no lo solicita al entrar al perfil infantil ni al
  cerrar la app; dentro de una sesión adulta ya desbloqueada, alternar entre perfiles adultos
  no vuelve a pedirlo.
- `EL SISTEMA` bloquea los intentos durante 30 segundos tras 5 fallos; después reinicia el
  contador.
- `CUANDO` se cambia o desactiva el PIN, `EL SISTEMA` exige el PIN actual; regenerar el código
  de recuperación también.
- `CUANDO` el usuario olvida el PIN, `EL SISTEMA` lo restablece con el código de recuperación
  de un solo uso.
- `SI` el hub no responde al validar el PIN, `ENTONCES EL SISTEMA` (cliente) usa el último
  estado cacheado del PIN y sus reglas, y no abre configuración protegida en caso de duda.
- `EL SISTEMA` aplica el PIN igual en Windows, Roku y Android (cada plataforma con su
  interacción nativa: teclado, pad numérico o mando).

**Hecho cuando:**
- El mismo PIN vale en las 3 plataformas y el bloqueo de 30 s se aplica en todas.
- Entrar al infantil nunca pide PIN; abrir Ajustes siempre lo pide (con PIN definido).
- El código de recuperación restaure el PIN una vez y quede inservible tras usarse.

### RF-M3-03 — Reglas del perfil infantil

- `EL SISTEMA` (hub) aplica al perfil infantil reglas por etiquetas y listas manuales de
  permitidos y bloqueados; por defecto bloquea Adulto, Terror y Erótico, y el adulto puede
  ajustarlas desde el escritorio con el PIN.
- `EL SISTEMA` aplica la marca manual del usuario prevaleciendo sobre la automática.
- `EL SISTEMA` (hub) filtra el catálogo, la búsqueda, las filas, el hero, las novedades, el
  historial y las fichas del perfil infantil antes de servirlos; en ningún cliente aparece
  contenido bloqueado, "para luego desaparecer".
- `EL SISTEMA` impide al perfil infantil abrir Ajustes, gestionar perfiles o convertirse en
  adulto por sí mismo.
- `CUANDO` un perfil adulto se convierte en infantil, `EL SISTEMA` oculta de su historial,
  favoritos y "Continuar viendo" el contenido no permitido, sin borrarlo; si vuelve a adulto,
  reaparece.

**Hecho cuando:**
- En el perfil infantil no se ve ni un título adulto en ninguna plataforma, con la
  ocultación global activa o inactiva.
- Las listas manuales de permitidos/bloqueados sobreviven a las sincronizaciones.
- Convertir y reconvertir un perfil no pierde ni un dato.

### RF-M3-04 — Ocultación global de contenido adulto

- `EL SISTEMA` (hub) mantiene la ocultación global de contenido adulto como regla de la casa,
  compartida por todos los perfiles adultos y dispositivos.
- `CUANDO` está activa, `EL SISTEMA` oculta el contenido adulto de Inicio, catálogo,
  búsqueda, TV en vivo y fichas en todas las plataformas.
- `EL SISTEMA` nunca aplica esa ocultación ni ninguna otra al perfil infantil de forma parcial:
  ahí el bloqueo es total e independiente.

**Hecho cuando:**
- Activar la ocultación en el escritorio la aplica a la TV y al teléfono al resincronizar datos.
- Un perfil infantil no ve adulto con la regla activa o inactiva.

### RF-M3-05 — Datos personales por perfil (operativos compartidos)

- `EL SISTEMA` (hub) guarda por perfil: favoritos, "me gusta", "Ver después", progreso y
  visto, historial de canales (50) y de búsquedas (10), filas ocultas, colecciones y etiquetas
  manuales, y mapeos EPG manuales.
- `EL SISTEMA` separa estrictamente los datos por perfil: ningún cambio de un perfil aparece
  en otro.
- `CUANDO` dos dispositivos guardan progreso distinto del mismo contenido para el mismo
  perfil, `EL SISTEMA` conserva el registro más reciente; el progreso nunca retrocede.
- `EL SISTEMA` guarda por dispositivo (no por perfil): volumen, preferencias de subtítulos y
  de buffer, tema y acento (cambio frente al MVP, donde el volumen era por perfil).

**Hecho cuando:**
- Pausar en el escritorio y abrir la serie en Roku ofrece reanudar en el punto exacto.
- Los favoritos del perfil son los mismos en las 3 plataformas.
- El volumen y el estilo de subtítulos no cambian al alternar de perfil, solo de dispositivo.

---

## 5. Propuestas de valor añadido (aceptadas vs. descartadas)

| Propuesta | Decisión |
|---|---|
| Perfiles de la casa compartidos por el hub | **Aceptada** |
| Un solo PIN de la casa con código de recuperación | **Aceptada** |
| Gestión de perfiles solo en el escritorio | **Aceptada** |
| Avatares: nuevos diseños predefinidos + color con inicial; sin imágenes subidas | **Aceptada** (la colección nueva es tarea de diseño) |
| Límites y puertas del MVP heredados (5 perfiles, PIN, 5 fallos/30 s) | **Aceptada** |
| Volumen y preferencias de audio/subtítulos por dispositivo (antes por perfil) | **Aceptada** (coherente con "apariencia local") |
| Colección de avatares idéntica a la del MVP (27) | **Descartada**: serán diseños nuevos |

---

## 6. Requisitos no funcionales

| ID | Criterio verificable |
|---|---|
| RNF-M3-01 | El PIN se guarda solo con hash robusto en el hub; ninguna interfaz, registro o exportación lo revela. |
| RNF-M3-02 | El cambio de perfil responde en menos de 1 s en red local y detiene la reproducción anterior de inmediato. |
| RNF-M3-03 | El bloqueo de 30 s tras 5 fallos se aplica por cliente y queda registrado sin exponer datos personales. |
| RNF-M3-04 | El filtrado por reglas del perfil ocurre en el hub al servir datos; ningún cliente recibe contenido bloqueado que deba descartar. |

---

## 7. Casos límite

| ID | Situación | Comportamiento esperado |
|---|---|---|
| E-M3-01 | Nombre de perfil vacío, repetido o fuera de longitud | Se rechaza con mensaje específico. |
| E-M3-02 | Hub caído al validar el PIN | Se usa el último estado cacheado; no se abre configuración protegida en caso de duda. |
| E-M3-03 | PIN y código de recuperación perdidos | Restablecimiento del hub con confirmación reforzada (M8); se avisa la pérdida de ajustes protegidos. |
| E-M3-04 | Perfil infantil intenta abrir Ajustes o gestión de perfiles | Se exige el PIN; si no es adulto, no accede. |
| E-M3-05 | Perfil eliminado mientras lo usa otro dispositivo | La baja se replica; ese dispositivo vuelve al selector. |
| E-M3-06 | Cambio de perfil durante reproducción | La reproducción se detiene y se aplican los datos del nuevo perfil. |
| E-M3-07 | Quinto intento de PIN fallido | Bloqueo de 30 s con cuenta visible; luego reinicio del contador. |
| E-M3-08 | Regla manual sobre un título retirado | La regla queda dormida y reaplica si la entrada vuelve. |
| E-M3-09 | Hub sin perfiles (arranque de cero) | Los clientes muestran estado que remite al escritorio para crear el primer perfil adulto. |
| E-M3-10 | Dos dispositivos cambian el mismo dato del perfil casi a la vez | Gana el más reciente; sin duplicados ni retrocesos. |
| E-M3-11 | Perfil infantil con "me gusta" en contenido permitido | La señal se guarda y alimenta su espacio personal; nunca expone bloqueado. |
| E-M3-12 | Ocultación de adulto activa con reglas infantiles propias | La regla de la casa se aplica a adultos; el infantil sigue con su bloqueo total. |

---

## 8. Fuera de alcance de este módulo

- Contenido del catálogo y su etiquetado automático (M2; aquí solo las reglas de visibilidad).
- Emparejamiento y credenciales de dispositivos (M9).
- Reconciliación profunda de cambios offline (M10; aquí la regla "más reciente gana").
- Panel del hub y diagnóstico (M8).
- Diseño visual de la colección de avatares nueva (documentación de diseño).

---

## 9. Dudas abiertas

1. `[NECESITA ACLARACIÓN]` Número y diseño de los avatares nuevos (tarea de diseño; la spec
   solo exige que exista una colección predefinida).
2. `[NECESITA ACLARACIÓN]` ¿El PIN también protege la apertura de ajustes en el panel del hub
   (propuesto: el panel usa su propia protección, decidida en M8)?
3. `[NECESITA ACLARACIÓN]` ¿El historial de búsquedas se conserva compartido entre
   dispositivos (propuesto: sí, por perfil) o solo local?

---

## 10. Resumen de decisiones del módulo

| Tema | Decisión |
|---|---|
| Perfiles | Hasta 5, de la casa, compartidos por el hub; gestión solo desde el escritorio |
| Avatares | Colección nueva de diseño + color con inicial; sin imágenes propias |
| PIN | Uno para la casa, 4–6 dígitos, hash en hub, código de recuperación de un uso |
| Puertas | PIN a perfil adulto (si hay infantil) y a Ajustes; no al infantil ni al cerrar |
| Bloqueo | 5 fallos → 30 s; sesión adulta desbloqueada no re-pide entre adultos |
| Reglas infantiles | Etiquetas (defecto: Adulto/Terror/Erótico) + listas manuales; manual > automática |
| Adulto | Ocultación global como regla de la casa; infantil siempre bloqueado total |
| Datos por perfil | Favoritos, me gusta, ver después, progreso, historiales, filas ocultas, colecciones |
| Por dispositivo | Volumen, subtítulos, buffer, tema; cambio frente al MVP del volumen por perfil |
| Conflicto | El progreso más reciente gana; nunca retrocede |
