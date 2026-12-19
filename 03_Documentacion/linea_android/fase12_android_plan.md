# Fase 12 Android (A-F12) - Entrega Android

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Android, rama `dev/android`, sin merge a `main`
- **Mapa:** A-F12. **Cubre:** RF-M12-04, RF-M12-05 (parte Android), RF-M12-06 (parte Android)

## 1. Decisión de arquitectura

- Paquete directo firmado, sin tiendas (art. 10), con el `applicationId app.mextream.visor` fijado en A-F01. La versión se muestra en la pantalla de emparejamiento (spec M12 enmendada): Android no tiene ajustes en la app, coherente con M8.
- La línea de versiones de Android avanza por fases en el mapa maestro, independiente de las demás plataformas.
- Claves de firma fuera del repositorio (art. 10); el esquema de firma sigue a la línea principal (HW-F24) sin reutilizar claves del proyecto anterior.

## 2. Contratos congelados antes de programar

- Comprobación silenciosa de versión contra el repositorio público y el endpoint de HW-F25; sin conexión se omite sin aviso.
- Versión visible en la pantalla de emparejamiento de A-F02.

## 3. Archivos afectados

- Backend: `01_mextream_android/app/src/main/java/app/mextream/visor/data/updates/`
- Frontend: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/pairing/`

## 4. Comandos exactos

```powershell
.\gradlew.bat :app:assembleRelease
.\gradlew.bat :app:lintRelease
.\gradlew.bat :app:testReleaseUnitTest
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sección 1: la verificación de firmas es de la línea principal; en Android se adopta el esquema con claves nuevas, sin portar código de escritorio. Sin porteo en esta fase.

## 6. Resultado ejecutable y checklist manual

Resultado: APK directo instalable y actualizado por fases.

- [ ] Instalar el paquete desde cero siguiendo solo la guía
- [ ] Localizar la versión en la pantalla de emparejamiento
- [ ] Sin red, la app arranca normal y omite la comprobación en silencio
- [ ] Ninguna clave de firma dentro del repositorio

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M12-04 | App Android por paquete directo |
| RF-M12-05 | Versión por fases de Android |
| RF-M12-06 | Guía de entrega de Android |
