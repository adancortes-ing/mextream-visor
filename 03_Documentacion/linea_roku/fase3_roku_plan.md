# Fase 3 Roku (R-F03) - Catálogo y fichas

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Roku, rama `dev/roku`, sin merge a `main`
- **Mapa:** R-F03. **Cubre:** RF-M5-01 (parte Roku), RF-M2-03 (presentación)

## 1. Decisión de arquitectura

- El canal presenta el catálogo ya normalizado y con su marca de compatibilidad (contratos HW-F05 y HW-F06); no recalcula nada.
- Navegación por filas con foco visible y listas paginadas por demanda del Hub, para no saturar la memoria del dispositivo (la memoria real se conoce desde R-F00).

## 2. Contratos congelados antes de programar

- Consume `GET /api/v1/catalog/items` y `GET /api/v1/catalog/items/{id}` con `compatibility` por plataforma de HW-F06.
- La marca de no compatible se presenta sin bloquear la ficha: el usuario ve el motivo.
- Requiere HW-F05 y HW-F06 congelados en la línea principal.

## 3. Archivos afectados

- Backend: `01_mextream_roku/source/Catalog*`
- Frontend: `01_mextream_roku/components/Catalog*`, `components/ItemDetail*`

## 4. Comandos exactos

```powershell
.\tools\package.ps1 -SourceDir 01_mextream_roku
.\tools\deploy.ps1 -SourceDir 01_mextream_roku -DeviceIp <IP_DEL_ROKU_EN_MODO_DESARROLLADOR>
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sin porteo en esta fase.

## 6. Resultado ejecutable y checklist manual

Resultado: catálogo explorable con mando y ficha por título.

- [ ] Recorrer Películas y Series solo con el mando, sin tirones ni pérdidas de foco
- [ ] Abrir una película y una serie con su ficha completa
- [ ] Un título no compatible para Roku muestra su marca y el motivo
- [ ] Sin carátula, el respaldo con iniciales se lee a distancia

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M5-01 | Ficha de película y serie en el cliente |
| RF-M2-03 | Presentación de la marca de compatibilidad |
