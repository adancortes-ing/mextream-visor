# MeXtream Visor — Módulo M9: Seguridad y emparejamiento

| Campo | Valor |
|---|---|
| Producto | MeXtream Visor |
| Documento | Especificación del módulo M9 |
| Versión | 0.1 |
| Estado | BORRADOR |
| Plataformas | Hub (autoridad de confianza), Windows/Roku/Android (clientes) |
| Herencia | Borrador `hub_v1_spec.md` (RFH-11/12/15/18) |

---

## 1. Contexto y objetivo

M9 define la confianza en la red de la casa: quién puede hablar con el hub, con qué
credenciales y qué pierde al ser revocado. El modelo es sencillo y de un solo candado: un
código de 6 dígitos de un solo uso mostrado en el panel autoriza a un dispositivo; de ahí en
adelante ese dispositivo tiene su credencial hasta que el administrador la revoque.

Principios heredados y ratificados: el hub es la única autoridad; ningún cliente guarda
credenciales del proveedor; todo queda en la red local; sin hub no hay sincronización ni URLs
nuevas.

---

## 2. Actores y roles

| Actor | Alcance en este módulo |
|---|---|
| Administrador | Genera códigos, ve dispositivos, renombra y revoca desde el panel |
| Cliente emparejado | Habla con el hub con su credencial; navega, sincroniza y reproduce |
| Cliente no emparejado | No accede a nada; solo ve la pantalla de emparejamiento |
| Proveedor | Único interlocutor externo; nunca recibe tráfico de desconocidos |

---

## 3. Historias de usuario

- **HU-M9-01**: Como dueño, quiero emparejar una TV o un teléfono con un código de un solo uso
  para dar acceso sin compartir contraseñas.
- **HU-M9-02**: Como dueño, quiero revocar un dispositivo al instante cuando deja de ser de
  confianza o lo venden.
- **HU-M9-03**: Como usuario, quiero saber con claridad por qué no puedo entrar (sin
  emparejar, sin hub, revocado) y qué hacer al respecto.

---

## 4. Requisitos funcionales (agrupados por núcleo)

### RF-M9-01 — Emparejamiento por código de un solo uso

- `EL SISTEMA` (panel) muestra un código de 6 dígitos que es **de un solo uso** y caduca a los
  5 minutos de generarse (o antes si se usa); cada emparejamiento exige generar uno nuevo.
- `CUANDO` un cliente en la red local introduce el código vigente, `EL SISTEMA` (hub) crea el
  vínculo de confianza, entrega su credencial de cliente y lo registra en la lista de
  dispositivos.
- `EL SISTEMA` (panel) anuncia cada conexión nueva al momento (nombre y fecha).
- `EL SISTEMA` (cliente) se propone a sí mismo con un nombre automático (modelo de TV, nombre
  del PC); el administrador puede renombrarlo desde el panel.
- `EL SISTEMA` rechaza todo cliente sin credencial válida; las apps muestran el flujo de
  emparejamiento (Roku con el mando, Android y Windows con teclado).
- `SI` el tope de 8 dispositivos está completo, `ENTONCES EL SISTEMA` exige revocar uno antes
  de emparejar el siguiente.

**Hecho cuando:**
- Un código usado una vez no sirve para un segundo dispositivo.
- Un código expirado no empareja nada y avisa de que hay que generar otro.
- La lista del panel refleja cada dispositivo con su nombre, fecha y última conexión.

### RF-M9-02 — Alcance del acceso de un cliente

- `EL SISTEMA` (cliente emparejado) consume del hub: catálogo con marcas de compatibilidad,
  guía, datos de perfil, búsqueda, fila diaria y similares, y URLs de reproducción resueltas.
- `EL SISTEMA` (cliente) nunca recibe usuario y contraseña del proveedor por separado; la URL
  jugable puede llevar la cuenta incrustada por protocolo del proveedor (M5) y viaja solo por
  la red local.
- `EL SISTEMA` (hub) rechaza toda petición de un cliente no emparejado o revocado.
- `CUANDO` el hub no responde, el cliente navega con su caché (M10); la sincronización, la
  búsqueda y las URLs nuevas de reproducción requieren el hub.

**Hecho cuando:**
- Un cliente revocado deja de recibir catálogo, guía y URLs de inmediato.
- Ningún registro, diagnóstico o exportación contiene la credencial del cliente ni la cuenta
  del proveedor.
- El flujo de cada plataforma termina con el cliente operativo y nombrado en el panel.

### RF-M9-03 — Red local estricta y privacidad

- `EL SISTEMA` (hub) expone su servicio únicamente en la red local; no abre acceso desde
  Internet ni ofrece túneles o remotos.
- `EL SISTEMA` no envía telemetría ni datos de uso a terceros; su único interlocutor externo
  es el proveedor de la fuente.
- `EL SISTEMA` (hub) registra los accesos de clientes (entradas, revocaciones, rechazos) sin
  tokens ni datos personales.

**Hecho cuando:**
- Desde fuera de la red el hub no responde en ninguna vía.
- El historial de accesos del panel sirve para auditar sin exponer nada.

### RF-M9-04 — Revocación y ciclo de vida de dispositivos

- `CUANDO` el administrador revoca un dispositivo, `EL SISTEMA` invalida su credencial al
  instante y las apps dejan de servirle, incluida la sesión en curso, que se interrumpe de
  forma segura.
