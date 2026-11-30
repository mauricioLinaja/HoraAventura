# Especificación Técnica y de Dirección de Arte · Rediseño del Lobby 3D (`TAREA 09`)

**Proyecto:** `HORA AVENTURA: FRACTURED REALMS`
**Supervisor y Director de Arte/UI:** Antigravity
**Desarrollador Principal:** Codex
**Imagen Conceptual de Referencia:** [`docs/evidence/tarea09/lobby_concept_reference.jpg`](evidence/tarea09/lobby_concept_reference.jpg)
**Escena Objetivo:** `Assets/_HoraAventura/Scenes/Multiplayer/SalaMultijugador.unity`
**Scripts Objetivo:** `Assets/_HoraAventura/Scripts/Network/RealmLobbyView.cs`, `RealmSessionLobby.cs`, `RealmSession.cs`

---

## 1. Diagnóstico Técnico y Visual del Lobby Actual (`commit 510302d`)

La base funcional de red (NGO `2.14.0`, Unity Relay, LAN, autoridad del Host, selección de personaje, `Ready` y transición Cinemachine + Timeline) funciona correctamente, **pero la presentación visual y de UI tiene defectos concretos que la hacen lucir como un prototipo básico generado con rectángulos planos**:

1. **[HIGH] Carácter Unicode faltante en fuente `LiberationSans SDF` (`\u2713` → `\u25A1`):**
   - En `RealmLobbyView.cs` (línea 90): `readyLabel.text = isReady ? "✓  LISTO" : "¡LISTO!";`.
   - `LiberationSans SDF` no incluye el glifo `\u2713`, produciendo una advertencia en la consola de Unity y dibujando un cuadrado roto (`□ LISTO`).
2. **[HIGH] Panel contenedor huérfano vacío al entrar en una sala (`Subbarra` visible sin botones):**
   - En `RealmLobbyView.cs` (líneas 81–85), al entrar a una sala (`inRoom == true`) se desactivan individualmente `internet`, `lan`, `join`, `code` y `offline`, pero **el `GameObject` padre del panel contenedor morado queda activo y vacío** en la parte superior central tapando la parte superior de las columnas y portales.
3. **[HIGH] Tarjetas flotantes de plataformas (`plates[0..4]`) sobredimensionadas y tapando los 4 portales:**
   - En `RealmLobbyView.cs` (línea 121): las placas se proyectan en `platforms[i].position + new Vector3(0f, 2.05f, 0f)` con cajas rectangulares muy altas y opacas que caen exactamente encima del centro de los 4 portales, bloqueando los remolinos y solapándose entre sí.
4. **[HIGH] Ausencia de Retratos en el Selector de Héroes y falta del Panel Derecho de Escuadra (`ESCUADRA (1/5)`):**
   - Los 5 botones inferiores (`Finn`, `Jake`, `BMO`, `Dulce Princesa`, `Rey Helado`) son solo cajas rectangulares de color plano con texto, sin el retrato de cada personaje ni el título `SELECCIONA TU HÉROE`.
   - Falta el panel lateral derecho **`ESCUADRA (X/5)`** de la referencia, que lista las 5 plazas con icono/retrato del héroe, nombre del jugador, insignia de `Anfitrión` (corona), estado (`LISTO` / `En sala` / `Plaza libre`) e indicador de conexión.
5. **[HIGH] Composición de Cámara, Tamaño de Personajes y Escenario 3D vacío:**
   - El personaje central ocupa apenas ~18% de la altura de pantalla porque la cámara está demasiado alta y alejada, y `ShowHero` escala los modelos a `1.65 m` pero lejos del primer plano.
   - El escenario 3D carece de profundidad: el suelo es un disco oscuro liso sin relieve ni líneas/runas concéntricas ni reflejos especulares de los portales; los 4 portales tienen un aro blanco plano sin marco arquitectónico 3D ni pedestal; faltan los braseros laterales cálidos, los cristales/rocas emisivas en primer plano y las siluetas de montañas/islas flotantes en el horizonte oscuro.

