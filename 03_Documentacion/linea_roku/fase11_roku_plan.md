# Fase 11 Roku (R-F10) - Consumo del remux

- **Estado:** PROPUESTO (pendiente auditoría QA de tareas)
- **Línea:** Independiente Roku, rama `dev/roku`, sin merge a `main`
- **Mapa:** R-F10. **Cubre:** RF-M11-01, RF-M11-02 (partes cliente)

## 1. Decisión de arquitectura

- Roku no convierte: consume la marca de viabilidad del Hub y reproduce el archivo convertido que el Hub sirve solo en la red local (art. 4 enmendado, HW-F22).
- Si el título está marcado no convertible para Roku y sin convertir, la ficha lo explica y ofrece las vías que la spec prevé, nunca un intento de reproducción a ciegas.

## 2. Contratos congelados antes de programar

- Consume `compatibility` de HW-F06 y la URL servida por el Hub de HW-F22 para el título en estado `ready`.
- El estado obsoleto (origen actualizado por el proveedor) se presenta como recarga pendiente, sin dejar el título roto.

## 3. Archivos afectados

- Backend: `01_mextream_roku/source/Playback*`
- Frontend: `01_mextream_roku/components/ItemDetail*`

## 4. Comandos exactos

```powershell
.\tools\package.ps1 -SourceDir 01_mextream_roku
.\tools\deploy.ps1 -SourceDir 01_mextream_roku -DeviceIp <IP_DEL_ROKU_EN_MODO_DESARROLLADOR>
```

## 5. Kickoff puente técnico

Leer `03_Documentacion/puente_tecnico.md`. Sin porteo en esta fase.

## 6. Resultado ejecutable y checklist manual

Resultado: un título convertido por el Hub se reproduce en Roku.

- [ ] Convertir un título no compatible desde Windows y reproducirlo en Roku
- [ ] Un título aún sin convertir muestra su estado explicado en la ficha
- [ ] El video del proveedor sigue yendo directo al Roku en los títulos sin convertir
- [ ] Fuera de la red local, el archivo convertido no se sirve

## 7. Trazabilidad

| RF | Componente |
|---|---|
| RF-M11-01 | Marca de viabilidad presentada en el cliente |
| RF-M11-02 | Consumo del servido local del convertido |
