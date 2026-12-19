# Fase 6 Android (A-F06) - Progreso y siguiente episodio

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Android, rama `dev/android`, sin merge a `main`
- **Mapa:** A-F06. **Cubre:** RF-M5-02, RF-M5-03, RF-M5-06 (partes cliente)

## 1. Decisión de arquitectura

- El Hub decide el progreso con las políticas de HW-F12; Android reporta y obedece. El ajuste único de siguiente episodio es el mismo en todos los clientes.

## 2. Contratos congelados antes de programar

- Consume `PUT /api/v1/progress/{itemRef}` y `GET /api/v1/profiles/{id}/continue` de HW-F12, sin cambios.

## 3. Archivos afectados

- Backend: `01_mextream_android/app/src/main/java/app/mextream/visor/data/playback/`
- Frontend: `01_mextream_android/app/src/main/java/app/mextream/visor/ui/player/`

## 4. Comandos exactos

```powershell
.\gradlew.bat :app:assembleDebug
.\gradlew.bat :app:testDebugUnitTest
.\gradlew.bat :app:lintDebug
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sección 1: políticas de reproducción como lectura de valores; sin porteo de código al cliente.

## 6. Resultado ejecutable y checklist manual

Resultado: progreso compartido y siguiente episodio en móvil.

- [ ] Dejar un episodio a la mitad en Android y reanudarlo en Windows
- [ ] Al superar el 90 %, sale de Continuar viendo en todos los clientes
- [ ] Con el ajuste activo, la cuenta atrás arranca el siguiente episodio
- [ ] Con el ajuste inactivo, vuelve a la ficha sin reproducir nada

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M5-02 | Continuar viendo compartido |
| RF-M5-03 | Reporte de progreso |
| RF-M5-06 | Siguiente episodio con ajuste único |