---

## 2. Regla Inquebrantable: Conservar el 100% de la Funcionalidad Multijugador

Codex **NO debe eliminar ni romper** ninguna función ya probada en la TAREA 08/09:
- Crear sala por Internet (Unity Relay).
- Crear sala en LAN (`L-...`).
- Visualizar y copiar código de sala al portapapeles.
- Campo de texto y botón para unirse por código (Internet o LAN).
- Botón de jugar sin conexión (`PlayOffline`).
- Campo de alias sincronizado.
- Selección de los 5 personajes reales (`Finn`, `Jake`, `BMO`, `Dulce Princesa`, `Rey Helado`) con bloqueo de héroes ocupados por otros peers.
- Estados `Ready` (`LISTO`) y lanzamiento de partida (`¡JUGAR!`) restringido exclusivamente a la autoridad del Host (`session.IsHost && session.CanLaunch`), seguido de la cinemática `PlayableDirector` (`Inicio del viaje.playable`) hacia `ReinoDulce`.

---

## 3. Especificación de Diseño Visual y Arquitectónico (Fidelidad a la Referencia)

### 3.1. Paleta de Colores Oficial (Hex / RGBA)

- **Fondos y Paneles UI (Base oscura translúcida):**
  - Azul marino abisal (fondo de paneles principales): `#0B1021` (`RGBA: 11, 16, 33, 235`)
  - Azul noche elevado (interior de tarjetas y botones inactivos): `#141D38` (`RGBA: 20, 29, 56, 230`)
  - Violeta profundo (sombras ambientales y niebla lejana): `#18102B`
- **Acentos y Bordes UI:**
  - Dorado cálido (bordes de marcos, corona de Host, botón `UNIRSE` y botón `JUGAR`): `#F5B942` (borde luminoso `#FFD470`, relleno ámbar oscuro `#8C5A14` → `#D99326`)
  - Cian luminoso (selección activa de héroe, código de sala, anillos de plataforma activa): `#29E3FF`
  - Verde esmeralda (estado `LISTO` / indicador conectado): `#38F29C`
  - Texto primario: Blanco cálido `#F4F6FC` | Texto secundario: Azul grisáceo `#8FA4C7` | Título principal: Dorado `#F2C46D`
- **Colores Emisivos de los 4 Portales (HDR moderado para Bloom):**
  - **Reino Dulce (Izquierda 1):** Rosa magenta `#FF4DB8` / `#FF85D0`
  - **Reino Helado (Izquierda 2):** Cian hielo `#24E5FF` / `#8CF4FF`
  - **Reino de Fuego (Derecha 1):** Naranja fuego `#FF8C1A` / `#FFD166`
  - **Nocheosfera (Derecha 2):** Violeta abisal `#9D4EDD` / `#D08BFF`

### 3.2. Escenario 3D y Composición de Cámara

1. **Encuadre de Cámara Principal (`stageCamera` / Cinemachine):**
   - Bajar la altura de la cámara (`Y ≈ 1.85 m – 2.15 m`) y acercarla a la plataforma central (`Z ≈ -4.8 m a -5.4 m`, `FOV ≈ 45°–50°`) con un ligero contrapicado suave para que **el héroe central destaque en primer plano** (ocupando ~32%–38% de la altura de la pantalla, como el Rey Helado en la imagen conceptual) y los 4 portales se eleven majestuosamente detrás.
2. **Suelo del Observatorio y Plataforma Central:**
   - Suelo de piedra oscura pulida (`Smoothness = 0.68`, `Metallic = 0.25`) para que **refleje suavemente el color rosa, cian, naranja y violeta de los 4 portales**.
   - Sobre el suelo, alrededor de la plataforma central, añadir un **anillo rúnico/geométrico sutil en cian oscuro** (malla fina o decal emissivo de baja intensidad).
