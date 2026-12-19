# Fase 12 Roku (R-F11) - Entrega del canal

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Roku, rama `dev/roku`, sin merge a `main`
- **Mapa:** R-F11. **Cubre:** RF-M12-03, RF-M12-05 (parte Roku), RF-M12-06 (parte Roku)

## 1. Decisión de arquitectura

- Canal instalado en modo desarrollador, sin paso por tiendas (art. 10): el paquete se firma dentro del flujo de la línea y su versión se ve dentro del canal.
- La línea de versiones de Roku avanza por fases registradas en el mapa maestro, con numeración propia e independiente del resto de plataformas.
- La app de reconocimiento queda fuera del paquete del canal: vive en su subcarpeta y su rama, y no entra al entregable.

## 2. Contratos congelados antes de programar

- Comprobación silenciosa de versión contra el canal público del proyecto (repositorio público, spec M12 alineada) y contra el endpoint de HW-F25 cuando el Hub está disponible. Sin conexión, se omite sin aviso.
- Manifiesto del canal con la versión por fases ya fijada en R-F01.
- Guía de entrega de Roku de punta a punta en `03_Documentacion/`.

## 3. Archivos afectados

- Backend: `01_mextream_roku/tools/` (empaquetado e instalación ya creados en R-F00)
- Frontend: `01_mextream_roku/components/` (pantalla de versión dentro del canal)

## 4. Comandos exactos

```powershell
.\tools\package.ps1 -SourceDir 01_mextream_roku
.\tools\deploy.ps1 -SourceDir 01_mextream_roku -DeviceIp <IP_DEL_ROKU_EN_MODO_DESARROLLADOR>
```
Lint de la línea: la validación de estructura y manifiesto de `package.ps1` debe pasar antes de desplegar.

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sin piezas de la sección 1 en esta fase.

## 6. Resultado ejecutable y checklist manual

Resultado: canal instalable de punta a punta siguiendo solo la guía.

- [ ] Instalar el canal desde cero con la guía, sin ayuda
- [ ] Localizar la versión dentro del canal y ver que corresponde a la fase entregada
- [ ] Comprobar que el paquete no incluye la app de reconocimiento
- [ ] Sin red, el canal arranca normal y omite la comprobación de versión en silencio

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M12-03 | Canal Roku en modo desarrollador |
| RF-M12-05 | Versión por fases de Roku en el mapa maestro |
| RF-M12-06 | Guía de entrega de Roku |
