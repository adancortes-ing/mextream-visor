# Propuesta de enmienda a `constitucion.md` — Hub v1

| Campo | Valor |
|---|---|
| Documento | Propuesta de enmienda a la constitución |
| Identificador | `hub_v1` |
| Estado | BORRADOR |
| Condición | Se fusiona en `constitucion.md` únicamente con autorización expresa del usuario. La constitución vigente sigue mandando hasta entonces. |

## Motivo

La decisión de producto de que un servidor central de la casa (el Hub) sea dueño de los datos
comparte el catálogo, la guía y los datos de usuario entre escritorio y Roku, modifica dos
principios vigentes que se redactaron cuando el producto era solo una app local de Windows:

1. El principio "local primero" (catálogo, perfiles y progreso viven en el equipo).
2. El alcance del stack aprobado, que no contempla un servicio residente ni una base de datos
   central en la red de la casa.

Esta propuesta añade los principios nuevos **sin tocar los 8 principios permanentes existentes**
y deja constancia del cambio de filosofía. Los detalles técnicos (motor de base de datos,
framework del servicio, empaquetado) corresponden a la Arquitecta; aquí solo se aprueba la
dirección de producto.

## Texto propuesto para añadir a `constitucion.md`

### 9. El Hub es el dueño de los datos (enmienda Hub v1)

A partir de `hub_v1`, el producto es un ecosistema: un servicio central en la red local de la
casa (el Hub) es el único dueño del catálogo, la guía, los perfiles y los datos de usuario.
Escritorio y Roku son clientes emparejados del Hub.

- La fuente del proveedor se configura y sincroniza únicamente en el Hub. Las credenciales del
  proveedor no viven en ningún cliente.
- El Hub normaliza el catálogo, calcula sagas, marcas de compatibilidad y novedades una sola
  vez; los clientes reciben el resultado, no lo recalculan.
- El bloque de datos de usuario (perfiles, favoritos, "me gusta", "Ver después", progreso,
  historiales, filas ocultas, PIN y ocultación de adulto) es compartido por perfil entre
  clientes. Tema, idioma, volumen y preferencias de audio/subtítulos quedan por dispositivo.
- Sin Hub, los clientes navegan con su último estado cacheado y pueden conciliar los cambios
  hechos offline; la sincronización y las URLs nuevas de reproducción requieren el Hub.
- El video no pasa por el Hub: los streams van directos del proveedor al cliente.
- El Hub se administra con un panel web servido en la red local; no hay exposición a Internet,
  telemetría ni cuentas en la nube.
- La conversión de formatos (remux) es bajo demanda o manual, solo de contenedor y pista de
  audio; la transcodificación de video queda descartada por diseño.

**Verificación:** ningún cliente guarda credenciales del proveedor; dos clientes ven el mismo
progreso tras reproducir en uno; revocar un dispositivo corta su acceso al instante.

### 10. Alcance de la plataforma servidora (enmienda Hub v1)

El Hub corre como servicio residente y permanente en la máquina del servidor de la casa, junto
a su base de datos central, con arranque y recuperación automáticos. Su administración y su
diagnóstico se hacen desde el panel web del propio Hub. La migración desde el MVP se hace en
arranque de cero (los datos antiguos del escritorio no se importan; se exige exportación previa
de respaldo). El cliente escritorio mantiene su stack vigente (C#/.NET 10, WPF + MVVM,
SQLite local como caché) y se convierte en cliente del Hub sin perder su constitución.

**Verificación:** el servicio sobrevive a un corte de energía sin corromper datos; el panel web
solo responde dentro de la red local.

## Notas para la revisión

- No se eliminan ni renumeran los principios 1–8 vigentes ni sus verificaciones.
- Las referencias a "SQLite local como caché" describen el estado actual del escritorio; el
  motor de la base central y cualquier dependencia nueva requieren la justificación escrita y
  la aprobación que el principio 2 ya exige.
- Los documentos de gobierno quedarían jerarquizados así: constitución → `spec.md` (MVP) →
  `hub_v1_spec.md` (ecosistema central) → `roku_v1_spec.md` y futuras specs de cliente →
  planes y tareas.
