# Fase 6 Roku (R-F06a) - Reproducción VOD

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Roku, rama `dev/roku`, sin merge a `main`
- **Mapa:** R-F06a. **Cubre:** RF-M5-04, RF-M5-05 (partes Roku)

## 1. Decisión de arquitectura

- Reproductor nativo de la plataforma contra la URL directa del proveedor que entrega el Hub (HW-F11). El patrón de opciones de libmpv de Windows solo guía la lectura: en Roku no se porta código .NET.
- Los códecs reproducibles son los verificados en R-F00; cualquier contenedor fuera de esa lista se trata como no compatible y deriva al remux (R-F10).

## 2. Contratos congelados antes de programar

- Consume `GET /api/v1/playback/{itemRef}/url` de HW-F11 con el token del dispositivo.
- Errores del reproductor al cliente con la misma forma de mensaje: causa y acción posible.
- Requiere HW-F11 congelado y el informe de R-F00.

## 3. Archivos afectados

- Backend: `01_mextream_roku/source/Playback*`
- Frontend: `01_mextream_roku/components/Player*`

## 4. Comandos exactos

```powershell
.\tools\package.ps1 -SourceDir 01_mextream_roku
.\tools\deploy.ps1 -SourceDir 01_mextream_roku -DeviceIp <IP_DEL_ROKU_EN_MODO_DESARROLLADOR>
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sección 1: el envoltorio libmpv es solo de Windows; este plan lo cita como referencia de lectura y no porta nada al canal.

## 6. Resultado ejecutable y checklist manual

Resultado: película y serie reproducibles en Roku en directo.

- [ ] Reproducir un título compatible con controles del mando
- [ ] Pausar, retroceder y volver sin perder el foco de los controles
- [ ] Un fallo de URL se explica con causa y acción, sin pantalla negra muda
- [ ] Un contenedor fuera de la lista de R-F00 no se intenta reproducir a ciegas

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M5-04 | Reproductor del canal con mando |
| RF-M5-05 | URL directa y errores explicados en el cliente |
