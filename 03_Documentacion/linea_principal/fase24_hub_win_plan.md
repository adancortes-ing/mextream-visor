# Fase 24 Hub+Windows (HW-F24) - Entrega Hub y Windows

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M12-01, RF-M12-02, RF-M12-06

## 1. Decisión de arquitectura

- Windows: único MSI por usuario, sin administrador (decisión del dueño en M12). La variante para todos los usuarios queda fuera de la entrega y E-M12-09 conserva su ID como no aplica en la v1.
- Hub: servicio instalable en el servidor de la casa con Ubuntu 24, arranque automático y recuperación tras corte de energía. Linux queda fuera solo como plataforma de cliente y su CI (spec M12, sección 8).
- Firmas: esquema ECDSA P-256 + SHA-256 del manifiesto portado con cita, con claves nuevas de MeXtream fuera del repositorio.

## 2. Contratos congelados antes de programar

- Manifiesto firmado: `{ product, platform, version, phase, files[{path, sha256}], signature }`.
- Instalación Windows por usuario: sin elevación, desinstalación limpia conservando la caché local según la spec.
- Hub: unidad de servicio del sistema operativo del servidor con arranque tras reinicio, carpeta de datos propia del servidor.
- Guías de entrega en `03_Documentacion/` por plataforma, de punta a punta sin ayuda (art. 10).

## 3. Archivos afectados

- Backend: `01_mextream_hub/deploy/ubuntu/`, `01_mextream_hub/src/MeXtream.Hub.Core/Updates/`
- Frontend: `01_mextream_windows/installer/`

## 4. Comandos exactos

```powershell
dotnet publish 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Release -o 01_mextream_windows\publish
powershell -File 01_mextream_windows\installer\build-msi.ps1
dotnet publish 01_mextream_hub\src\MeXtream.Hub\MeXtream.Hub.csproj -c Release -o 01_mextream_hub\publish
dotnet test 01_mextream_hub\tests\MeXtream.Hub.Tests\MeXtream.Hub.Tests.csproj
dotnet test 01_mextream_windows\tests\MeXtream.Windows.Tests\MeXtream.Windows.Tests.csproj
```
En el servidor Ubuntu, la guía fija los comandos del servicio equivalentes (`systemctl enable --now mextream-hub`).

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Pieza de la sección 1: verificación de firmas (ECDSA P-256 + SHA-256) con claves nuevas. Sección 2 (solo lectura): estructura del instalador y del updater anterior. Cita obligatoria.

## 6. Resultado ejecutable y checklist manual

Resultado: instaladores limpios de Windows y del Hub sin almacenes de aplicaciones.

- [ ] Instalar Windows desde el MSI sin pedir administrador y abrir la app
- [ ] Instalar el Hub en el servidor siguiendo solo la guía y comprobar arranque tras reiniciar
- [ ] Desinstalar Windows y confirmar que no quedan residuos fuera de la caché definida
- [ ] Un instalador con firma inválida es rechazado con el motivo explicado

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M12-01 | MSI por usuario de Windows |
| RF-M12-02 | Servicio del Hub en Ubuntu 24 |
| RF-M12-06 | Guías de entrega de punta a punta |
