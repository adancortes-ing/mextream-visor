# Fase 25 Hub+Windows (HW-F25) - Actualización y mapa de fases

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M12-05 y las partes de actualización de RF-M12-01 y RF-M12-02

## 1. Decisión de arquitectura

- Cada plataforma lleva su línea de versiones independiente que avanza por fases, nunca por módulos (art. 10 enmendado y RF-M12-05). El mapa maestro (`mapa_fases_maestro.md`) es el registro de módulos incluidos por fase.
- Canal de comprobación y descarga: el repositorio público del proyecto (decisión M12 alineada). Sin conexión, la comprobación se omite en silencio, sin aviso.
- Ninguna actualización se aplica durante una reproducción; la del Hub es manual con guía y espera o detiene de forma segura sync y conversiones en curso (E-M12-11).

## 2. Contratos congelados antes de programar

- `GET /api/v1/updates/check?platform=windows|hub&version=` devuelve `{ available, version, phase, mandatory, notes }` firmado según HW-F24.
- Registro por fase en el mapa maestro: fase, módulos incluidos, versión por plataforma.
- Windows comprueba al iniciar, en silencio y sin interrumpir la reproducción en curso.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub.Core/Updates/Check*`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/Services/UpdateCheck*`

## 4. Comandos exactos

```powershell
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Release
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Release
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet test 01_mextream_windows\tests\MeXtream.Windows.Tests\MeXtream.Windows.Tests.csproj
dotnet format --verify-no-changes 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj
```
Sin migraciones nuevas en esta fase.

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sección 2 (solo lectura): estructura del updater anterior. Sin porteo nuevo en esta fase.

## 6. Resultado ejecutable y checklist manual

Resultado: cada plataforma refleja por fases lo entregado, con actualización segura.

- [ ] Forzar un aviso de versión: Windows lo muestra sin detener una reproducción en curso
- [ ] Sin conexión, el arranque no muestra errores ni esperas
- [ ] El Hub solo se actualiza a mano, esperando o deteniendo sync y conversiones de forma segura
- [ ] El mapa maestro registra la fase nueva con sus módulos incluidos

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M12-05 | Versiones por fases y mapa maestro |
| RF-M12-01 | Comprobación silenciosa en Windows |
| RF-M12-02 | Actualización manual del Hub |
