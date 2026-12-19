# Fase 5 Android (A-F05) - Reproducción VOD

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Android, rama `dev/android`, sin merge a `main`
- **Mapa:** A-F05. **Cubre:** RF-M5-04, RF-M5-05 (partes Android)

## 1. Decisión de arquitectura

- Reproductor: Media3 ExoPlayer (recomendación de Android), con las opciones del patrón de libmpv de Windows como referencia de lectura (buffers, adaptación de calidad). El envoltorio libmpv de la sección 1 del puente es solo de Windows y no se porta.
- La URL la entrega el Hub (HW-F11) directa del proveedor; el video nunca pasa por el Hub.
- Interrupciones del sistema (llamada, cambio de app): pausa y posición conservadas, con aviso al volver.

## 2. Contratos congelados antes de programar

- Consume `GET /api/v1/playback/{itemRef}/url` de HW-F11, sin cambios.

## 3. Archivos afectados

- Backend: `01_mextream_android/app/src/main/java/app/mextream/visor/data/playback/`
- Frontend: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/player/`

## 4. Comandos exactos

```powershell
.\gradlew.bat :app:assembleDebug
.\gradlew.bat :app:testDebugUnitTest
.\gradlew.bat :app:lintDebug
.\gradlew.bat :app:assembleDebugAndroidTest
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sección 1: libmpv solo Windows; el patrón de opciones guía la lectura. Sin porteo de código a Android.

## 6. Resultado ejecutable y checklist manual

Resultado: reproducción en directo con interrupciones bien tratadas.

- [ ] Reproducir una película y una serie cambiando audio y subtítulos
- [ ] Recibir una llamada a mitad: al volver, la posición está donde quedó y avisa
- [ ] Cambiar de app y volver sin perder el hilo
- [ ] Un fallo de URL se explica con causa y acción

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M5-04 | Reproductor Android con controles |
| RF-M5-05 | URL directa y errores explicados |