- `EL SISTEMA` (cliente revocado) muestra que fue revocado y que necesita re-emparejarse.
- `CUANDO` un cliente se reinstala o borra sus datos locales y pierde la credencial,
  `EL SISTEMA` (cliente) vuelve al flujo de emparejamiento.
- `CUANDO` el hub se restablece de fábrica (M10), `EL SISTEMA` invalida todas las
  credenciales y los clientes vuelven a emparejarse.
- `EL SISTEMA` (cliente) guarda su credencial en el almacén seguro propio de su plataforma y
  nunca la registra ni la expone.

**Hecho cuando:**
- Revocar mientras el dispositivo reproduce corta la reproducción con aviso claro.
- Un cliente borrado/reinstalado se recupera emparejando de nuevo sin perder su caché
  (los datos de la casa están en el hub).
- Tras un restablecimiento del hub, ningún token viejo abre nada.

---

## 5. Propuestas de valor añadido (aceptadas vs. descartadas)

| Propuesta | Decisión |
|---|---|
| Código de un solo uso con caducidad de 5 minutos | **Aceptada** |
| El código basta (sin aceptación extra en el panel), con anuncio de conexión nueva | **Aceptada** |
| Nombre automático del dispositivo + renombrable en el panel | **Aceptada** |
| Tope de 8 dispositivos con exigencia de revocar | **Aceptada** (M8) |
| Acceso remoto o túnel al hub | **Descartado**: solo red local |
| Credenciales de proveedor en clientes "por si acaso" | **Descartado** para siempre |

---

## 6. Requisitos no funcionales

| ID | Criterio verificable |
|---|---|
| RNF-M9-01 | La validación de credencial añade menos de 100 ms por petición en red local. |
| RNF-M9-02 | La credencial de cliente se guarda con el mecanismo seguro nativo de cada plataforma. |
| RNF-M9-03 | Ningún token, código o credencial aparece en registros, diagnóstico o exportaciones. |
| RNF-M9-04 | La revocación surte efecto en menos de 1 s para el dispositivo afectado. |
| RNF-M9-05 | El transporte hub↔cliente dentro de la red local sigue el modelo de confianza que defina la Arquitecta (código/token), sin credenciales del proveedor en tránsito por separado. |

---

## 7. Casos límite

| ID | Situación | Comportamiento esperado |
|---|---|---|
| E-M9-01 | Código expirado o ya usado | El cliente avisa de que hay que generar otro; nada se empareja. |
| E-M9-02 | Dos clientes usan el mismo código casi a la vez | El primero gana (un solo uso); el segundo avisa de código inválido. |
| E-M9-03 | Noveno dispositivo al tope | Se exige revocar uno; el panel lo explica. |
| E-M9-04 | Revocación del dispositivo en uso | Sesión interrumpida de forma segura con aviso de revocado. |
| E-M9-05 | Cliente offline cuando se le revoca | Se entera al intentar hablar con el hub; su caché local sigue navegable. |
| E-M9-06 | Hub restablecido de fábrica | Todas las credenciales inválidas; clientes piden re-emparejar. |
| E-M9-07 | Cliente reinstalado con credencial borrada | Vuelve al flujo de emparejamiento; la caché local se conserva. |
| E-M9-08 | Cliente revocado reintenta con su token viejo | Rechazo limpio y aviso de revocado; sin intentos infinitos. |
| E-M9-09 | Hub sin conexión a Internet | El servicio a los clientes de la casa sigue funcionando; solo la sync falla. |
| E-M9-10 | Intento de acceso desde fuera de la red | Sin respuesta; queda registrado si es interno a la red. |
| E-M9-11 | Credencial filtrada | La revocación es el único remedio y es inmediata; los códigos de un solo uso limitan la ventana. |
| E-M9-12 | Nombre de dispositivo duplicado en el panel | Permitido con distinción por fecha/identidad; el administrador puede renombrar. |

---

## 8. Fuera de alcance de este módulo

- Acceso remoto, túneles o exposición a Internet.
- Cuentas de usuario en la nube o Multi-factor de terceros.
- Cifrado de la credencial del cliente a mano (cada plataforma usa su almacén nativo).
- Políticas de respaldo del hub (M10) y de actualización del propio hub (M12).
- Autenticación contra el proveedor desde clientes (nunca: solo el hub).

---

## 9. Dudas abiertas

1. `[NECESITA ACLARACIÓN]` ¿El cliente desemparejado conserva su caché local navegable
   (propuesto: sí, la caché es suya) o se borra al revocar?
2. `[NECESITA ACLARACIÓN]` Modelo exacto de transporte seguro hub↔cliente: lo fija la
   Arquitecta (token por sesión, TLS local, etc.); la spec solo exige sin secretos del
   proveedor en tránsito por separado.

---

## 10. Resumen de decisiones del módulo

| Tema | Decisión |
|---|---|
| Código | 6 dígitos, un solo uso, caduca a los 5 minutos |
| Autorización | El código basta; el panel anuncia la conexión nueva |
| Identidad | Nombre automático del cliente, renombrable en el panel |
| Tope | 8 dispositivos; el noveno exige revocar |
| Revocación | Inmediata, incluida la sesión en curso; aviso de revocado en el cliente |
| Alcance | Catálogo, guía, datos, búsqueda, URLs: solo clientes emparejados |
| Red | Solo local; sin acceso remoto; sin telemetría |
| Credenciales | Proveedor solo en el hub; credencial de cliente en almacén nativo |
| Reinstalación | Cliente re-empareja; la caché local se conserva; restablecer el hub revoca todo |
