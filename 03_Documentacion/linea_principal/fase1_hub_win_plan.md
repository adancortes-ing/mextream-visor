# Fase 1 Hub+Windows (HW-F01) - Cimientos

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas, AGENTS.md sección 5)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M0-01, RF-M0-02. Base de constitución arts. 2 y 3
- **Prerrequisito:** HW-F00 cerrada (servidor Ubuntu Server 24 preparado, PostgreSQL y unidad `mextream-hub` listos)
- **Dónde corre cada cosa:** el Hub, PostgreSQL y su panel corren en el servidor de la casa con **Ubuntu Server 24** como servicio `systemd`. El cliente WPF corre en **Windows 11**. Son dos sistemas operativos distintos: ningún comando del Hub de esta fase se ejecuta en Windows salvo la publicación cruzada indicada abajo

## 1. Decisión de arquitectura

- Hub (Ubuntu Server 24): ASP.NET Core (.NET 10) como servicio `systemd` + PostgreSQL en el mismo servidor. Razón: un solo proceso sirve la API y el panel web en la red local, y el runtime .NET tiene soporte oficial para Ubuntu 24 LTS. Descartado: contenedor como única vía en esta fase (la unidad systemd de HW-F00 ya es el contrato de servicio; el contenedor puede evaluarse después sin cambiar contratos).
- Windows 11: WPF + MVVM (.NET 10), solo cliente de escritorio. Núcleo de dominio separado por proyecto en cada plataforma (art. 3), sin referencias a UI ni a red. Que ambos proyectos usen .NET no significa que corran en el mismo sistema operativo: el Hub se publica para `linux-x64` y el cliente, para Windows.
- Acceso a datos del Hub: EF Core + Npgsql, migraciones versionadas en `Migrations/`.
- Identidad visual provisional: tokens oscuros únicos (fondo profundo, superficie elevada, acento de marca único, texto principal/secundario) declarados en `ThemeTokens`; la guía visual definitiva del dueño sustituye valores sin tocar contratos. Sin tema claro (RF-M0-01).

## 2. Contratos congelados antes de programar

- Base API: `https://<hub-en-lan>:5081/api/v1`, JSON camelCase, `Authorization: Bearer <token>` salvo endpoints públicos marcados.
- Error único: `{ "code", "message", "action", "traceId" }` (art. 8): causa legible y acción posible, nunca texto técnico crudo.
- Salud: `GET /api/v1/health` público, responde `{ status: "ok", serverTimeUtc }`. Hora del servidor en cabecera `X-Server-Time` (la recencia la decide el servidor, RF-M10-02).
- BD PostgreSQL esquema v1: `schema_migrations` (id, aplicada_en), creada por las migraciones EF Core que el servicio aplica al arrancar en el servidor. Sin tablas de dominio en esta fase.
- Configuración solo en el servidor: `/etc/mextream/mextream.env` (puerto 5081, cadena a `127.0.0.1`, carpeta de datos `/var/lib/mextream`), creada en HW-F00. Ninguna credencial en clientes (art. 5). La publicación va a `/opt/mextream/hub/releases/fase1` y el servicio ejecuta el enlace `current`.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub/`, `01_mextream_hub/src/MeXtream.Hub.Core/`, `01_mextream_hub/tests/MeXtream.Hub.Tests/`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/` (proyecto WPF + ViewModels), `01_mextream_windows/tests/MeXtream.Windows.Tests/`

## 4. Comandos exactos

En la máquina de desarrollo Windows 11 (compila, prueba y publica el Hub para Linux):

```powershell
dotnet restore 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj
dotnet restore 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Debug
dotnet test 01_mextream_windows\tests\MeXtream.Windows.Tests\MeXtream.Windows.Tests.csproj
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet publish 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Release -r linux-x64 --self-contained false -o 01_mextream_hub\publish\linux-x64
dotnet format --verify-no-changes 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
dotnet format --verify-no-changes 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj
```

En el servidor Ubuntu (bash, por SSH; instala la publicación y activa el servicio de HW-F00):

```bash
sudo install -d -o mextream -g mextream /opt/mextream/hub/releases/fase1
sudo rsync -a --delete 01_mextream_hub/publish/linux-x64/ /opt/mextream/hub/releases/fase1/
sudo ln -sfn /opt/mextream/hub/releases/fase1 /opt/mextream/hub/current
sudo systemctl daemon-reload
sudo systemctl enable --now mextream-hub
curl --cacert /etc/mextream/tls/fullchain.pem https://127.0.0.1:5081/api/v1/health
```

Las migraciones EF Core se aplican solas al arrancar el servicio contra el PostgreSQL local preparado en HW-F00: no se ejecuta ningún comando de `dotnet ef` en el servidor.

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md` antes de diseñar. En esta fase no se porta ninguna pieza; todo lo demás del proyecto anterior es solo lectura.

## 6. Resultado ejecutable y checklist manual

Resultado: el Hub arranca como servicio en Ubuntu y responde en la LAN; Windows 11 abre una ventana vacía en español y tema oscuro.

- [x] Abrir Windows 11: ventana oscura, sin un solo texto en otro idioma ni selector de idioma
- [x] Desde otro equipo de la casa, `GET /api/v1/health` contra el servidor Ubuntu responde `ok`
- [x] Reiniciar el servidor Ubuntu (el servicio vuelve solo) y el cliente Windows, y repetir sin errores
- [x] Confirmar que no existe ningún tema claro activable

## 7. Trazabilidad

| RF       | Componente                                                    |
| -------- | ------------------------------------------------------------- |
| RF-M0-01 | ThemeTokens en Windows y variables del panel futuro           |
| RF-M0-02 | Recursos .resx solo en español; formateo regional del sistema |
