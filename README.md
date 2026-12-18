# 🎬 MeXtream Visor

Reproductor personal de IPTV, local y multiplataforma: TV en vivo, películas y series
organizadas con criterio propio, para el escritorio de Windows, la TV con Roku y el teléfono
Android, alimentados por un servidor central de la casa (el Hub).

## 📖 Descripción

MeXtream Visor conecta con la suscripción IPTV del usuario (Xtream o lista M3U) y la convierte
en una experiencia de sala ordenada y fiable. Un único servidor central sincroniza el
catálogo, normaliza los nombres, calcula la clasificación y sirve la guía de televisión; los
dispositivos de la casa son clientes emparejados que comparten perfiles, favoritos y
progreso. El contenido del proveedor se reproduce en directo; el servidor nunca intermedia el
video. 🛡️ Sin telemetría, sin cuentas en la nube y sin dependencia de la app del proveedor.

## ✨ Características principales

- 📡 **TV en vivo** con lista de canales, favoritos, historial y guía por canal (hoy + mañana)
  obtenida y servida por el Hub.
- 🧹 **Catálogo normalizado**: títulos limpios, año y calidad deducidos, géneros reales
  (sin ruido del proveedor) y sagas curadas.
- 🧩 **Compatibilidad por plataforma**: el catálogo declara qué es reproducible en cada
  dispositivo; la conversión bajo demanda (remux) abre el contenido no compatible.
- 👨‍👩‍👧 **Perfiles compartidos** en toda la casa, con PIN parental único y bloqueo infantil
  aplicado por el servidor.
- ⏯️ **Continuar viendo real**: progreso por episodio, reanudación exacta y salto automático
  al siguiente episodio en cualquier dispositivo.
- 🔍 **Búsqueda central** con resultados por tipo, insensible a acentos, filtrada por perfil.
- 🌅 **Inicio tranquilo**: hero, selección diaria con sesgo a los gustos y filas de sagas y
  géneros rotando.
- 🔒 **Privacidad local**: credenciales solo en el Hub, emparejamiento por código de un solo
  uso, revocación de dispositivos y cero telemetría.
- 💾 **Respaldo y exportación** de datos de usuario sin secretos.

## 🧱 Módulos principales del sistema

El producto se especifica en módulos transversales, definidos una vez y adaptados por
plataforma (`03_Documentacion`):

| Módulo  | Alcance                                                |
| ------- | ------------------------------------------------------ |
| **M0**  | 🎨 Identidad visual, idioma y shell por plataforma     |
| **M1**  | 📥 Fuente del proveedor y ciclo de sincronización      |
| **M2**  | 🗂️ Catálogo, normalización, taxonomía y compatibilidad |
| **M3**  | 🔐 Perfiles, PIN parental y reglas de contenido        |
| **M4**  | 📺 TV en vivo y guía EPG                               |
| **M5**  | 🎞️ Películas, series y reproducción (VOD)              |
| **M6**  | 🔎 Búsqueda global                                     |
| **M7**  | 🌟 Inicio y descubrimiento editorial                   |
| **M8**  | ⚙️ Ajustes de usuario y panel de administración         |
| **M9**  | 🛡️ Seguridad, emparejamiento y red local                |
| **M10** | 🗄️ Datos, caché y respaldo                             |
| **M11** | 🔁 Remux (conversión de formatos bajo demanda)         |
| **M12** | 📦 Entrega, instalación y actualización                |

## 🛠️ Tecnologías

- 🪟 **Cliente Windows**: .NET (C#) con WPF + MVVM; reproducción con libmpv.
- 🖥️ **Hub**: servicio residente en la red local con base de datos PostgreSQL y panel web
  de administración.
- 📺 **Roku**: canal nativo de la plataforma (BrightScript / SceneGraph), instalado en modo
  desarrollador.
- 📱 **Android**: aplicación nativa (teléfono y tablet), instalada por paquete directo.
- ✅ **Calidad**: pruebas automatizadas sin red ni credenciales reales; documentación y
  especificaciones en español; interfaz de producto en español.

## 🗂️ Organización del proyecto

Monorepo con una carpeta de código por plataforma y documentación separada. En esta etapa de
inicialización (`M0`) la raíz del repositorio se rastrea así:

```
MeXtream Visor/
├── 01_mextream_windows/  (cliente Windows: .NET con C#, WPF + MVVM y libmpv)
├── 01_mextream_hub/      (Hub: servicio residente, PostgreSQL y panel web)
├── 01_mextream_android/  (app nativa Android de teléfono y tablet)
├── 01_mextream_roku/     (canal Roku: BrightScript / SceneGraph)
├── 03_Documentacion/     (constitución y especificaciones por módulo)
├── AGENTS.md             (manual técnico del monorepo)
├── BOARD.md              (tablero operativo SDD)
├── INFO.md               (mapa del proyecto)
├── README.md             (esta presentación)
├── LICENSE               (licencia GNU GPLv3)
└── .gitignore            (gobierno de archivos)
```

Las carpetas `02_Diseno/`, `04_Recursos/`, `05_Gestion/`, `06_Testing/` y `07_Releases/` no se
rastrean en Git: solo entran código fuente y documentos de texto.

🌿 **Modelo de ramas:** `main` recibe el merge de Windows y Hub. Android y Roku se mantienen
siempre en su propia rama de desarrollo, sin merge a `main`.

🔒 **Licencia:** el proyecto se distribuye bajo la licencia **GNU General Public License v3.0
(GPLv3)**; el texto completo está en `LICENSE`.

📐 Reglas de convivencia del proyecto (stack, estilo, gobierno de la documentación y calidad)
viven en `AGENTS.md` de la raíz, en `03_Documentacion/constitucion.md` y en las especificaciones
por módulo.
