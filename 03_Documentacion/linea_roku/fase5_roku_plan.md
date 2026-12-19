# Fase 5 Roku (R-F05) - TV en vivo

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Roku, rama `dev/roku`, sin merge a `main`
- **Mapa:** R-F05. **Cubre:** RF-M4-01, RF-M4-02, RF-M4-03, RF-M4-06 (partes cliente)

## 1. Decisión de arquitectura

- La guía la genera el Hub (HW-F13) y el canal localiza el programa actual y el siguiente con la hora del servidor. Sin guía: estado explicado, nunca programa inventado.
- El canal en vivo se reproduce directo del proveedor al Roku con el reproductor nativo de la plataforma, dentro de los códecs verificados en R-F00.
- Salir de TV detiene el audio igual que en Windows.

## 2. Contratos congelados antes de programar

- Consume `GET /api/v1/live/channels`, `GET /api/v1/epg/now-next` y la URL en vivo de HW-F14.
- El reporte de rechazo por límite de conexiones viaja por la ruta de M9 (HW-F08) cuando el proveedor rechaza.
- Requiere HW-F13 y HW-F14 congelados y el informe de R-F00.

## 3. Archivos afectados

- Backend: `01_mextream_roku/source/LiveTv*`
- Frontend: `01_mextream_roku/components/LiveTv*`

## 4. Comandos exactos

```powershell
.\tools\package.ps1 -SourceDir 01_mextream_roku
.\tools\deploy.ps1 -SourceDir 01_mextream_roku -DeviceIp <IP_DEL_ROKU_EN_MODO_DESARROLLADOR>
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sección 2 (solo lectura): pantalla de TV y límites de conexión. Sin porteo de código de escritorio.

## 6. Resultado ejecutable y checklist manual

Resultado: TV en vivo completa en Roku con guía del Hub.

- [ ] Cambiar de canal solo con el mando y ver su programa actual
- [ ] Marcar un favorito y encontrarlo en su sección
- [ ] Salir de TV: el audio se detiene al instante
- [ ] Un canal sin guía muestra su estado sin romper la lista

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M4-01 | Pantalla de TV con mando |
| RF-M4-02 | Reproducción de canal y errores del cliente |
| RF-M4-03 | Ahora y siguiente consumidos de la guía |
| RF-M4-06 | Favoritos e historial en el cliente |
