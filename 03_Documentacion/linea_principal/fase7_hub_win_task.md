# Fase 7 Hub+Windows (HW-F07) - Tareas de perfiles y PIN

- **Cubre:** RF-M3-01 a RF-M3-05
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md` (sección 2, solo lectura). Sin porteo

## Backend

- [ ] **T-BE-01:** CRUD de perfiles compartidos en el Hub sin exponer PIN ni hash en ninguna respuesta. | Cubre: RF-M3-01 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Profiles/` | Hecho cuando: crear y editar un perfil responde solo con datos públicos del perfil
- [ ] **T-BE-02:** PIN parental con hash robusto, definición solo desde escritorio o panel y bloqueo temporal tras intentos. | Cubre: RF-M3-02 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/UseCases/Parental*` | Hecho cuando: la búsqueda del PIN en claro en registros y respuestas da 0 coincidencias
- [ ] **T-BE-03:** Reglas de perfil infantil y ocultación global de adulto aplicadas en cada consulta del Hub. | Cubre: RF-M3-03, RF-M3-04 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Profiles/` | Hecho cuando: el perfil infantil no recibe ningún ítem bloqueado en ninguna lista
- [ ] **T-BE-04:** Datos personales por perfil con recencia decidida por la hora de guardado del servidor. | Cubre: RF-M3-05 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Profiles/UserData*` | Hecho cuando: dos cambios del mismo perfil se ordenan por la hora del servidor, no por el reloj del cliente

## Frontend

- [ ] **T-FE-01:** Selector y gestión de perfiles en Windows con pedido de PIN y mensajes con causa y acción. | Cubre: RF-M3-01, RF-M3-02 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/Profiles*` | Hecho cuando: cambiar de perfil re-renderiza el shell sin datos cruzados del perfil anterior
- [ ] **T-FE-02:** El shell aplica el filtrado del perfil en Inicio, filas y buscador. | Cubre: RF-M3-03, RF-M3-04 | Archivo: `01_mextream_windows/src/MeXtream.Windows/ViewModels/Shell*` | Hecho cuando: ningún contenido bloqueado aparece en hero, filas ni Mi espacio del infantil

## Integración

- [ ] **T-INT-01:** Verificación cruzada escritorio-Hub: un favorito de un perfil se ve solo en ese perfil. | Cubre: RF-M3-05 | Hecho cuando: el favorito creado en Windows se lee con el mismo perfil y no con otro
