# Fase 2 Hub+Windows (HW-F02) - Shell Windows y arranque

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Principal (`dev/winhub`: Hub y Windows juntos), mergea a `main`
- **Cubre:** RF-M0-03, RF-M0-09, RF-M0-10, RF-M0-11

## 1. Decisión de arquitectura

- Shell con 5 pestañas fijas en el orden de la spec, pilas de navegación independientes por pestaña y una sola instancia (segunda apertura enfoca la primera). Razón: contrato heredado de M0 verificado. Descartado: mini reproductor persistente (la spec manda detener el audio de TV al cambiar de pestaña).
- Arranque: splash con progreso real por etapas; el shell se retira solo cuando está completo y navegable (referencia, 5 s con catálogo guardado). Datos locales de prueba en esta fase: la app es usable desde el primer plan (RF-M0-11).
- Accesibilidad: foco visible siempre, orden lógico de tabulación, contraste AA verificado por tokens (RF-M0-10).

## 2. Contratos congelados antes de programar

- Sin endpoints ni tablas nuevas: consume `GET /api/v1/health` de HW-F01.
- Estado local guardado por Windows: tamaño y posición de ventana, pestaña activa. Sin datos de usuario todavía.
- Ventana mínima 960x600.

## 3. Archivos afectados

- Backend: `01_mextream_hub/src/MeXtream.Hub/` (solo salud del arranque)
- Frontend: `01_mextream_windows/src/MeXtream.Windows/Views/`, `ViewModels/`, `Services/Startup*`, `App.xaml`

## 4. Comandos exactos

```powershell
dotnet build 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj -c Debug
dotnet test 01_mextream_windows\tests\MeXtream.Windows.Tests\MeXtream.Windows.Tests.csproj
dotnet format --verify-no-changes 01_mextream_windows\src\MeXtream.Windows\MeXtream.Windows.csproj
```
Sin migraciones nuevas en esta fase: no se ejecuta ningún comando de EF.

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Solo lectura en esta fase: el contrato de arranque por etapas de la sección 2 es lectura obligatoria; no se porta código.

## 6. Resultado ejecutable y checklist manual

Resultado: Windows navegable por las 5 pestañas con datos locales de prueba y arranque completo.

- [ ] El splash muestra etapas reales (no temporizador) y el shell llega completo y navegable
- [ ] Las 5 pestañas existen en el orden Inicio, Películas, Series, TV en vivo, Espacio personal
- [ ] Un fallo de base local se explica en el splash con causa y acción, sin abrir la app a medias
- [ ] Abrir la app dos veces enfoca la instancia existente
- [ ] Toda acción principal se alcanza solo con teclado y el foco nunca desaparece

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M0-03 | ShellViewModel y pilas por pestaña |
| RF-M0-09 | StartupProgressTracker por etapas |
| RF-M0-10 | Tokens de contraste y recorrido de foco |
| RF-M0-11 | Datos locales de prueba tras el splash |
