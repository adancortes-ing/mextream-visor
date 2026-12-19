# Puente técnico — Cantera de reutilización de ViuStream Pro

Este documento es la **única puerta autorizada** entre MeXtream Visor y el proyecto anterior
(`E:\CorLogic\Desarrollo de Software\ViuStream Pro`). ViuStream Pro no es la referencia del
producto: es una **cantera de piezas probadas**. Este archivo dice qué se mina, qué se mira
y qué está prohibido arrastrar.

## 0. Reglas de la cantera (obligatorias para todo el equipo)

1. **La ley es el monorepo nuevo.** La constitución y las specs `m0`–`m12` mandan. Este
   puente no las modifica: solo indica de dónde venir a buscar piezas.
2. **Copiar solo lo listado.** Cada pieza en la sección "Cópia de aquí" está autorizada para
   portarse con adaptación mínima. Todo lo demás del proyecto anterior es material de
   **lectura**, no de copia.
3. **Mirar antes de inventar.** Antes de diseñar cualquier funcionalidad que exista en el
   proyecto anterior, el desarrollador debe leer cómo se implementó (función o requisito
   concreto) y anotar en su tarea qué aprendió o descartó. El objetivo es entender el
   comportamiento, no reutilizar la forma.
4. **Cita obligatoria en el código.** Toda pieza portada lleva un comentario de encabezado
   con su origen: `// Ported from ViuStream Pro: <ruta del archivo>`. La tarea en el plan
   cita el mismo origen. Así queda evidencia explícita de cada préstamo.
5. **Nada fuera de la lista sin pregunta.** Si una pieza no está listada y parece útil, se
   consulta a la Arquitecta antes de portarla; la Arquitecta añade la pieza a este documento
   o la rechaza con causa.
6. **Las reglas de la constitución aplican a lo portado.** Una pieza que no quepa en el
   artículo 3 (núcleo sin plataforma) o el 2 (stack aprobado) se adapta o no se porta.

## 1. Cópia de aquí (piezas autorizadas para portar)

Estas piezas están probadas, tienen pruebas y responden a requisitos vigentes en las specs
nuevas. Rutas relativas a `ViuStream Pro/01_viustream_pro/`.

| Pieza | Dónde vive | Sirve a | Notas de porteo |
|---|---|---|---|
| Catálogo canónico de sagas (`sagas.json`, 274 entradas) y su matcher | `ViuStream.Core/Assets/Sagas/sagas.json`; `Logic/Sagas/*` | M2, M7 | Portar como dato + matcher; **congelado**, con ajustes de usuario |
| Reglas de ruido de títulos (`title-noise.json`) y `TitleCleaner` | `ViuStream.Core/Assets/Titles/`; `Logic/Titles/` | M2 | Portar tal cual; idempotente, no recorta el centro |
| Normalizadores (título, año, calidad, contenedor, orden A–Z) | `Logic/Normalization/*` | M2 | Base de toda la presentación del catálogo |
| Higiene de género y nota (`GenreHygiene`) | `Logic/Catalog/` | M2 | Portar como saneo en la frontera única del Hub; nunca por superficie |
| Clientes de fuente Xtream y M3U (conexión, parseo streaming, clasificación) | `Data/Networking/Xtream*`, `Data/Networking/M3u*`; `Core/Parsing/*` | M1, M4 | El Hub los hereda; las credenciales pasan a vivir solo en el Hub |
| Algoritmo de descubrimiento de guías (`guides-v5`) y parser XMLTV | `UseCases/Epg*`; `Data/Networking/Xmltv*`; `Core/Parsing/XmltvParser` | M4 | Es el método propio de guía (el proveedor no entrega EPG); corre en el Hub |
| Ranking de mapeo EPG y conversión de zonas horarias | `Logic/Epg/*` | M4 | Prioridades 100/60/40/30/25 heredadas |
| Ciclo de sincronización (generaciones, lotes, novedades, retención) | `UseCases/SyncCatalogHandler`; `Data/Persistence` (patrón) | M1 | Portar el patrón y las reglas; el destino de los datos es el Hub |
| Opciones y envoltorio de libmpv (hwdec, buffers 5/20/60 s, tone mapping, pistas) | `ViuStream.Playback.Mpv/*` | M5 (Windows) | Solo Windows; el patrón de opciones guía a Android |
| Políticas de reproducción (reanudación >2 %/>2 min, visto 90 %, guardado 5 s) | `Logic/Playback/*` | M5 | Valores heredados y aprobados en M5 |
| Verificación de firmas (ECDSA P-256 + SHA-256 del manifiesto) | `Logic/Updates/*`; `ViuStream.Signing` | M12 | Claves nuevas para MeXtream; esquema igual |
| Reglas de fuentes (identidad SHA-256, errores HTTP tipados, validación de cuenta) | `Logic/Sources/*` | M1 | La validación tolerante de cuenta se hereda |
| Esquema de exportación sin secretos y saneado | `Logic/Contracts/Export`; `Data/Backup/ExportSanitizer` | M10 | Portar el patrón; la superficie ahora es el panel |

