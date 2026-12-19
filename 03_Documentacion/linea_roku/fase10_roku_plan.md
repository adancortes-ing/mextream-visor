# Fase 10 Roku (R-F09) - Caché offline Roku

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Roku, rama `dev/roku`, sin merge a `main`
- **Mapa:** R-F09. **Cubre:** RF-M10-02, RF-M10-03 (partes Roku, condicionadas a R-F00)

## 1. Decisión de arquitectura

- La persistencia real la manda el informe de R-F00: si el registro del canal sobrevive al reinicio, la caché vive ahí; si no, vive en memoria de la sesión y se declara esa limitación en la guía. Nada de asumir persistencia sin evidencia del hardware.
- La conciliación al volver el Hub sigue la regla de HW-F20: manda la hora de guardado del servidor.

## 2. Contratos congelados antes de programar

- Consume el delta y la cola offline de HW-F20.
- Caché de imágenes con límite según memoria verificada en R-F00, con limpieza por antigüedad.
- Sin cambios de esquema en el Hub.

## 3. Archivos afectados

- Backend: `01_mextream_roku/source/Cache*`
- Frontend: `01_mextream_roku/components/` (aviso de modo sin Hub)

## 4. Comandos exactos

```powershell
.\tools\package.ps1 -SourceDir 01_mextream_roku
.\tools\deploy.ps1 -SourceDir 01_mextream_roku -DeviceIp <IP_DEL_ROKU_EN_MODO_DESARROLLADOR>
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sin porteo en esta fase.

## 6. Resultado ejecutable y checklist manual

Resultado: el canal navega su último estado sin Hub y concilia al volver.

- [ ] Detener el Hub: Inicio y catálogo cacheados se navegan con mando
- [ ] Reiniciar el canal: la caché se conserva o se declara la limitación de R-F00, sin pantalla rota
- [ ] Al volver el Hub, la conciliación decide por la hora del servidor
- [ ] La caché de imágenes no supera el límite fijado con la memoria real

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M10-02 | Caché de navegación del dispositivo |
| RF-M10-03 | Caché de imágenes condicionada a R-F00 |
