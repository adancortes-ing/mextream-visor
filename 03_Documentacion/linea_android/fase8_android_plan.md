# Fase 8 Android (A-F08) - Búsqueda

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Android, rama `dev/android`, sin merge a `main`
- **Mapa:** A-F08. **Cubre:** RF-M6-01 a RF-M6-04 (partes cliente; RF-M6-05 es de Roku)

## 1. Decisión de arquitectura

- La búsqueda la sirve el Hub (HW-F15); Android presenta resultados agrupados con el teclado del sistema, insensible a acentos en el servidor.

## 2. Contratos congelados antes de programar

- Consume `GET /api/v1/search` de HW-F15 con `platform=android`, sin cambios.

## 3. Archivos afectados

- Backend: `01_mextream_android/app/src/main/java/app/mextream/visor/data/search/`
- Frontend: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/search/`

## 4. Comandos exactos

```powershell
.\gradlew.bat :app:assembleDebug
.\gradlew.bat :app:testDebugUnitTest
.\gradlew.bat :app:lintDebug
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sin porteo en esta fase.

## 6. Resultado ejecutable y checklist manual

Resultado: búsqueda filtrada por perfil desde el Hub.

- [ ] Buscar sin acentos y obtener el mismo resultado que con acentos
- [ ] El selector de tipos filtra sin perder el texto
- [ ] Con perfil infantil, ningún bloqueado en los resultados
- [ ] El buscador se abre desde la barra superior en cualquier destino

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M6-01 | Buscador global en el cliente |
| RF-M6-02 | Criterios del Hub consumidos |
| RF-M6-03 | Índice del Hub consumido |
| RF-M6-04 | Filtro por plataforma aplicado |
