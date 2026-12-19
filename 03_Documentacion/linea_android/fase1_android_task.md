# Fase 1 Android (A-F01) - Tareas del esqueleto y shell

- **Cubre:** RF-M0-01, RF-M0-02, RF-M0-07, RF-M0-10 (Android)
- **Rama:** `dev/android` (nunca mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md`. Sin porteo

## Backend

- [ ] **T-BE-01:** Proyecto Gradle Kotlin con `applicationId app.mextream.visor` fijado y cliente del Hub contra `GET /api/v1/health`. | Cubre: RF-M0-07 | Archivo: `01_mextream_android/app/build.gradle.kts` y `data/` | Hecho cuando: el APK se instala y la app muestra el estado del Hub sin pantalla en blanco
- [ ] **T-BE-02:** Estado de navegación que sobrevive a giros y a pausas del sistema, sin red en segundo plano. | Cubre: RF-M0-07 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/data/` | Hecho cuando: girar el dispositivo conserva pantalla y posición

## Frontend

- [ ] **T-FE-01:** Shell Compose con barra inferior de 5 destinos, buscador y menú de perfil arriba. | Cubre: RF-M0-07 | Archivo: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/` | Hecho cuando: los 5 destinos se alcanzan con el pulgar en teléfono y tablet
- [ ] **T-FE-02:** Tokens oscuros, recursos solo en español y objetivos táctiles mínimos de plataforma. | Cubre: RF-M0-01, RF-M0-02, RF-M0-10 | Archivo: `01_mextream_android/app/src/main/res/values-es/` | Hecho cuando: no existe tema claro ni texto en otro idioma

## Integración

- [ ] **T-INT-01:** `lintDebug` y `testDebugUnitTest` en verde desde `01_mextream_android/`. | Cubre: RF-M0-10 | Hecho cuando: ambos comandos terminan sin errores nuevos
