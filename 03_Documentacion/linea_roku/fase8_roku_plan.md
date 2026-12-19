# Fase 8 Roku (R-F07) - Búsqueda con teclado del mando

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Roku, rama `dev/roku`, sin merge a `main`
- **Mapa:** R-F07. **Cubre:** RF-M6-01 a RF-M6-05 (cliente Roku; RF-M6-05 es propio de esta línea)

## 1. Decisión de arquitectura

- La búsqueda la sirve el Hub (HW-F15); el canal aporta el teclado en pantalla indispensable para escribir con el mando.
- Debounce de escritura: la consulta sale al parar de teclear, nunca en cada pulsación, para no saturar la LAN ni el Hub.

## 2. Contratos congelados antes de programar

- Consume `GET /api/v1/search` de HW-F15 con texto ya filtrado por perfil y plataforma en el servidor.
- Resultados agrupados por tipo, con el mismo criterio de vacío explicado.

## 3. Archivos afectados

- Backend: `01_mextream_roku/source/Search*`
- Frontend: `01_mextream_roku/components/Search*` y teclado en pantalla

## 4. Comandos exactos

```powershell
.\tools\package.ps1 -SourceDir 01_mextream_roku
.\tools\deploy.ps1 -SourceDir 01_mextream_roku -DeviceIp <IP_DEL_ROKU_EN_MODO_DESARROLLADOR>
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sin porteo en esta fase.

## 6. Resultado ejecutable y checklist manual

Resultado: búsqueda completa sin ratón ni teclado físico.

- [ ] Escribir una palabra solo con el mando y obtener resultados
- [ ] La búsqueda sin acentos coincide con la escrita con acentos
- [ ] Con perfil infantil, ningún bloqueado aparece en los resultados
- [ ] Teclear rápido no dispara una consulta por pulsación

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M6-01 | Buscador global en el cliente |
| RF-M6-02 | Criterios servidos por el Hub |
| RF-M6-03 | Índice del Hub consumido |
| RF-M6-04 | Filtro por plataforma ya aplicado |
| RF-M6-05 | Teclado en pantalla para el mando |