## 2. Mira cómo se hizo (lectura obligatoria antes de diseñar)

Funciones y requisitos cuya implementación anterior enseña mucho; se lee, se comenta en la
tarea, y el diseño nuevo se hace libre:

| Tema | Dónde leer | Lección esperada |
|---|---|---|
| Contrato de arranque con splash por etapas | `Reportes/arranque.md`; `Desktop/Services/StartupProgressTracker` | Por qué M0 exige shell completo antes de retirar el splash |
| Similares y su caché de señales (0.6) | `Data/Persistence/Queries/SimilarService`; `v0-6_spec.md` | Señales, pesos e invalidación; el cálculo ahora vive en el Hub |
| Filas editoriales y descubrimiento | `Logic/Catalog/Discovery*`; `HeroSelector` | Semillas y muestreo; la semilla diaria de M7 los sustituye |
| Pantalla de TV y enriquecimiento de canales | `Desktop/ViewModels/LiveTv*` | Layout 3 zonas y límites de conexión (sin pantalla dividida: queda fuera) |
| Control parental y PIN | `UseCases/ParentalService`; `PinPolicy`, `PinHasher` | Puertas y bloqueo 30 s; ahora verificados contra el Hub |
| Estructura del instalador y updater | `installer/*.ps1`; `Reportes/releasing.md` | Pipeline MSI y firma; se re-escribe para MeXtream |
| Matriz de pruebas manuales por fase | `Testing/pruebas_beta_v1.md` | Plantilla para las rondas de realidad del artículo 6 |

## 3. Prohibido arrastrar (defectos conocidos del proyecto anterior)

Ninguna de estas prácticas entra a MeXtream Visor, aunque el código anterior las contenga:

1. **Higiene de datos por superficie.** Sanear género/nota en cada punto de lectura. Falló
   dos veces (olvidos O1 y O3). En MeXtream: saneo único en la frontera del Hub (M2).
2. **ViewModels y repositorios monolíticos** (1.300–1.800 líneas): `TitleDetailsViewModel`,
   `CatalogQueryService`, `UserDataRepository`, `CollectionRepository`. El nuevo código se
   escribe en piezas pequeñas por responsabilidad.
3. **Caminos heredados vivos** (como `LoadSimilarLegacyAsync`): dos rutas para lo mismo es
   deuda inmediata. Una sola ruta por comportamiento.
4. **Trabajo síncrono en hilo de interfaz** (el incidente de ~10 s de la ficha): todo acceso
   a datos y red es asíncrono fuera de la UI.
5. **Matrices de compatibilidad hardcodeadas** a un solo reproductor: la matriz por
   plataforma es declarativa (M2).
6. **Secretos acoplados a Windows** (DPAPI): el Hub usa el almacén seguro que la Arquitecta
   apruebe; `DpapiSecretStore` no se porta al servidor.
7. **Esquema sin índices de soporte** (p. ej. `title_group_members.title_uid`): todo acceso
   frecuente lleva su índice desde la migración, no después.
8. **Reconstrucción total de índices de búsqueda por sync**: el índice del Hub se mantiene
   incremental o se justifica el costo por escrito.
9. **Tests de timing con umbral absoluto** como red de seguridad principal: los flacos de
   timing (4 conocidos) se sustituyen por mediciones estables por ensamblado.
10. **Cifrado o rutas con semántica de escritorio en el servidor** (`%LocalAppData%`,
    registro de Windows): el Hub usa rutas y configuración de servicio.

## 4. Dónde profundizar (solo lectura)

- Análisis completo del código anterior:
  `ViuStream Pro/03_Documentacion/analisis_funcional_windows_roku_hub.md`
- Dictamen de estructura: `ViuStream Pro/03_Documentacion/auditoria_tecnica_arquitectura.md`
- Dictamen de calidad: `ViuStream Pro/03_Documentacion/auditoria_tecnica_qa.md`
- Specs históricas del MVP: `ViuStream Pro/03_Documentacion/sdd/spec.md` y `spec_v2.md`

Esos documentos son **insumo orientativo**, no norma (decisión del dueño del producto).
La norma de MeXtream Visor vive en este repositorio.

## 5. Vigencia

Este puente existe para la construcción inicial del ecosistema. Cuando las plataformas
estén alineadas con sus specs y sin piezas pendientes de portear, la Arquitecta propone su
retiro o su reducción a una nota de origen en el repositorio. El puente no sobrevive a la
obra: al final, MeXtream Visor debe poder explicarse solo.
