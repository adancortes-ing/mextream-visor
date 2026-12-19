# Fase 3 Android (A-F03) - Inicio y Mi espacio

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Android, rama `dev/android`, sin merge a `main`
- **Mapa:** A-F03. **Cubre:** RF-M0-04, RF-M0-05, RF-M0-06 (partes Android)

## 1. Decisión de arquitectura

- Inicio y Mi espacio se componen en el Hub (HW-F09); Android presenta los bloques con esqueletos y respeta reducir movimiento del sistema.
- Hero con imágenes estáticas y rotación táctil/manual igual que en escritorio, sin reproducir video.

## 2. Contratos congelados antes de programar

- Consume `GET /api/v1/home` y `GET /api/v1/my-space` de HW-F09 con el perfil activo.
- Sin cambios de esquema ni de API.

## 3. Archivos afectados

- Backend: `01_mextream_android/app/src/main/java/app/mextream/visor/data/home/`
- Frontend: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/home/`, `ui/myspace/`

## 4. Comandos exactos

```powershell
.\gradlew.bat :app:assembleDebug
.\gradlew.bat :app:testDebugUnitTest
.\gradlew.bat :app:lintDebug
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sección 2 (solo lectura): filas editoriales y hero. Sin porteo.

## 6. Resultado ejecutable y checklist manual

Resultado: Inicio y Mi espacio reales en móvil.

- [ ] Con perfil nuevo, Inicio no muestra Continuar ni Novedades si no corresponden
- [ ] Favoritos y Ver después viven en Mi espacio, no en Inicio
- [ ] El hero rota y se pausa al tocarlo; con reducir movimiento no rota solo
- [ ] Una fila vacía se omite sin hueco

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M0-04 | Inicio aligerado presentado |
| RF-M0-05 | Hero en el cliente |
| RF-M0-06 | Mi espacio en el cliente |
