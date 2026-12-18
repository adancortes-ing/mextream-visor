# MeXtream Visor — Módulo M12: Entrega, instalación y actualización

| Campo | Valor |
|---|---|
| Producto | MeXtream Visor |
| Documento | Especificación del módulo M12 |
| Versión | 0.1 |
| Estado | BORRADOR |
| Plataformas | Windows (MSI + updater), Hub (servicio), Roku (modo desarrollador), Android (APK) |
| Herencia | MVP (RF-14/RF-18) y decisiones de M9 (credenciales) y M10 (datos del hub) |

---

## 1. Contexto y objetivo

M12 define cómo llega el producto a cada plataforma y cómo evoluciona. Windows hereda el ciclo
maduro (MSI, updater firmado); el hub se instala como servicio en el servidor con
actualización manual; Roku se entrega por modo desarrollador (la app de reconocimiento es el
primer paquete de la historia del producto); Android por APK a mano. Sin tiendas, sin
distribución pública, con firma propia.

---

## 2. Actores y roles

| Actor | Alcance en este módulo |
|---|---|
| Administrador | Instala y actualiza el hub y las plataformas desde guías reproducibles |
| Usuario de Windows | Instala por MSI con o sin administrador; recibe actualizaciones del cliente |
| Usuario de Roku | Instala por modo desarrollador y actualiza manualmente |
| Usuario de Android | Instala el APK y actualiza manualmente |

---

## 3. Historias de usuario

- **HU-M12-01**: Como dueño, quiero actualizar Windows como siempre (aviso, descarga en
  segundo plano, aplicar al cerrar) sin perder nada.
- **HU-M12-02**: Como administrador, quiero actualizar el hub a mano, con un paquete firmado
  e instrucciones, sin sorpresas ni reinicios automáticos.
- **HU-M12-03**: Como usuario de Roku, quiero instalar y actualizar el canal en modo
  desarrollador sin perder mi configuración.
- **HU-M12-04**: Como usuario de Android, quiero instalar el APK y actualizarlo a mano
  conservando mis datos.

---

## 4. Requisitos funcionales (agrupados por núcleo)

### RF-M12-01 — Cliente Windows

- `EL SISTEMA` (Windows) se distribuye como MSI en dos variantes: por usuario (sin
  administrador) y para todos los usuarios, con accesos y desinstalador, heredando el ciclo
  probado del MVP con la marca MeXtream Visor.
- `EL SISTEMA` comprueba actualizaciones al iniciar (silencioso sin red), descarga en segundo
  plano sin bloquear el uso, y aplica al cerrar o con "Reiniciar y actualizar"; nunca durante
  una reproducción.
- `CUANDO` una actualización falla en descarga o instalación, se conserva la versión actual y
  se permite reintentar.
- `EL SISTEMA` conserva catálogo cacheado, credenciales de cliente y ajustes al actualizar.
- `EL SISTEMA` (desinstalación) conserva por defecto los datos locales y ofrece borrarlos
  opt-in; los datos de la casa viven en el hub y no se tocan.

**Hecho cuando:**
- Las dos variantes de MSI se instalan, arrancan y desinstalan sin perder datos locales.
- Con una versión nueva publicada, el aviso aparece, la descarga no molesta y la aplicación
  ocurre al cerrar.
- Actualizar no toca nada del hub ni de otros dispositivos.

### RF-M12-02 — Servicio del hub

- `EL SISTEMA` (hub) se instala en la máquina del servidor como servicio con arranque
  automático y reinicio tras fallo (M-Base); su paquete va firmado con el esquema propio.
- `EL SISTEMA` (hub) se actualiza **manualmente**: el administrador obtiene el paquete
  firmado, lo verifica y lo aplica siguiendo la guía; sin comprobaciones automáticas ni
  reinicios espontáneos.
- `CUANDO` se actualiza el hub, se conservan la base, los respaldos, las conversiones
  existentes y las credenciales de dispositivos; la emisión de un fallo permite restaurar el
  paquete anterior con la guía.
