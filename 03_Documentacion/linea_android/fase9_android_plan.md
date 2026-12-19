# Fase 9 Android (A-F09) - Descubrimiento

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Android, rama `dev/android`, sin merge a `main`
- **Mapa:** A-F09. **Cubre:** RF-M7-01 a RF-M7-05 (partes cliente)

## 1. Decisión de arquitectura

- La editorial y los similares los calcula el Hub (HW-F16/HW-F17); Android presenta las mismas filas y la fila diaria compartida con escritorio.

## 2. Contratos congelados antes de programar

- Consume `GET /api/v1/home/editorial`, `GET /api/v1/discovery/daily` y similares de HW-F17, sin cambios.

## 3. Archivos afectados

- Backend: `01_mextream_android/app/src/main/java/app/mextream/visor/data/discovery/`
- Frontend: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/home/`, `ui/detail/`

## 4. Comandos exactos

```powershell
.\gradlew.bat :app:assembleDebug
.\gradlew.bat :app:testDebugUnitTest
.\gradlew.bat :app:lintDebug
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sección 2 (solo lectura): filas editoriales y similares. Sin porteo.

## 6. Resultado ejecutable y checklist manual

Resultado: descubrimiento equivalente en móvil.

- [ ] La selección diaria coincide con Windows para el mismo perfil
- [ ] Los similares de la ficha coinciden con los de escritorio
- [ ] Las filas vacías se omiten sin hueco
- [ ] Con perfil infantil, ningún bloqueado en la editorial

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M7-01 | Composición editorial presentada |
| RF-M7-02 | Selección diaria consumida |
| RF-M7-03 | Rotación consumida |
| RF-M7-04 | Novedades consumidas |
| RF-M7-05 | Similares en la ficha del cliente |
