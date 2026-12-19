# Fase 23 Hub+Windows (HW-F23) - Remux: cola y espacio

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M11-03, RF-M11-05, RF-M11-06

## 1. Decisión de arquitectura

- Cola única compartida: escritorio por título y panel por título o saga encolan en la misma cola del Hub (decisión del dueño en M11).
- Cota de espacio fija: 15 GB mínimo, 50 GB por defecto, 80 GB máximo; nunca sin límite. La limpieza elimina primero los nunca reproducidos ordenados por fecha de conversión, del más antiguo al más nuevo.
- Interrupciones con estado explicable: trabajo en curso sobrevive a reinicios del Hub retomando o reagendando de forma segura.

## 2. Contratos congelados antes de programar

- `POST /api/v1/remux/convert` acepta `{ itemRefs[] }` o `{ sagaId }` desde escritorio o panel.
- `GET /api/v1/remux/queue` devuelve los trabajos en orden con su posición.
- `PUT /api/v1/admin/remux/quota` `{ quotaGb }` valida el rango 15 a 80 y rechaza el resto.
- BD: `remux_settings(quota_gb)` una fila; la limpieza se apoya en `remux_files.converted_at` y el último acceso registrado.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub.Core/Remux/Queue*`, `Remux/Quota*`
- Frontend: `01_mextream_windows/src/MeXtream.Windows/Views/ItemDetail*` y panel en HW-F18

## 4. Comandos exactos

```powershell
dotnet ef migrations add Phase23RemuxQuota --project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj --startup-project 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
dotnet build 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Debug
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Debug
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet format --verify-no-changes 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sin piezas de la sección 1 en esta fase.

## 6. Resultado ejecutable y checklist manual

Resultado: cola única con cotas y limpieza predecible.

- [ ] Encolar por título desde Windows y por saga desde el panel: ambos avanzan en la misma cola
- [ ] Intentar poner la cota en 10 GB o sin límite: el Hub la rechaza explicando el rango
- [ ] Superar la cota con títulos nunca reproducidos: sale primero el de conversión más antigua
- [ ] Reiniciar el Hub a mitad de una conversión: el trabajo se retoma o se reagenda sin romper el título

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M11-03 | Cola única escritorio y panel |
| RF-M11-05 | Cota 15/50/80 GB y limpieza por fecha de conversión |
| RF-M11-06 | Interrupciones con estado seguro |