3. **Las 5 Plataformas Circulares (Distribución en V / Semicírculo):**
   - **1 Plataforma Central adelantada** (más cercana a cámara, con doble anillo cian luminoso y pequeños cristales decorativos de baja poli en sus bordes laterales).
   - **2 Plataformas a la izquierda** y **2 Plataformas a la derecha**, escalonadas hacia atrás en arco suave para que las 5 sean 100% visibles sin taparse entre sí.
   - Cada plataforma debe tener: base cilíndrica escalonada en bronce/latón oscuro + piedra (`Latón del observatorio.mat` / `Piedra índigo.mat`), superficie superior oscura y **anillo interior emisivo** (` Cyan` cuando está libre o esperando, `Verde esmeralda` cuando el jugador en esa plataforma está `LISTO`).
4. **Los 4 Portales Mágicos:**
   - Reemplazar el aro blanco plano actual por un **marco arquitectónico 3D estilizado** (arco de piedra oscura con biseles dorados/bronce y una gema/remate romboidal luminoso en la cúspide superior del arco, más un zócalo/escalón de piedra en la base).
   - El disco interior conserva el shader animado de remolino (`LobbyGlow.shadergraph`) ajustando el contraste entre las espirales brillantes y el núcleo profundo para que se lean las vetas del vórtice sin quemar la imagen a blanco puro.
   - Añadir una **luz puntual (`Point Light`) de corto alcance** al pie de cada portal con el color de su reino (rosa, cian, naranja, violeta) para bañar el suelo inmediatamente frente al portal.
5. **Arquitectura de Enmarcado y Fondo:**
   - **Columnas y Estandartes laterales:** Dos pilares arquitectónicos en los extremos izquierdo y derecho con un estandarte vertical violeta/dorado colgando y un **brasero con fuego cálido** (luz puntual naranja suave + partículas discretas) en la base de cada columna.
   - **Cristales en primer plano:** En las esquinas inferiores izquierda y derecha del escenario 3D (fuera de las plataformas), colocar un grupo pequeño de cristales facetados low-poly con emisión azul/violeta suave.
   - **Fondo lejano (Skybox / Horizonte):** Siluetas low-poly de montañas e islas flotantes lejanas con niebla/iluminación ambiental azul marino y violeta profundo (`RenderSettings.fog` exponencial suave).

### 3.3. Diseño de Interfaz Moderna (`uGUI` + `TextMeshPro` + Sprites 2D)

> **Prohibición de caracteres Unicode no soportados:** No usar `\u2713` ni emojis en `TextMeshProUGUI`. Usar sprites vectoriales/PNG generados por script o formas geométricas UI para iconos (corona, check, usuario, globo, red, ticket, mando, engranaje, copiar).

1. **Barra Superior (`Top Bar`, altura `64 px`, anclada arriba de extremo a extremo):**
   - Fondo `#0B1021` con línea inferior dorada (`2 px`, `#F5B942`).
   - **Izquierda:** Emblema romboidal dorado de La Fractura + título **`FRACTURED REALMS`** en dorado con espaciado elegante (`characterSpacing = 6`).
   - **Centro-Izquierda:** Indicador circular de estado (punto verde `#38F29C` cuando la sala está abierta o ámbar cuando está desconectado) + texto (`Sala abierta` / `Sin conexión` / `Conectando…`).
   - **Centro:** Bloque `CÓDIGO DE SALA` con píldora oscura bordeada en cian (`#29E3FF`) mostrando el código (`Q7F9KD` / `L-...`) + botón dorado **`COPIAR`** con icono.
   - **Derecha:** Campo `Tu alias` con borde azulado e icono de usuario + botón de acción rápida contextual (`SALIR` cuando está en sala / icono de ajustes o reinicio).
