# Fase 11 Android (A-F11) - Consumo del remux

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Android, rama `dev/android`, sin merge a `main`
- **Mapa:** A-F11. **Cubre:** RF-M11-01, RF-M11-02 (partes cliente)

## 1. Decisión de arquitectura

- Android no convierte: consume la marca de viabilidad del Hub y reproduce el convertido servido solo en la red local (art. 4 enmendado, HW-F22).
- Un título sin convertir y marcado no compatible lo explica en la ficha, sin intento a ciegas.

## 2. Contratos congelados antes de programar

- Consume `compatibility` de HW-F06 y la URL servida por el Hub de HW-F22, sin cambios.

## 3. Archivos afectados

- Backend: `01_mextream_android/app/src/main/java/app/mextream/visor/data/playback/`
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

Resultado: el título convertido por el Hub se reproduce en Android.

- [ ] Convertir un título en el Hub y reproducirlo en el teléfono
- [ ] Un título sin convertir muestra su estado en la ficha
- [ ] Los títulos sin convertir siguen directos del proveedor
- [ ] Fuera de la LAN, el convertido no se sirve

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M11-01 | Marca de viabilidad presentada |
| RF-M11-02 | Consumo del servido local |
