# Fase 4 Roku (R-F04) - Espacio personal y perfil

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Roku, rama `dev/roku`, sin merge a `main`
- **Mapa:** R-F04. **Cubre:** RF-M0-04, RF-M0-06, RF-M3-03, RF-M3-04, RF-M3-05 (partes cliente)

## 1. Decisión de arquitectura

- El respeto del perfil lo decide el Hub (HW-F07): el canal presenta solo lo que el Hub le entrega para ese perfil. Roku no define el PIN de la casa.
- Inicio y Mi espacio de Roku siguen la adaptación de RF-M0-08: las mismas secciones del producto con la profundidad que el mando tolera, sin fila duplicada entre Inicio y Espacio personal.

## 2. Contratos congelados antes de programar

- Consume `GET /api/v1/home?profileId=` y `GET /api/v1/my-space?profileId=` de HW-F09 y `GET /api/v1/user-data` de HW-F07.
- Cambios de favorito o me gusta se escriben con el toggle de HW-F10.
- Requiere HW-F07 y HW-F09 congelados.

## 3. Archivos afectados

- Backend: `01_mextream_roku/source/Profile*`, `source/UserData*`
- Frontend: `01_mextream_roku/components/Home*`, `components/MySpace*`

## 4. Comandos exactos

```powershell
.\tools\package.ps1 -SourceDir 01_mextream_roku
.\tools\deploy.ps1 -SourceDir 01_mextream_roku -DeviceIp <IP_DEL_ROKU_EN_MODO_DESARROLLADOR>
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sin porteo en esta fase.

## 6. Resultado ejecutable y checklist manual

Resultado: el perfil infantil es seguro en Roku y lo personal coincide con Windows.

- [ ] Entrar con perfil infantil: ningún bloqueado en Inicio, catálogo ni Espacio personal
- [ ] Marcar un favorito en Roku y verlo en Windows con el mismo perfil
- [ ] Dejar un episodio a medias en Roku y encontrarlo en Continuar viendo en Windows (el detalle fino llega en R-F06b)
- [ ] Un bloque vacío se omite sin hueco ni foco atrapado

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M0-04 | Inicio adaptado a Roku |
| RF-M0-06 | Mi espacio en el cliente |
| RF-M3-03 | Filtrado infantil aplicado por el Hub |
| RF-M3-04 | Adulto oculto en el cliente |
| RF-M3-05 | Datos por perfil compartidos |