- `EL SISTEMA` (hub) verifica la firma del paquete antes de aplicar una actualización; un
  paquete sin firma válida no se aplica.
- `EL SISTEMA` (hub) muestra su versión en el panel y en su diagnóstico.

**Hecho cuando:**
- Instalar, actualizar a mano y (si hiciera falta) volver al paquete anterior se hace solo
  con la guía, sin perder datos.
- Un paquete sin firma válida es rechazado con causa clara.
- Tras actualizar, dispositivos, respaldos y conversiones siguen intactos.

### RF-M12-03 — Canal Roku

- `EL SISTEMA` (Roku) se entrega como canal instalado por **modo desarrollador** (sideload),
  sin tienda, con guía de instalación reproducible paso a paso.
- `EL SISTEMA` (Roku) se actualiza instalando manualmente el nuevo paquete, conservando
  emparejamiento, perfiles, favoritos y caché según lo que la plataforma permita (a validar
  con la app de reconocimiento).
- La **app de reconocimiento** es el primer entregable Roku: valida instalación, datos
  persistentes, códecs reales, memoria y guía antes de que exista el canal completo; sus
  resultados alimentan `roku_v1` y este módulo.
- `EL SISTEMA` (Roku) muestra su versión dentro del canal.

**Hecho cuando:**
- La guía permite instalar y actualizar el canal en un dispositivo de prueba sin ayuda.
- Una actualización no desempareja ni borra datos de la casa (viven en el hub).
- La app de reconocimiento entrega su informe de plataforma (códecs, memoria, persistencia).

### RF-M12-04 — App Android

- `EL SISTEMA` (Android) se distribuye como APK instalado a mano (sideload), firmado con el
  esquema propio, sin Play Store.
- `EL SISTEMA` (Android) se actualiza instalando el APK nuevo sobre el anterior, conservando
  emparejamiento, caché y ajustes locales.
- `EL SISTEMA` (Android) muestra su versión en ajustes.

**Hecho cuando:**
- Instalar el APK y actualizar sobre él conserva emparejamiento y caché.
- Un APK sin firma válida no se instala.

### RF-M12-05 — Numeración y canales por plataforma

- `EL SISTEMA` lleva una línea de versiones **independiente por plataforma** (0.1, 0.2...),
  donde cada versión marca los módulos entregados en esa plataforma y el mapa maestro
  registra qué módulos recibió cada una.
- `EL SISTEMA` firma los manifiestos de actualización de Windows con el esquema heredado
  (ECDSA P-256 + SHA-256, clave privada fuera del repositorio, canal estable único); las
  claves son nuevas para MeXtream Visor.
- `EL SISTEMA` mantiene la opción de Authenticode con huella registrada como condición
  adicional del updater (heredada; sin huella se acepta tras verificar hash).

**Hecho cuando:**
- Cada plataforma tiene su número propio y su mapa de módulos claro.
- Ningún manifiesto sin firma válida habilita una actualización.
- La clave privada vive fuera del repositorio, como siempre.

### RF-M12-06 — Guías de entrega

- `EL SISTEMA` incluye por plataforma una guía reproducible: instalación, actualización,
  desinstalación y qué se conserva en cada caso (Windows, hub, Roku, Android).
- `EL SISTEMA` documenta los requisitos del servidor (almacenamiento y CPU para sync y
  remux) junto al paquete del hub.

**Hecho cuando:**
- Cualquier instalación se completa solo con la guía, sin conocimiento previo del proyecto.
- Los requisitos del servidor están por escrito antes de instalar.

---

## 5. Propuestas de valor añadido (aceptadas vs. descartadas)

| Propuesta | Decisión |
|---|---|
| Actualización del hub manual pura | **Aceptada** |
| Esquema de firma ECDSA heredado con claves nuevas | **Aceptada** |
| Numeración independiente por plataforma, avance por módulos | **Aceptada** |
| App de reconocimiento Roku como primer entregable | **Aceptada** (fase 0 de Roku) |
| Tiendas de aplicaciones (Roku o Play Store) | **Descartadas**: todo sideload local |
| Actualización automática del hub con feed | **Descartada**: manual con guía |
| Distribución pública o releases visibles | **Descartada**: repositorio privado del usuario |

