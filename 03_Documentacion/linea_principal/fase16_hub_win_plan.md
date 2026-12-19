# Fase 16 Hub+Windows (HW-F16) - Inicio editorial

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M7-01, RF-M7-03, RF-M7-04

## 1. Decisión de arquitectura

- El Hub compone la editorial completa de Inicio sobre la base de HW-F09: orden fijo de bloques, rotación de filas de saga y género por semilla diaria y novedades de la última sync.
- La configuración de filas (0 a 8 por tipo) persiste por perfil en el Hub; Windows solo la edita.

## 2. Contratos congelados antes de programar

- `GET /api/v1/home/editorial?profileId=` extiende el contrato de HW-F09 con `dailyPick` y filas rotadas con su `rotationSeed`.
- `PUT /api/v1/profiles/{id}/home-config` ya congelado en HW-F09; esta fase solo lo consume.
- BD: sin cambios.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub.Core/Discovery/Editorial*`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/Views/Home*`

## 4. Comandos exactos

```powershell
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet test 01_mextream_windows\tests\MeXtream.Windows.Tests\MeXtream.Windows.Tests.csproj
dotnet format --verify-no-changes 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
```
Sin migraciones nuevas en esta fase.

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sección 2 (solo lectura): filas editoriales y descubrimiento, semillas y muestreo. Sin porteo.

## 6. Resultado ejecutable y checklist manual

Resultado: Inicio editorial completo servido por el Hub.

- [ ] El orden de bloques se respeta: hero, continuar si hay, novedades si hay, fila diaria, sagas y géneros
- [ ] La rotación cambia las filas visibles con la semilla del día, no en cada arranque
- [ ] Quitar una fila a 0 la elimina sin hueco y persiste por perfil
- [ ] Ningún título bloqueado aparece en el bloque diario

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M7-01 | Composición editorial del Hub |
| RF-M7-03 | Rotación de filas por semilla diaria |
| RF-M7-04 | Fila de novedades tras sync con cambios |
