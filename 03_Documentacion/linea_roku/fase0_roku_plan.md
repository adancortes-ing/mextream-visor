# Fase 0 Roku (R-F00) - App de reconocimiento

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Roku. Rama propia `dev/roku`, nunca mergea a `main`
- **Cubre:** sin RF de producto. Verificación externa que alimenta RF-M10-03 y RF-M12-03

## 1. Decisión de arquitectura

- App desechable de reconocimiento en subcarpeta propia `01_mextream_roku/recognition/`, en la rama de Roku y separada del canal definitivo, para no mezclar código (decisión del dueño en M12).
- No es una fase de producto: su único entregable es un informe corto con respuestas verificadas en el hardware real. Nada de su código entra al canal salvo la decisión escrita que salga de ese informe.

## 2. Contratos congelados antes de programar

- Sin API del Hub y sin base de datos: la app no habla con el Hub.
- Debe responder por escrito: persistencia de caché entre reinicios del canal, códecs de video y audio que el hardware reproduce, memoria disponible y procedimiento exacto de instalación en modo desarrollador.
- Credenciales: ninguna. Sin red necesaria fuera del propio dispositivo.

## 3. Archivos afectados

- Backend: `01_mextream_roku/recognition/source/` (lógica de la app de reconocimiento)
- Frontend: `01_mextream_roku/recognition/components/` (pantallas de prueba)
- Informe: `01_mextream_roku/recognition/INFORME.md`

## 4. Comandos exactos

```powershell
.\tools\package.ps1 -SourceDir 01_mextream_roku\recognition
.\tools\deploy.ps1 -SourceDir 01_mextream_roku\recognition -DeviceIp <IP_DEL_ROKU_EN_MODO_DESARROLLADOR>
```
Las herramientas `package.ps1` y `deploy.ps1` se crean en esta fase y quedan para toda la línea Roku.

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sin porteo: la app de reconocimiento no reutiliza código del proyecto anterior.

## 6. Resultado ejecutable y checklist manual

Resultado: informe corto con las cuatro respuestas verificadas en hardware real.

- [ ] Instalar la app en modo desarrollador en el Roku real
- [ ] Persistir un dato, reiniciar el canal y recuperarlo: anotar el resultado exacto
- [ ] Reproducir muestras de los contenedores y códecs objetivo y anotar cuáles suenan ven bien
- [ ] Medir memoria en uso y anotar el procedimiento de instalación que funcionó

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M10-03 | Respuesta de persistencia que condiciona R-F09 |
| RF-M12-03 | Respuesta de códecs e instalación que condiciona R-F06a y R-F11 |