2. **Sub-barra de Conexión (`Connection Bar`, debajo de la barra superior):**
   - **IMPORTANTE:** Cuando `inRoom == true`, **ocultar el `GameObject` contenedor completo de la sub-barra (`connectionBar.SetActive(!inRoom)`)** para que nunca quede un rectángulo vacío flotando en pantalla.
   - Cuando `!inRoom`, mostrar los 4 controles con bordes dorados/azulados biselados e iconos:
     1. Botón **`CREAR POR INTERNET`**
     2. Botón **`CREAR EN LAN`**
     3. Cápsula unificada con `InputField` **`Código para unirse`** + botón dorado destacado **`UNIRSE`** integrado a la derecha de la cápsula.
     4. Botón **`JUGAR SIN CONEXIÓN`**
3. **Etiquetas Flotantes sobre Plataformas (`plates[0..4]`):**
   - Reducir su altura a **`42–50 px`** (formato píldora/hexágono compacto, oscuro translúcido `#0E162B` con borde superior fino dorado para `Tu héroe` y borde azulado sutil para `Plaza libre`).
   - **Posición vertical:** Anclarlas justo encima de la cabeza del personaje o a baja altura sobre la plataforma vacía (`+1.15 m` cuando la plaza está libre, `+1.85 m` cuando hay héroe) para que **NUNCA tapen el centro de los 4 portales**.
   - **Contenido:**
     - Si está ocupada o es vista previa local: icono de corona dorada (si es Host) + `Tu héroe` / alias del jugador en la primera línea, y nombre del personaje (`Rey Helado`, `Finn`, etc.) en cian/verde en la segunda línea.
     - Si está vacía: icono `+` de usuario + `Plaza libre` en una sola línea compacta.
4. **Panel Derecho · Lista de Jugadores (`ESCUADRA (X/5)`):**
   - Panel vertical anclado a la derecha media de la pantalla (`ancho ≈ 250 px`, `alto ≈ 280 px`), fondo `#0B1021` (`alpha 0.90`) con marco dorado/azulado fino.
   - Cabecera: **`ESCUADRA (X/5)`**.
   - 5 filas (una por plaza de la sala):
     - **Plaza ocupada:** Mini-retrato circular del héroe elegido + corona dorada si es Host + nombre/alias del jugador + subtítulo (`Anfitrión` / `LISTO` en verde `#38F29C` / `Preparándose` en ámbar) + barras de señal verdes a la derecha.
     - **Plaza vacía:** Icono de silueta `+` + texto `Plaza libre` en gris azulado `#8FA4C7`.
5. **Barra Inferior (`Bottom Bar`, altura `115 px`, anclada abajo):**
   - Etiqueta superior izquierda: **`◇ SELECCIONA TU HÉROE`** con línea divisoria fina.
   - **5 Tarjetas Horizontales de Héroe (`Finn`, `Jake`, `BMO`, `Dulce Princesa`, `Rey Helado`):**
     - Cada tarjeta (`ancho ≈ 175 px`, `alto ≈ 64 px`) debe tener a la izquierda el **retrato a color del personaje** (generado limpiamente en Unity renderizando la cara/busto de cada uno de los 5 modelos 3D reales a texturas `128×128` PNG guardadas en `Assets/_HoraAventura/Art/Lobby/Portraits/`) y a la derecha el **nombre del personaje**.
     - La tarjeta del héroe seleccionado se ilumina con **borde cian brillante (`#29E3FF`)**, fondo azul cian translúcido y un badge circular con check blanco/cian en la esquina superior derecha.
   - **Zona de Acción Principal (Abajo a la Derecha):**
     - Botón **`¡LISTO!`** (visible al estar conectado en sala) y botón principal grande **`▶ JUGAR`** con marco dorado biselado, degradado cálido ámbar/oro (`#D98A1C` → `#F5C148`) y brillo suave:
       - Si `!inRoom` (modo pre-sala): al pulsar **`▶ JUGAR`** sin haber creado sala o si el usuario quiere acción directa, o bien inicia partida local / o en sala activa muestra **`¡LISTO!`** para clientes y **`▶ JUGAR`** para el Host (habilitado cuando el escuadrón está `LISTO`). Mantener ambos botones o estado dual claro para que tanto en 1 jugador como en 1–5 jugadores en red el flujo sea intuitivo y 100% compatible con las pruebas automatizadas.

