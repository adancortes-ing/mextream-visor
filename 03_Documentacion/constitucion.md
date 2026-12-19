# constitucion.md — MeXtream Visor

Reglas permanentes del proyecto. Si una práctica contradice este documento, se corrige la
práctica, no la constitución. Cambiar un principio exige decisión explícita del dueño del
producto y actualizar la documentación que lo cite.

Jerarquía de gobierno: esta constitución → `03_Documentacion/m*_spec.md` (el qué, por
módulo) → planes y tareas técnicos (el cómo) → código.

> ESTADO: APROBADO — aprobado por el dueño del producto el 2026-12-18.

## 1. La especificación es la ley

Nada se implementa sin un requisito que lo respalde en una especificación de módulo
(`m0`–`m12`). Si el código contradice la spec, se corrige el código o se actualiza la spec
antes de continuar. Lo nuevo nace como requisito nuevo; los identificadores no se renumeran
ni se borran criterios.
**Verificación:** todo cambio cita su requisito; no hay funciones sin requisito; los IDs
son estables.

## 2. Stack mínimo y aprobado por plataforma

Cada plataforma declara su stack y no crece sin control:

- **Windows:** C#/.NET, WPF + MVVM, libmpv para reproducción y SQLite + FTS5 como caché
  local del cliente.
- **Hub:** base de datos central PostgreSQL, servicio residente en la red de la casa.
- **Roku:** plataforma nativa del sistema (BrightScript/SceneGraph).
- **Android:** aplicación nativa para teléfono y tablet.

Sin capas, frameworks ni abstracciones especulativas. Ninguna dependencia nueva sin
justificación escrita y aprobación. El detalle exacto del stack del Hub, Roku y Android lo
aprueba la Arquitecta por escrito antes de iniciar la plataforma.
**Verificación:** el grafo de proyectos y paquetes coincide con la lista aprobada.

## 3. El núcleo no sabe de la interfaz

La lógica de dominio vive separada de toda plataforma: no referencia frameworks de interfaz,
de base de datos ni de reproducción. Los clientes (Windows, Roku, Android) y el Hub solo
componen e implementan las interfaces del núcleo. Dependencias por constructor, sin service
locator.
**Verificación:** el núcleo compila aislado y sus reglas se prueban sin UI ni red.

## 4. El Hub es el dueño de los datos

Un servidor central de la casa es el único dueño del catálogo, la guía, los perfiles y los
datos de usuario. Los dispositivos son clientes emparejados que navegan con su caché del
último estado. El Hub atiende una sola fuente del proveedor y sincroniza desde un único
punto. El video del proveedor no pasa por el Hub: los streams van directos del proveedor
al cliente. Excepción acotada — Decisión del dueño (2026-12-18): los archivos ya
convertidos por el remux (M11) los sirve el Hub al cliente, únicamente dentro de la red
local; para todo lo demás el video nunca intermedia el Hub.
**Verificación:** dos clientes ven el mismo progreso tras reproducir en uno; nadie más que
el Hub sincroniza contra el proveedor.

## 5. Los datos de la casa no se filtran

Cero telemetría y cero envío de datos a terceros; el único interlocutor externo es el
proveedor de la fuente. Las credenciales del proveedor viven únicamente en el Hub. El PIN
parental se guarda solo con hash robusto. Ningún secreto aparece en interfaz, registros,
diagnóstico ni exportaciones. El servicio del Hub se restringe a la red local y no abre
acceso desde Internet.
**Verificación:** buscar credenciales, PIN o tokens en registros y exportaciones da
0 coincidencias; el Hub no responde desde fuera de la red local.

## 6. Dos niveles de verificación

**Nivel automatizado:** las pruebas corren solas. No dependen de red, de credenciales reales,
del proveedor ni de un dispositivo físico: corren en una máquina limpia y desconectada, con
dobles escritos a mano y fixtures saneados.

**Nivel de realidad:** la verdad del proveedor y de cada plataforma se verifica en rondas de
verificación manual con la cuenta real del dueño del producto, dirigidas y documentadas para
que desarrollo y calidad trabajen contra el mundo real (formatos, sincronías, guía, límites
de conexiones). Esas rondas nunca se automatizan y ninguna credencial entra al código, a los
registros ni a la configuración del repositorio.

La interfaz y las plataformas físicas se verifican a mano con guías reproducibles.
**Verificación:** la suite completa en verde sin conexión y sin configuración externa; cada
ronda de verificación con la fuente real queda documentada; ninguna credencial vive en el
repositorio.

## 7. Un idioma por capa

Código, APIs y nombres de archivo en inglés; documentación, comentarios y especificaciones
en español; textos de interfaz solo en español y nunca dentro del código (respetando los
mínimos de accesibilidad y localización de cada plataforma).
**Verificación:** no hay literales de interfaz en código; toda la interfaz habla español.

## 8. Los fallos se explican, no se esconden

`Result` para errores esperados y excepciones solo para lo inesperado. Sin `catch` vacíos.
Todo error tiene causa legible y una acción posible; nunca mensajes técnicos crudos al
usuario.
**Verificación:** cada ruta de error muestra causa y acción; ningún `catch` vacío.

## 9. Nada se cierra en rojo

Orden obligatorio por plataforma: formatear → compilar → probar. Un cambio se cierra con
código, pruebas, documentación y actualización de la memoria del proyecto. Sin `amend`,
`rebase`, `push` ni etiquetas sin pedirlo explícitamente.
**Verificación:** build y pruebas verdes; documentos y memoria al día en el mismo cambio.

## 10. La entrega es local

Nada se distribuye por tiendas de aplicaciones: Windows por instalador propio, el Hub como
servicio instalable, Roku por modo desarrollador y Android por paquete directo, todo firmado
con el esquema de firma del proyecto (clave privada fuera del repositorio). Cada plataforma
lleva una línea de versiones independiente que avanza por fases, registradas en el mapa
maestro (módulo = unidad de especificación M0–M12; fase = etapa de implementación del plan
de la Arquitecta; enmienda — Decisión del dueño 2026-12-18). Ninguna actualización se aplica
durante una reproducción ni pierde datos; la
actualización del Hub es manual con guía.
**Verificación:** cada guía de instalación se ejecuta de punta a punta sin ayuda; ninguna
actualización toca los datos definidos para conservarse.