---

## 6. Requisitos no funcionales

| ID | Criterio verificable |
|---|---|
| RNF-M12-01 | Ninguna actualización de cliente se aplica durante una reproducción. |
| RNF-M12-02 | Toda actualización conserva los datos definidos por plataforma (cliente: locales; hub: base, respaldos, conversiones, credenciales; Roku/Android: emparejamiento y caché). |
| RNF-M12-03 | Todos los paquetes y manifiestos llevan la firma del esquema propio y la verificación previa. |
| RNF-M12-04 | Cada guía de instalación es ejecutable por una persona no técnica y se verifica de punta a punta una vez por release. |
| RNF-M12-05 | Las versiones de cada plataforma reflejan con exactitud los módulos entregados (trazabilidad con el mapa maestro). |

---

## 7. Casos límite

| ID | Situación | Comportamiento esperado |
|---|---|---|
| E-M12-01 | Fallo de descarga o instalación de actualización (Windows) | Se conserva la versión actual; reintento posible. |
| E-M12-02 | Hub actualizado con paquete defectuoso | La guía permite restaurar el paquete anterior sin perder datos. |
| E-M12-03 | Paquete o manifiesto sin firma válida | Rechazo con causa; nada se aplica. |
| E-M12-04 | Actualización durante reproducción (Windows) | Se difiere al cierre o a confirmación explícita. |
| E-M12-05 | Roku reinstalado desde cero | Re-emparejamiento; los datos de la casa quedan en el hub. |
| E-M12-06 | APK sin firma | El sistema lo rechaza; mensaje claro. |
| E-M12-07 | Versión de cliente más nueva que el hub (o viceversa) | El hub/cliente negocian y avisan de incompatibilidad con acción (actualizar la otra parte). |
| E-M12-08 | Desinstalación del escritorio con borrado opt-in | Solo datos locales; el hub y la casa intactos. |
| E-M12-09 | Per-machine MSI con SmartScreen | Verificación manual pendiente (herencia del MVP, a re-verificar por plataforma nueva). |
| E-M12-10 | Dos plataformas a versiones distintas del mismo módulo | Cada una opera su parte; el mapa maestro evita confusión. |

---

## 8. Fuera de alcance de este módulo

- Tiendas de aplicaciones, distribución pública o firma Authenticode obligatoria.
- CI multiplataforma en Linux (las suites actuales corren en Windows; el retarget es tarea
  de arquitectura).
- Actualización automática del hub (manual con guía).
- Empaquetado del panel como app (es parte del servicio del hub).
- Cambios de versión de ViuStream Pro (el producto antiguo queda congelado).

---

## 9. Dudas abiertas

1. `[NECESITA ACLARACIÓN]` Identificadores de paquete por plataforma (bundle/package id de
   Roku, applicationId de Android): los fija la Arquitecta al crear los proyectos.
2. `[NECESITA ACLARACIÓN]` ¿La app de reconocimiento Roku vive como parte de este repositorio
   o como proyecto aparte? (Propuesto: parte del monorepo, carpeta propia.)

---

## 10. Resumen de decisiones del módulo

| Tema | Decisión |
|---|---|
| Windows | MSI PerUser/PerMachine heredado + updater firmado; datos locales conservados |
| Hub | Servicio instalable; actualización manual con paquete firmado y guía; rollback documentado |
| Roku | Modo desarrollador; app de reconocimiento primero; actualización manual |
| Android | APK firmado a mano; actualización conservando datos |
| Firma | ECDSA P-256 + SHA-256 heredado; claves nuevas; canal estable único |
| Versiones | Línea independiente por plataforma; avance por módulos registrado en el mapa maestro |
| Guías | Reproducibles por plataforma, incluidos requisitos del servidor |
| Tiendas | Descartadas; todo sideload |
