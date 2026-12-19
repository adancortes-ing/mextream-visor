# Fase 1 Hub+Windows (HW-F01) - Cimientos

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas, AGENTS.md sección 5)
- **Línea:** Principal. Hub y Windows mergean a `main`
- **Cubre:** RF-M0-01, RF-M0-02. Base de constitución arts. 2 y 3

## 1. Decisión de arquitectura

- Hub: ASP.NET Core (.NET 10) servicio residente + PostgreSQL. Razón: mismo stack que Windows, panel web integrado sin segundo runtime. Descartado: servicio en otro lenguaje (duplicaría cadena de herramientas).
- Windows: WPF + MVVM (.NET 10). Núcleo de dominio separado por proyecto en cada plataforma (art. 3), sin referencias a UI ni a red.
- Acceso a datos del Hub: EF Core + Npgsql, migraciones versionadas en `Migrations/`.
- Identidad visual provisional: tokens oscuros únicos (fondo profundo, superficie elevada, acento de marca único, texto principal/secundario) declarados en `ThemeTokens`; la guía visual definitiva del dueño sustituye valores sin tocar contratos. Sin tema claro (RF-M0-01).

## 2. Contratos congelados antes de programar

- Base API: `https://<hub-en-lan>:5081/api/v1`, JSON camelCase, `Authorization: Bearer <token>` salvo endpoints públicos marcados.
- Error único: `{ "code", "message", "action", "traceId" }` (art. 8): causa legible y acción posible, nunca texto técnico crudo.
- Salud: `GET /api/v1/health` público, responde `{ status: "ok", serverTimeUtc }`. Hora del servidor en cabecera `X-Server-Time` (la recencia la decide el servidor, RF-M10-02).
- BD PostgreSQL esquema v1: `schema_migrations` (id, aplicada_en). Sin tablas de dominio en esta fase.
- Configuración solo en el Hub: puerto, cadena PostgreSQL y carpeta de datos del servidor. Ninguna credencial en clientes (art. 5).

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub/`, `01_mextream_hub/src/MeXtream.Hub.Core/`, `01_mextream_hub/tests/MeXtream.Hub.Tests/`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/` (proyecto WPF + ViewModels), `01_mextream_windows/tests/MeXtream.Windows.Tests/`

## 4. Comandos exactos

```powershell
dotnet restore 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
dotnet restore 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet test 01_mextream_windows\tests\MeXtream.Windows.Tests\MeXtream.Windows.Tests.csproj
dotnet format --verify-no-changes 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
dotnet format --verify-no-changes 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md` antes de diseñar. En esta fase no se porta ninguna pieza; todo lo demás del proyecto anterior es solo lectura.

## 6. Resultado ejecutable y checklist manual

Resultado: Hub arranca y responde en la LAN; Windows abre ventana vacía en español y tema oscuro.

- [ ] Abrir Windows: ventana oscura, sin un solo texto en otro idioma ni selector de idioma
- [ ] Desde otro equipo de la casa, `GET /api/v1/health` responde `ok`
- [ ] Reiniciar ambos procesos y repetir sin errores
- [ ] Confirmar que no existe ningún tema claro activable

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M0-01 | ThemeTokens en Windows y variables del panel futuro |
| RF-M0-02 | Recursos .resx solo en español; formateo regional del sistema |
