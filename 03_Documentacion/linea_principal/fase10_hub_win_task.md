# Fase 10 Hub+Windows (HW-F10) - Tareas de fichas y colecciones

- **Cubre:** RF-M5-01, RF-M2-06
- **Rama de trabajo:** `dev/winhub` (Hub y Windows juntos; mergea a `main`)
- **Kickoff:** leer `03_Documentacion/puente_tecnico.md` (sección 2, solo lectura). Sin porteo

## Backend

- [ ] **T-BE-01:** Endpoint de ficha por ítem con el contenido ya filtrado por el perfil solicitante. | Cubre: RF-M5-01 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Catalog/ItemDetail*` | Hecho cuando: la ficha de un adulto oculto responde no disponible para el perfil infantil
- [ ] **T-BE-02:** Toggle de favorito, me gusta, ver después, colección y etiqueta con hora del servidor. | Cubre: RF-M2-06 | Archivo: `01_mextream_hub/src/MeXtream.Hub.Core/Profiles/UserData*` | Hecho cuando: el estado devuelto coincide con el guardado y persiste tras reiniciar el Hub

## Frontend

- [ ] **T-FE-01:** Vista de ficha de película y de serie con episodios, acciones personales y respaldo sin imagen. | Cubre: RF-M5-01, RF-M2-06 | Archivo: `01_mextream_windows/src/MeXtream.Windows/Views/ItemDetail*` | Hecho cuando: sin imagen se ven iniciales legibles y los toggles responden al instante

## Integración

- [ ] **T-INT-01:** Un favorito marcado en la ficha aparece en Mi espacio filtrado por el mismo perfil. | Cubre: RF-M2-06 | Hecho cuando: el título aparece en Mi espacio del perfil correcto y no en otro
