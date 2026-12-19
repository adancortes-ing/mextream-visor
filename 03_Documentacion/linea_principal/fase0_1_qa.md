ESTADO: APROBADO

# Informe QA Modo C — Validación de implementación (HW-F00 y HW-F01)

| Campo | Valor |
|---|---|
| Producto | MeXtream Visor |
| Unidad (`<id>`) | `M0` |
| Fases auditadas | HW-F00 (preparación del servidor) y HW-F01 (cimientos Hub+Windows) |
| Rama auditada | `dev/winhub` (árbol de trabajo, cambios aún sin commit al momento de la auditoría) |
| Rol | Keila / QA — Auditora independiente |
| Fecha | 2026-12-19 |
| Veredicto | **APROBADO** (0 ALTA, 0 MEDIA, 3 BAJA informativas) |

## 1. Tipo de auditoría

Validación de implementación (Modo C) sobre código y pruebas de HW-F00/HW-F01: pipeline de
gobierno ejecutado por QA en la máquina de trabajo, revisión de código fuente contra las
specs `m0`/`m12` (RF-M0-01, RF-M0-02, RF-M12-02, RF-M9-03), constitución (arts. 2, 3, 5 y 8),
regla del puente técnico y criterios de gobierno de fases. Lectura sin modificaciones; la
única escritura de este informe es este archivo.

## 2. Resultados de pruebas y seguridad (ejecución real, 2026-12-19)

Pipeline constitución art. 9 (formatear → compilar → probar), SDK .NET 10.0.401:

| Comando | Resultado |
|---|---|
| `dotnet format --verify-no-changes` MeXtream.Hub | exit 0 — sin desviaciones |
| `dotnet format --verify-no-changes` MeXtream.Windows | exit 0 — sin desviaciones |
| `dotnet build` MeXtream.Hub (Debug) | Correcto — 0 advertencias, 0 errores |
| `dotnet build` MeXtream.Windows (Debug) | Correcto — 0 advertencias, 0 errores |
| `dotnet test` MeXtream.Hub.Tests | **6/6 superadas**, 0 fallos, 822 ms |
| `dotnet test` MeXtream.Windows.Tests | **70/70 superadas**, 0 fallos, 1 s |

Los recuentos coinciden con los reportados por Backend (6/6) y Frontend (70/70) en el canal.

Cobertura de las suites (nombres de prueba verificados en `tests/`):

- Hub: health 200 con `serverTimeUtc`; cabecera `X-Server-Time` en toda respuesta; sobre de
  error con causa+acción para 404/405; excepciones no controladas sanitizadas (solo tipo y
  traceId al log, sin detalle crudo); contrato EF de `schema_migrations` (id, aplicada_en).
- Windows: versión centralizada desde ensamblado (fase N = v0.N.0); parseo de endpoint;
  cliente health con huella fijada TLS 1.2/1.3, cotejo constante-temporal y verificación de
  que `X-Server-Time` == `serverTimeUtc` (rechaza respuestas inconsistentes); estados de
  conexión (Comprobando/Conectado/Sin configurar/Fallo de certificado/No disponible) con
  `Reintentar`; tokens de tema solo oscuro; arquitectura MVVM (ViewModels sin referencias a
  WPF); recursos; formato regional de fechas.

### Seguridad y privacidad (arts. 5)

- `01_mextream_windows/src`: 0 coincidencias de contraseñas, cadenas de conexión o IPs.
- `01_mextream_hub` fuente: sin cadena de conexión embebida (viene por entorno; sin
  appsettings con secretos; `mextream.env.example` solo marcadores).
- Escaneo de `192.168.` en código, scripts y documentos de la línea: 0 coincidencias.
- Logs del middleware de errores: tipo de excepción + traceId; sin secretos ni datos de usuario.
- Huella SHA-256 pública del certificado presente en `HubPinnedCertificate.Sha256` y en la
  tarea T-BE-05: valor público (no secreto); consistente código ↔ tarea ↔ `tls/fingerprint.sha256`
  según reporte de Backend.
- Despliegue (documentado y verificado por Backend en servidor): contenedor sin root
  (10001:10001), `no-new-privileges`, `read_only` + `/tmp` tmpfs, 5081 publicado solo en la IP
  LAN (nunca `0.0.0.0`), `restart: unless-stopped`.

### Gobiernos de arquitectura

- Art. 2: dependencias exactas del plan aprobado (EF Core 10.0.16 + Npgsql 10.0.4 en Hub;
  Windows sin paquetes externos — MVVM a mano); xUnit/Test SDK solo en proyectos de prueba;
  Hub publicado `linux-x64`, cliente para Windows. Sin dependencias no justificadas.
- Art. 3: `MeXtream.Hub.Core` sin referencias a UI/BD/red (csproj limpio) y
  `ViewModelArchitectureTests` lo fija.
- Art. 8: sin `catch` vacíos; todo error de API sale con código, mensaje, acción y traceId.
- Puente técnico (AGENTS §10): plan y tarea declaran «sin porteo» en ambas fases; barrido de
  «ViuStream/Ported» en el código: 0 referencias. Correcto: en HW-F00/F01 no se porta nada.

## 3. UI en su estado actual

Limitación declarada: QA no tiene control de escritorio en esta sesión, por lo que **no
ejecuté una verificación visual propia** de la ventana en `1280×800` y `960×600`. La
verificación visual la aportó Frontend en vivo sobre el Hub real (caída y recuperación con
marcas de hora 08:21:08Z / 08:22:46Z en ambas resoluciones, T-INT-01 `[x]`) y el Orquestador
confirmó el checklist. Sobre el código y recursos, todo lo exigido está presente y es
coherente con esa evidencia:

