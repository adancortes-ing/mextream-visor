# Fase 9 Roku (R-F08) - Descubrimiento Roku

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Roku, rama `dev/roku`, sin merge a `main`
- **Mapa:** R-F08. **Cubre:** RF-M7-01 a RF-M7-05 (partes cliente, según la profundidad que tolere Roku)

## 1. Decisión de arquitectura

- La editorial la compone el Hub (HW-F16 y HW-F17); Roku presenta la versión adaptada de RF-M0-08: mismas secciones del producto, recorrido simple con mando, sin obligar la pantalla completa de Inicio de escritorio.
- Los similares de la ficha llegan del Hub ya calculados.

## 2. Contratos congelados antes de programar

- Consume `GET /api/v1/home/editorial`, `GET /api/v1/discovery/daily` y similares de HW-F17.
- Bloque sin contenido: se omite y el foco salta al siguiente bloque accionable.

## 3. Archivos afectados

- Backend: `01_mextream_roku/source/Discovery*`
- Frontend: `01_mextream_roku/components/Home*`, `components/ItemDetail*`

## 4. Comandos exactos

```powershell
.\tools\package.ps1 -SourceDir 01_mextream_roku
.\tools\deploy.ps1 -SourceDir 01_mextream_roku -DeviceIp <IP_DEL_ROKU_EN_MODO_DESARROLLADOR>
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sección 2 (solo lectura): filas editoriales y similares. Sin porteo.

## 6. Resultado ejecutable y checklist manual

Resultado: descubrimiento equivalente en Roku.

- [ ] La selección diaria de Roku coincide con la de Windows para el mismo perfil
- [ ] Una ficha muestra sus similares sin perder el foco
- [ ] Una fila sin contenido para el perfil se omite sin hueco
- [ ] Las novedades aparecen solo tras una sync con cambios

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M7-01 | Composición presentada en el cliente |
| RF-M7-02 | Selección diaria consumida |
| RF-M7-03 | Filas rotadas consumidas |
| RF-M7-04 | Novedades consumidas |
| RF-M7-05 | Similares en la ficha del cliente |
