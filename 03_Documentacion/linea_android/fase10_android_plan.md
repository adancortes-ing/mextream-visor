# Fase 10 Android (A-F10) - Caché offline

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Android, rama `dev/android`, sin merge a `main`
- **Mapa:** A-F10. **Cubre:** RF-M10-02, RF-M10-03 (partes Android)

## 1. Decisión de arquitectura

- Caché local en disco del dispositivo (Room) con el último estado del Hub y cola offline de la lista cerrada de HW-F20. En segundo plano, cero red y cero reproducción.
- Conciliación por hora de guardado del servidor, igual que en Windows.

## 2. Contratos congelados antes de programar

- Consume el delta y la cola offline de HW-F20, sin cambios.
- Caché de imágenes con cuota por dispositivo y limpieza por antigüedad.

## 3. Archivos afectados

- Backend: `01_mextream_android/app/src/main/java/app/mextream/visor/data/cache/`
- Frontend: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/` (aviso sin conexión)

## 4. Comandos exactos

```powershell
.\gradlew.bat :app:assembleDebug
.\gradlew.bat :app:testDebugUnitTest
.\gradlew.bat :app:lintDebug
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sin porteo en esta fase.

## 6. Resultado ejecutable y checklist manual

Resultado: la app navega sin Hub y no gasta red en segundo plano.

- [ ] Detener el Hub: Inicio y catálogo cacheados se navegan
- [ ] Hacer cambios offline y reconciliar al volver, con la hora del servidor mandando
- [ ] Dejar la app en segundo plano: no reproduce ni consume red
- [ ] La caché de imágenes respeta su cuota

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M10-02 | Caché de navegación y conciliación |
| RF-M10-03 | Caché de imágenes del dispositivo |
