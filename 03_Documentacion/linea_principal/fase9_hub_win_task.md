# Fase 9 Hub+Windows (HW-F09) - Tareas de Inicio y Mi espacio

- **Cubre:** RF-M0-04, RF-M0-05, RF-M0-06
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md` (sección 2, solo lectura). Sin porteo

## Backend

- [ ] **T-BE-01:** Compositor de Inicio en el Hub: hero, continuar, novedades si hay, fila diaria y filas de saga y género del perfil. | Cubre: RF-M0-04 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Discovery/HomeComposer*` | Hecho cuando: un bloque sin contenido para el perfil no llega al cliente
- [ ] **T-BE-02:** Semilla diaria compartida entre hero y fila diaria, con sesgo a gustos y aleatoria filtrada sin señales. | Cubre: RF-M0-05 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Discovery/DailySeed*` | Hecho cuando: hero y fila diaria coinciden en semilla y cambian solo al cambiar el día
- [ ] **T-BE-03:** Contrato de Mi espacio con los 5 bloques y configuración de filas persistente por perfil. | Cubre: RF-M0-06 | Archivo: `01_mextream_hub/src/MeXtream.Hub/Controllers/HomeController.cs` | Hecho cuando: poner sagas a 0 omite la fila al instante siguiente

## Frontend

- [ ] **T-FE-01:** Inicio que presenta los bloques del Hub con esqueletos de carga y sin contenido brincando. | Cubre: RF-M0-04 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/Home*` | Hecho cuando: durante la carga se ven esqueletos y nunca huecos
- [ ] **T-FE-02:** Hero rotativo cada 9 segundos con pausa al interactuar, navegación manual y respeto de reducir movimiento. | Cubre: RF-M0-05 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/Components/Hero*` | Hecho cuando: con reducir movimiento activo no hay rotación automática
- [ ] **T-FE-03:** Pestaña Mi espacio con Ver todo y vaciado instantáneo al quitar un favorito. | Cubre: RF-M0-06 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/MySpace*` | Hecho cuando: quitar un favorito lo retira de la fila sin recargar la pestaña

## Integración

- [ ] **T-INT-01:** Verificar que ningún título bloqueado por el perfil aparece en hero, filas ni Mi espacio. | Cubre: RF-M0-04, RF-M0-06 | Hecho cuando: con perfil infantil se recorren las tres superficies sin contenido bloqueado