- Ventana: `Width=1280 Height=800`, `MinWidth=960 MinHeight=600`, centrada (RF-M0-03).
- Barra inferior delgada a todo el ancho, 3 columnas: estado a la izquierda (`HubStatusView`
  con indicador de color + título + mensaje + botón `Reintentar` con visibilidad controlada),
  `MeXtream Visor v0.1.0` centrado (formateado desde `AppVersion`, única fuente), créditos a
  la derecha (`Strings.StatusCredits`, cadena literal dictada por el dueño — la única
  excepción al español en UI, por instrucción expresa de 2026-12-19).
- 5 pestañas fijas en orden exacto RF-M0-03 (Inicio, Películas, Series, TV en vivo, Mi
  espacio), títulos desde `Strings.resx` en español, iconos desde `AssetPaths`.
- Tema oscuro único: `ThemeTokens` con tokens fijos, sin diccionario claro;
  `ThemeTokensTests` lo garantiza (RF-M0-01).
- Estado del Hub con causa legible y acción (art. 8) y `LiveSetting="Polite"` para lectores
  de pantalla.
- Textos: todos vía `Strings.resx` en español (art. 7); sin literales de UI sueltos.

## 4. Matriz de cumplimiento (criterios del encargo)

| Criterio | Estado |
|---|---|
| `dotnet test` Hub | PASA (6/6) |
| `dotnet test` Windows | PASA (70/70) |
| `dotnet build` ambos | PASA (0 warnings, 0 errores) |
| `dotnet format --verify-no-changes` ambos | PASA |
| Tareas `[x]` con respaldo (F00 10/10, F01 6/6) | PASA |
| Checklist manual plan HW-F01 | PASA (4/4 marcado; health y reinicio verificados con evidencia real según reportes y casillas) |
| UI 1280×800 / 960×600 | NO VERIFICADO POR QA (sin control de escritorio); evidencia documental de Frontend presente |
| Barra inferior 3 columnas + versión centrada + créditos | PASA (código) |
| Versión `v0.1.0` centralizada | PASA (única declaración en csproj; UI derivada) |
| 8 assets + copia idéntica en `02_Diseno/Windows/Assets/` | PASA (8/8 mismo nombre, SHA-256 idéntico) |
| Health HTTPS con huella fijada y `X-Server-Time` | PASA (código + pruebas + evidencia de servidor en reportes) |
| Migración EF aplicada al arrancar | PASA (código `Migrate()`; aplicada `20261219000000_InitialSchemaMigrations` según reporte de Backend; no se tocó el servidor en esta auditoría) |
| Puente: sin porteo indebido, kickoff presente | PASA |
| Secretos/IPs en repo | PASA (0 coincidencias) |
| Art. 2, 3, 5, 8 constitución | PASA |

## 5. Hallazgos (todos BAJA, no bloqueantes, sin corrección aplicada)

1. **[BAJA] `01_mextream_hub/src/MeXtream.Hub/Middleware/ErrorEnvelopeMiddleware.cs:105-106`**
   — `WriteEnvelopeAsync` fija `X-Server-Time` con `DateTimeOffset.UtcNow` en lugar del
   `TimeProvider` inyectado que usan `ServerTimeMiddleware` y `HealthController`. Con reloj
   simulado en pruebas, un error HTTP y su cabecera podrían no coincidir con el árbitro de
   recencia. Responsable sugerido: Rio (Backend). Sin impacto en producción.
2. **[BAJA] `03_Documentacion/linea_principal/fase0_hub_win_task.md:15` (T-BE-06)**
   — El texto de la tarea sigue describiendo la unidad `mextream-hub.service` de systemd como
   instalada, mientras el diseño final fue Docker sin systemd en el host. La desviación está
   correctamente registrada en `fase0_hub_win_backend.md` §4 y en la guía de Backend, pero
   quien lea solo la tarea verá un hecho desactualizado. Responsable sugerido: Rio/Orquestador
   (documentación), sin cambiar IDs ni criterios (art. 1).
3. **[BAJA] Rotación de la huella fijada** — `HubPinnedCertificate.Sha256` es constante de
   compilación; renovar el certificado del Hub obligará a recompilar el cliente. Es la única
   ruta segura para HW-F01; anotar para que Rose considere un mecanismo de rotación antes de
   fases con distribución real (HW-F24/F25). Responsable sugerido: Rose (Arquitecta), sin
   acción ahora.

## 6. Casillas y archivos

- No se marcó ni desmarcó ninguna casilla; no se modificó código, planes, tareas, `BOARD.md`
  ni ningún otro archivo. Este `.md` es el único artefacto escrito por la auditoría.
- Sin commit, sin push, sin cambio de rama; `dev/winhub` conserva sus cambios sin confirmar.
- `05_Gestion/.env` no fue leído ni citado con valores.

## 7. Decisión

**ESTADO: APROBADO.** Las fases HW-F00 y HW-F01 cumplen specs, constitución, regla del puente
y criterios del encargo; las tres observaciones BAJA no requieren ciclos de corrección y se
transfieren como notas a fases futuras. La verificación visual de la UI queda respaldada por
la evidencia documental de Frontend/Orquestador, con la salvedad de que QA no pudo repetirla
por no tener control de escritorio.
