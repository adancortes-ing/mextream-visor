# Fase 1 Android (A-F01) - Esqueleto y shell

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Android, rama `dev/android`, sin merge a `main`
- **Mapa:** A-F01. **Cubre:** RF-M0-01, RF-M0-02, RF-M0-07, RF-M0-10 (parte Android)

## 1. Decisión de arquitectura

- App nativa en Kotlin con Jetpack Compose, alias `applicationId` fijado en esta fase: `app.mextream.visor` (decisión de planificación técnica asignada por la spec M12 a la Arquitecta). Teléfono y tablet; sin Android TV en esta ola.
- Barra inferior fija de 5 destinos idénticos a las pestañas de Windows, buscador y menú de perfil arriba (RF-M0-07). Vertical y horizontal sin perder estado.
- Mismos tokens oscuros y español único que la línea principal.

## 2. Contratos congelados antes de programar

- Sin endpoints nuevos: consume `GET /api/v1/health` de HW-F01.
- En segundo plano la app no consume red ni reproduce (RF-M0-07).
- `compileSdk` y `minSdk` quedan fijados en el proyecto de esta fase con el SDK instalado más reciente disponible en la máquina de desarrollo, y se escriben en el plan de la fase al generarse el proyecto.

## 3. Archivos afectados

- Backend: `01_mextream_android/app/src/main/java/app/mextream/visor/data/` (cliente del Hub y estado)
- Frontend: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/` (Compose), `01_mextream_android/app/src/main/res/values-es/`

## 4. Comandos exactos

```powershell
.\gradlew.bat :app:assembleDebug
.\gradlew.bat :app:testDebugUnitTest
.\gradlew.bat :app:lintDebug
```
Desde `01_mextream_android/`. Lint de la línea: `lintDebug` debe terminar sin errores nuevos.

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sin porteo: el patrón de opciones de libmpv de la sección 1 es solo de Windows y solo guía la lectura para Android.

## 6. Resultado ejecutable y checklist manual

Resultado: app instalable por paquete directo con la barra de 5 destinos.

- [ ] Instalar el APK en teléfono y tablet
- [ ] Las 5 secciones se alcanzan con el pulgar y el destino activo queda marcado
- [ ] Girar el dispositivo no pierde la pantalla ni la posición
- [ ] Sin Hub, la app explica el estado en vez de quedar en blanco

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M0-01 | Tokens oscuros en Compose |
| RF-M0-02 | Recursos solo en español `values-es` |
| RF-M0-07 | Barra inferior de 5 destinos |
| RF-M0-10 | Objetivos táctiles y tipografía mínimos |
