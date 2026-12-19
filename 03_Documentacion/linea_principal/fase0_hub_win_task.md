# Fase 0 Hub+Windows (HW-F00) - Tareas de preparación del servidor

- **Cubre:** habilita RF-M12-02, RF-M9-03 y RF-M10-01 (sin RF de producto)
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`). Esta fase corre en Ubuntu Server 24, no en Windows
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo en esta fase
- **Prerrequisito de ejecución:** el dueño aporta IP/nombre del servidor, subred LAN y usuario SSH (ver plan, sección 8). Ningún secreto se escribe en el repositorio ni en este archivo

## Backend

- [x] **T-BE-01:** Sistema base Ubuntu 24: actualización, NTP activo, usuario de servicio `mextream` sin shell interactiva y directorios `/opt/mextream`, `/etc/mextream`, `/var/lib/mextream` con permisos mínimos. | Cubre: RF-M12-02 | Archivo: `01_mextream_hub/deploy/ubuntu/00-system-base.sh` | Hecho cuando: tras reiniciar, el reloj sigue sincronizado y el usuario `mextream` no puede abrir sesión interactiva
- [x] **T-BE-02:** Runtime ASP.NET Core 10 instalado desde el feed de Microsoft para Ubuntu, sin ninguna aplicación desplegada. | Cubre: RF-M12-02 | Archivo: `01_mextream_hub/deploy/ubuntu/00-system-base.sh` | Hecho cuando: `dotnet --list-runtimes` en el servidor muestra el runtime ASP.NET Core 10
- [x] **T-BE-03:** PostgreSQL del sistema solo en loopback, rol `mextream` y base `mextream` UTF8 con contraseña generada en el servidor y guardada solo en `/etc/mextream/mextream.env` (600). | Cubre: RF-M9-03, arts. 4 y 5 | Archivo: `01_mextream_hub/deploy/ubuntu/01-postgres.sh` y plantilla `01_mextream_hub/deploy/ubuntu/mextream.env.example` (sin valores) | Hecho cuando: `pg_isready -h 127.0.0.1` acepta y la contraseña no existe en el repositorio (0 coincidencias)
- [x] **T-BE-04:** UFW con deny entrante por defecto y solo SSH (22) y futuro HTTPS del Hub (5081) desde la subred LAN. | Cubre: RF-M9-03 | Archivo: `01_mextream_hub/deploy/ubuntu/02-firewall-tls.sh` | Hecho cuando: `ufw status verbose` muestra solo esas reglas de entrada
- [x] **T-BE-05:** Certificado autofirmado del Hub generado en el servidor (SAN con la IP/nombre de la LAN), clave privada solo en el servidor con permisos 600 y huella SHA-256 registrada en esta tarea. | Cubre: RF-M9-03 | Archivo: `01_mextream_hub/deploy/ubuntu/02-firewall-tls.sh` | Hecho cuando: la huella anotada coincide con `openssl x509 -fingerprint -sha256` y ninguna clave está en el repositorio | Huella SHA-256 registrada (2026-12-19): `16:ED:D1:CF:03:B3:EC:4A:73:E6:8F:C0:9C:C9:EB:35:30:65:B4:33:E7:C2:80:BF:3E:FA:1B:73:71:3E:20:85`
- [x] **T-BE-06:** Unidad `mextream-hub.service` instalada y verificada con `systemd-analyze verify`, pero deshabilitada hasta HW-F01, con arranque automático y reinicio tras fallo ya declarados. | Cubre: RF-M12-02 | Archivo: `01_mextream_hub/deploy/ubuntu/mextream-hub.service` | Hecho cuando: la unidad es válida, aparece deshabilitada y apunta a `/opt/mextream/hub/current`
- [x] **T-BE-07:** Script de verificación `03-verify.sh` que reporta versión, reloj, PostgreSQL, UFW, puertos, usuario y huella del certificado, sin imprimir secretos. | Cubre: RF-M12-02, RF-M9-03 | Archivo: `01_mextream_hub/deploy/ubuntu/03-verify.sh` | Hecho cuando: termina en verde en el servidor y su salida no contiene contraseñas ni claves

## Frontend

- [x] **T-FE-01:** Verificación desde el cliente Windows 11: acceso SSH al servidor y escaneo de puertos de la LAN sin alcanzar el 5432. | Cubre: RF-M9-03 | Archivo: sin código; evidencia en esta tarea | Hecho cuando: desde Windows se ve abierto solo SSH y el escaneo no muestra PostgreSQL expuesto a la LAN | Nota de decisión del dueño (2026-12-18): acepta el 5432 preexistente como riesgo heredado porque otros clientes de la LAN requieren conexión directa a PostgreSQL
- [x] **T-FE-02:** Confirmar que en `01_mextream_windows` no existe ninguna credencial, cadena de conexión ni certificado del servidor. | Cubre: art. 5 | Archivo: búsqueda en `01_mextream_windows` | Hecho cuando: la búsqueda da 0 coincidencias de secretos del servidor

## Integración

- [x] **T-INT-01:** Reinicio completo del servidor y repetición de `03-verify.sh` sin tocar nada a mano. | Cubre: RF-M12-02 | Hecho cuando: PostgreSQL y el reloj llegan solos y el Hub sigue sin desplegar (nada escucha aún en el 5081)
- [x] **T-INT-02:** Runbook de ejecución en `01_mextream_hub/deploy/ubuntu/README.md` con el orden de scripts, los datos a aportar y qué hacer si un paso falla. | Cubre: RF-M12-02 | Archivo: `01_mextream_hub/deploy/ubuntu/README.md` | Hecho cuando: otra persona puede repetir la fase solo con ese documento, sin secretos escritos en él