---

## 4. Plan de Implementación Obligatorio por Etapas (A – H)

Codex debe ejecutar y verificar el rediseño siguiendo estas 8 etapas ordenadas:

- **Etapa A — Auditar el lobby actual y blindar la funcionalidad:**
  - Conservar todos los handlers y mensajes de red (`hora.lobby.input.2`, `hora.lobby.state.2`), botones (`internet`, `lan`, `join`, `copy`, `offline`, `back`, `ready`, `launch`) e `InputFields` (`alias`, `code`) en `RealmLobbyView.cs`.
- **Etapa B — Reorganizar el escenario 3D, cámara y las 5 plataformas:**
  - Ajustar posición/FOV de `stageCamera` para dar protagonismo al héroe central y las 5 plataformas en semicírculo.
  - Mejorar la geometría de las 5 plataformas (base escalonada bronce/piedra, anillo emisivo, runas/círculo técnico alrededor de la plataforma central) y añadir cristales low-poly laterales, columnas con estandartes/braseros y siluetas de montañas/islas flotantes al fondo.
- **Etapa C — Mejorar los 4 portales:**
  - Añadir marco arquitectónico 3D con remate superior en diamante y base escalonada a los 4 portales (Rosa, Cian, Naranja, Violeta).
  - Ajustar `LobbyGlow.shadergraph` y sus materiales para que las espirales del vórtice tengan profundidad y contraste sin saturar a blanco, con partículas discretas.
- **Etapa D — Mejorar iluminación y materiales URP:**
  - Configurar suelo oscuro reflectante (`Smoothness ≈ 0.65–0.72`), luces puntuales de color por portal, luces cálidas en los braseros, luz de recorte (*rim light*) y luz frontal suave sobre los 5 personajes, y `Lobby Volume.asset` con Bloom moderado (`intensity ≈ 0.45–0.65`, `threshold ≈ 0.95`).
- **Etapa E — Rediseñar la interfaz completa (`uGUI` + `TextMeshPro` + Retratos):**
  - Generar los 5 retratos `128×128` PNG de `Finn`, `Jake`, `BMO`, `Dulce Princesa` y `Rey Helado` a partir de los modelos 3D del proyecto y asignarlos a las 5 tarjetas inferiores.
  - Construir la Barra Superior, la Sub-barra de Conexión (ocultando su contenedor padre completo cuando `inRoom == true`), las 5 etiquetas flotantes compactas (sin tapar los portales), el **Panel Derecho `ESCUADRA (X/5)`** y el botón dorado **`▶ JUGAR`** / **`LISTO`** sin usar el carácter `\u2713` faltante.
- **Etapa F — Integrar personajes y animaciones:**
  - Verificar que los 5 modelos 3D reales aparezcan centrados sobre sus plataformas con escala coherente, buena iluminación facial y reproduciendo `Idle` sin cruzar brazos con el torso.
- **Etapa G — Verificar sincronización multijugador (1 a 5 jugadores):**
  - Comprobar creación/unión por LAN y Relay, actualización en vivo del panel `ESCUADRA (X/5)` y de las 5 plataformas, bloqueo de personajes ocupados, estados `LISTO` y lanzamiento exclusivo por el Host con la cinemática hacia `ReinoDulce`.
- **Etapa H — Pruebas visuales (capturas reales en Unity) y métricas de rendimiento:**
  - Capturar en Unity Editor (`1600×900` o `1920×1080`) al menos:
    1. Vista pre-sala (mostrando la sub-barra de conexión, los 4 portales, el héroe central, el panel `ESCUADRA` y las 5 tarjetas con retratos).
    2. Vista en sala activa con código y estado `LISTO` (verificando que el contenedor de la sub-barra desaparece limpiamente y no hay warnings de fuentes en consola).
  - Medir y registrar en `TEST_RESULTS.md` / `results.json`: **FPS, tiempo de CPU/GPU, memoria y draw calls/batches** en `SalaMultijugador.unity`.
