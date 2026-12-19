# Fase 7 Roku (R-F06b) - Progreso en Roku

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Roku, rama `dev/roku`, sin merge a `main`
- **Mapa:** R-F06b. **Cubre:** RF-M5-02, RF-M5-03, RF-M5-06 (partes cliente)

## 1. Decisión de arquitectura

- El progreso lo decide el Hub con las mismas políticas de HW-F12; el canal solo reporta posición y obedece la reanudación y el ajuste único de siguiente episodio.
- Guardado periódico en el Hub sin bloquear la reproducción (defecto prohibido 4 del puente: nada síncrono en el hilo de interfaz).

## 2. Contratos congelados antes de programar

- Consume `PUT /api/v1/progress/{itemRef}`, `GET /api/v1/profiles/{id}/continue` y el ajuste único de siguiente episodio de HW-F12.
- Sin cambios de esquema: el progreso vive en el Hub.

## 3. Archivos afectados

- Backend: `01_mextream_roku/source/Playback/Progress*`
- Frontend: `01_mextream_roku/components/Player*` (cuenta atrás)

## 4. Comandos exactos

```powershell
.\tools\package.ps1 -SourceDir 01_mextream_roku
.\tools\deploy.ps1 -SourceDir 01_mextream_roku -DeviceIp <IP_DEL_ROKU_EN_MODO_DESARROLLADOR>
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sección 1: políticas de reproducción como lectura de valores (2 %/2 min, 90 %, 5 s); la decisión vive en el Hub y no se porta código al canal.

## 6. Resultado ejecutable y checklist manual

Resultado: progreso compartido y siguiente episodio en Roku.

- [ ] Dejar un episodio a la mitad en Roku y reanudarlo en Windows en el segundo exacto
- [ ] Al llegar al 90 %, el título sale de Continuar viendo en todos los clientes
- [ ] Con el ajuste activo, la cuenta atrás de 10 s arranca el siguiente episodio
- [ ] Con el ajuste inactivo, al terminar vuelve a la ficha sin reproducir nada

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M5-02 | Continuar viendo compartido |
| RF-M5-03 | Reporte de progreso al Hub |
| RF-M5-06 | Siguiente episodio con el ajuste único |
