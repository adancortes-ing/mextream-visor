# Fase 1 Roku (R-F01) - Esqueleto del canal

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Roku, rama `dev/roku`, sin merge a `main`
- **Mapa:** R-F01. **Cubre:** RF-M0-01, RF-M0-02, RF-M0-08, RF-M0-10 (parte Roku)

## 1. Decisión de arquitectura

- Canal nativo BrightScript/SceneGraph. Navegación por secciones simples con mando, foco siempre visible y orden lógico de recorrido (RF-M0-08).
- Mismos tokens oscuros y español único que Windows (HW-F01). Sin tema claro.
- Cliente del Hub: consume la API congelada en la línea principal; ninguna credencial del proveedor en el dispositivo.

## 2. Contratos congelados antes de programar

- Sin endpoints nuevos: consume `GET /api/v1/health` de HW-F01 para el primer arranque.
- IDs de paquete (bundle del canal) y metadatos: los fija esta fase como decisión de planificación técnica (spec M12, pendiente asignado a la Arquitecta) y quedan escritos en el manifiesto.
- Textos legibles a distancia de visionado: tamaño tipográfico mínimo fijado en los tokens del canal.

## 3. Archivos afectados

- Backend: `01_mextream_roku/source/` (lógica, estado y cliente del Hub)
- Frontend: `01_mextream_roku/components/` (SceneGraph), `01_mextream_roku/manifest`

## 4. Comandos exactos

```powershell
.\tools\package.ps1 -SourceDir 01_mextream_roku
.\tools\deploy.ps1 -SourceDir 01_mextream_roku -DeviceIp <IP_DEL_ROKU_EN_MODO_DESARROLLADOR>
```
Lint de la línea: validación de estructura y manifiesto dentro de `package.ps1`. Sin framework de pruebas de BrightScript en esta fase; la verificación es en dispositivo.

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sin piezas de la sección 1 para Roku en esta fase; no se porta código de escritorio al canal.

## 6. Resultado ejecutable y checklist manual

Resultado: canal instalable que abre en su primera pantalla modelo.

- [ ] Instalar en modo desarrollador y abrir el canal
- [ ] Recorrerlo todo solo con flechas y OK, con el foco siempre visible
- [ ] La primera pantalla tras instalar explica qué puede hacerse desde ahí
- [ ] Ningún texto en otro idioma ni tema claro

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M0-01 | Tokens oscuros compartidos |
| RF-M0-02 | Textos solo en español |
| RF-M0-08 | Shell por secciones con mando |
| RF-M0-10 | Foco visible y objetivos legibles |
