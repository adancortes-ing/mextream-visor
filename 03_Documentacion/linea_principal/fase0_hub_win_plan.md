# Fase 0 Hub+Windows (HW-F00) - Preparación del servidor Ubuntu

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`; el Hub corre en el servidor, no en Windows
- **Cubre:** sin RF de producto. Habilita RF-M12-02 (servicio en Ubuntu 24), RF-M9-03 (red local estricta) y RF-M10-01 (carpeta propia del servidor). Constitución arts. 2, 4, 5 y 10

## 1. Problema que resuelve y decisión de arquitectura

El Hub no corre en Windows: corre como servicio residente en el servidor local de la casa con **Ubuntu Server 24.04 LTS** (RF-M12-02), y Windows 11 es solo el cliente de escritorio. Antes de HW-F01 (que crea la primera aplicación), esta fase deja el servidor listo y verificado, sin desplegar ninguna app.

- Sistema: Ubuntu Server 24.04 LTS actualizado, hora sincronizada por NTP (las decisiones de recencia de todo el sistema dependen del reloj del servidor).
- Usuario de servicio: `mextream`, de sistema, sin shell de acceso y con hogar en `/var/lib/mextream`. Nada del Hub corre como root ni como el usuario administrador.
- PostgreSQL: el del sistema (Ubuntu 24), escuchando **solo en 127.0.0.1**. Ningún cliente habla con la base de datos: solo el servicio del Hub, en la misma máquina.
- Red: el Hub publicará HTTPS en el puerto **5081** (contrato ya congelado en HW-F01) y solo desde la red local. El certificado se genera en el servidor y su huella SHA-256 es la que los clientes fijan al emparejar (HW-F08).
- systemd: el Hub será un servicio `mextream-hub` con arranque automático tras reinicio y reinicio tras fallo (RF-M12-02). En esta fase se instala y verifica la unidad, pero queda deshabilitada hasta que HW-F01 publique la primera app.
- Runtime: se instala el runtime ASP.NET Core 10 del feed de Microsoft para Ubuntu, sin aplicación todavía.

## 2. Contratos congelados antes de programar

- Sin API y sin tablas todavía. Este es el contrato de infraestructura que HW-F01 consume:
  - Directorios del servidor: `/opt/mextream/hub/releases/<fase>` y enlace `current`; configuración en `/etc/mextream/mextream.env` (permisos 640, grupo `mextream`); TLS en `/etc/mextream/tls/`; datos y respaldos en `/var/lib/mextream/` (`backups/` es la carpeta propia del servidor de RF-M10-01).
  - PostgreSQL: rol `mextream` con login, base `mextream` propiedad del rol, codificación UTF8. La contraseña se genera en el servidor, se guarda solo en `/etc/mextream/mextream.env` (600) y nunca entra al repositorio (`.gitignore` ya excluye `.env`, `.pem`, `.key` y secretos).
  - Red: UFW con denegación entrante por defecto; SSH (22) solo desde la subred LAN; HTTPS del Hub (5081) solo desde la subred LAN; PostgreSQL sin regla LAN (solo loopback).
  - Valores que no se inventan: la IP o nombre del servidor en la LAN, la subred exacta y el usuario administrador SSH los aporta el dueño al ejecutar la fase. En este documento se escriben como `<ip-servidor-lan>` y `<subred-lan>/24`. Se recomienda reserva DHCP para el servidor.
- Scripts versionados en el repositorio: `01_mextream_hub/deploy/ubuntu/` (solo texto: `.sh`, `.service`, `README.md` de ejecución y `mextream.env.example` sin valores). Los secretos generados viven únicamente en el servidor.

## 3. Archivos afectados

- Backend (casi todo): `01_mextream_hub/deploy/ubuntu/00-system-base.sh`, `01-install-postgres.sh`, `02-firewall-tls.sh`, `03-verify.sh`, `mextream-hub.service`, `mextream.env.example`, `README.md`
- En el servidor (fuera del repositorio): `/etc/mextream/`, `/var/lib/mextream/`, `/opt/mextream/hub/`, `/etc/systemd/system/mextream-hub.service`
- Frontend: solo verificación desde el cliente Windows 11 (conectividad y escaneo de puertos). Sin código de cliente en esta fase

## 4. Comandos exactos (bash, en el servidor por SSH)

```bash
sudo bash 01_mextream_hub/deploy/ubuntu/00-system-base.sh
sudo bash 01_mextream_hub/deploy/ubuntu/01-postgres.sh
sudo bash 01_mextream_hub/deploy/ubuntu/02-firewall-tls.sh
systemd-analyze verify /etc/systemd/system/mextream-hub.service
sudo bash 01_mextream_hub/deploy/ubuntu/03-verify.sh
pg_isready -h 127.0.0.1 -p 5432
openssl x509 -in /etc/mextream/tls/fullchain.pem -noout -fingerprint -sha256
```

Lo que hace cada script, en orden: `00` actualiza el sistema, activa NTP, crea el usuario `mextream` y los directorios con permisos, e instala el runtime ASP.NET Core 10. `01` instala y configura PostgreSQL (solo loopback), crea rol y base con contraseña generada en el servidor. `02` aplica UFW (deny entrante, SSH y 5081 solo LAN), genera el certificado autofirmado con SAN de la IP/nombre del servidor e instala la unidad systemd deshabilitada. `03` verifica y reporta: versión de Ubuntu, reloj, PostgreSQL listo, reglas UFW, puertos en escucha, unidad válida y huella del certificado.

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md` antes de diseñar. Esta fase **no porta código** del proyecto anterior: no hay pieza de la sección 1 aplicable a infraestructura de servidor.

## 6. Resultado ejecutable y checklist manual

Resultado: servidor Ubuntu listo y verificado, sin ninguna app desplegada. El Hub todavía no escucha en el 5081: eso llega en HW-F01.

- [ ] `03-verify.sh` termina sin errores y `pg_isready` responde aceptando conexiones en loopback
- [ ] Desde Windows 11: por SSH se entra al servidor y un escaneo de puertos de la LAN muestra solo SSH abierto antes de HW-F01; el 5432 no es alcanzable desde la LAN
- [ ] `ufw status` muestra deny entrante y solo SSH/5081 desde la subred LAN
- [ ] Reiniciar el servidor: PostgreSQL arranca solo, la hora sigue sincronizada y el usuario `mextream` no puede iniciar sesión interactiva
- [ ] La huella SHA-256 del certificado queda registrada en la tarea de la fase (sin secretos) para HW-F08
- [ ] Buscar en el repositorio: ninguna contraseña, clave ni certificado (0 coincidencias)

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M12-02 | Base del servicio en Ubuntu 24: systemd, runtime y directorios |
| RF-M9-03 | Red local estricta: UFW solo LAN, PostgreSQL en loopback |
| RF-M10-01 | `/var/lib/mextream/backups/` como carpeta propia del servidor |
| Arts. 2, 4, 5 y 10 | Stack del Hub solo en el servidor; credenciales nunca en clientes |

## 8. Datos del dueño pendientes para ejecutar (no bloquean este plan)

- IP o nombre del servidor en la LAN y subred exacta (se recomienda reserva DHCP).
- Usuario administrador SSH ya existente en el servidor y si el equipo es instalación limpia o ya presta otros servicios (fueron a respetar).
- Espacio en disco disponible para `/var/lib/mextream` (catálogo, respaldos y, después, conversiones).
- Si se aceptan actualizaciones de seguridad automáticas y reinicios sin presencia.
