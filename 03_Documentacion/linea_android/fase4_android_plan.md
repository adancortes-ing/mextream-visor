# Fase 4 Android (A-F04) - Fichas y colecciones

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Android, rama `dev/android`, sin merge a `main`
- **Mapa:** A-F04. **Cubre:** RF-M5-01, RF-M2-06 (partes cliente)

## 1. Decisión de arquitectura

- La ficha la compone el Hub (HW-F10); Android la presenta en teléfono y tablet con las acciones personales escribiendo en el Hub.

## 2. Contratos congelados antes de programar

- Consume `GET /api/v1/catalog/items/{id}` y el toggle de HW-F10, sin cambios.

## 3. Archivos afectados

- Backend: `01_mextream_android/app/src/main/java/app/mextream/visor/data/catalog/`
- Frontend: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/detail/`

## 4. Comandos exactos

```powershell
.\gradlew.bat :app:assembleDebug
.\gradlew.bat :app:testDebugUnitTest
.\gradlew.bat :app:lintDebug
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sin porteo en esta fase.

## 6. Resultado ejecutable y checklist manual

Resultado: ficha completa en móvil con acciones sincronizadas.

- [ ] Abrir una película y una serie en teléfono y en tablet
- [ ] Marcar ver después en el teléfono y verlo en Windows
- [ ] Sin imagen, el respaldo con iniciales se lee bien
- [ ] Quitar un favorito actualiza la ficha al instante

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M5-01 | Ficha presentada en el cliente |
| RF-M2-06 | Colecciones y etiquetas del perfil |
