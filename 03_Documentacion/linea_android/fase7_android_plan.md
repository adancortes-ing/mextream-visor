# Fase 7 Android (A-F07) - TV en vivo

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Android, rama `dev/android`, sin merge a `main`
- **Mapa:** A-F07. **Cubre:** RF-M4-01, RF-M4-02, RF-M4-03, RF-M4-06 (partes cliente)

## 1. Decisión de arquitectura

- La guía viene del Hub (HW-F13/HW-F14); Android presenta lista y ahora/siguiente con la hora del servidor y reproduce el canal directo del proveedor con Media3.

## 2. Contratos congelados antes de programar

- Consume `GET /api/v1/live/channels`, `GET /api/v1/epg/now-next` y la URL en vivo de HW-F14, sin cambios.

## 3. Archivos afectados

- Backend: `01_mextream_android/app/src/main/java/app/mextream/visor/data/live/`
- Frontend: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/livetv/`

## 4. Comandos exactos

```powershell
.\gradlew.bat :app:assembleDebug
.\gradlew.bat :app:testDebugUnitTest
.\gradlew.bat :app:lintDebug
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sección 2 (solo lectura): pantalla de TV y límites de conexión. Sin porteo.

## 6. Resultado ejecutable y checklist manual

Resultado: TV en vivo en el teléfono con guía del Hub.

- [ ] Cambiar de canal y ver el programa actual correcto
- [ ] Marcar un favorito y encontrarlo en su sección
- [ ] Un canal sin guía muestra su estado sin romper la lista
- [ ] En segundo plano no reproduce ni consume red

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M4-01 | Pantalla de TV en el cliente |
| RF-M4-02 | Reproducción de canal y errores |
| RF-M4-03 | Ahora y siguiente consumidos |
| RF-M4-06 | Favoritos e historial del cliente |
