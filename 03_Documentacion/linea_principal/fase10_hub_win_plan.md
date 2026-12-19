# Fase 10 Hub+Windows (HW-F10) - Fichas y colecciones

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M5-01, RF-M2-06

## 1. Decisión de arquitectura

- La ficha se compone en el Hub (sinopsis, reparto si viene, marca de compatibilidad, similares llegan en HW-F17); Windows presenta y dispara acciones de usuario.
- Colecciones y etiquetas personales viven en `user_data` del perfil (HW-F07), sin tabla nueva de biblioteca.

## 2. Contratos congelados antes de programar

- `GET /api/v1/catalog/items/{providerItemId}` devuelve la ficha completa del título, ya filtrada por perfil.
- `POST /api/v1/user-items/{itemRef}/toggle` con `{ kind: favorite|like|watchlater|collection|tag, value }` devuelve el estado resultante actualizado.
- BD: sin cambios. Todo va a `user_data` con `updated_at_server`.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub.Core/Catalog/ItemDetail*`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/Views/ItemDetail*`

## 4. Comandos exactos

```powershell
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet test 01_mextream_windows\tests\MeXtream.Windows.Tests\MeXtream.Windows.Tests.csproj
dotnet format --verify-no-changes 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj
```
Sin migraciones nuevas en esta fase.

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sección 2 (solo lectura): similares y su caché de señales. Sin porteo en esta fase.

## 6. Resultado ejecutable y checklist manual

Resultado: ficha completa de películas y series con acciones personales funcionando.

- [ ] Abrir una película y una serie con su información y episodios si aplica
- [ ] Marcar favorito, me gusta y ver después: el estado persiste al reabrir la ficha
- [ ] Un título sin imagen muestra respaldo legible con iniciales, sin huecos

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M5-01 | Ficha compuesta por el Hub |
| RF-M2-06 | Colecciones y etiquetas en `user_data` |
