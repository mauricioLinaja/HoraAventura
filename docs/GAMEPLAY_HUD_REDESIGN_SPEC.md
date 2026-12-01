# Especificación Obligatoria — Rediseño Completo del HUD Premium (`Fractured Realms`)

**Proyecto:** `Hora Aventura: Fractured Realms` (`Unity 6000.5.6f1`, URP `17.5.0`, `uGUI 2.5.0` + `TextMeshPro`, `Input System 1.20.0`)  
**Referencia Visual Obligatoria:** [`docs/evidence/hud/gameplay_hud_reference.jpg`](evidence/hud/gameplay_hud_reference.jpg)  
**Dirección de UI/UX y Supervisión Técnica:** Antigravity  
**Implementación:** Codex (`TAREA 18 — Rediseño Completo del HUD Premium`, Etapas A a K)

---

## 1. Propósito y Regla de Fidelidad Visual

Reemplazar por completo todos los paneles `OnGUI` de partida (`RealmPlayer.OnGUI`, `QuestCampaign.DrawJournal`, `RealmNpc.OnGUI`, `FinalBattle.OnGUI`, `RealmSession.OnGUI` fuera del lobby) por un **HUD premium, modular y reutilizable en `uGUI` + `TextMeshPro`**, siguiendo con la máxima fidelidad la distribución, proporciones, tipografía, paleta cromática, bordes dorados, iconografía y jerarquía visual de [`gameplay_hud_reference.jpg`](evidence/hud/gameplay_hud_reference.jpg).

- **Prohibido:** rectángulos grises opacos, botones genéricos de Unity, emojis Unicode como iconos (que además rompen `LiberationSans SDF`), valores fijos/inventados o paneles centrales que tapen al personaje.
- **Obligatorio:** datos 100 % reales leídos de `RealmPlayer`, `PlayerCombat`, `CombatHealth`, `RealmSession`, `QuestCampaign`, `RealmNpc`, `FinalBattle` e `InputActionAsset` (`RealmControls`), sin duplicar fuentes de verdad de salud, cooldowns ni misiones.

---

## 2. Distribución Espacial Exacta (Según `gameplay_hud_reference.jpg`)

1. **Esquina Superior Izquierda (`RealmBannerHUD` + `PlayerStatusHUD`):**
   - **Cinta/Píldora del Reino:** fondo azul marino profundo semitransparente (`#0A142BD9`), marco fino dorado cálido (`#E3B65B`) con remates ornamentales, emblema/castillo propio del reino a la izquierda (`Reino Dulce`, `Reino Helado`, `Reino de Fuego`, `Nocheosfera`, `Santuario`), icono de marcador + nombre del reino actual y distancia horizontal real en metros al objetivo activo a la derecha (ej. **`Reino Dulce   281 m`**).
   - ** panel del Jugador Local:**
     - **Retrato circular grande** con doble aro dorado, mostrando el retrato 3D oficial del héroe activo (`Finn`, `Jake`, `BMO`, `Dulce Princesa`, `Rey Helado` de `Assets/_HoraAventura/Art/Lobby/Portraits/` o versión de mayor resolución en `UI/GameplayHUD/Portraits/`).
     - Icono de clase/arma + **Nombre del héroe** + **Nivel real** (`Niv. X` si el sistema de niveles de `TAREA 16` está activo) + texto numérico **`SaludActual / SaludMáxima`** alineado a la derecha.
     - **Barra principal de Salud** en verde vibrante (`#39DC65`, transicionando a ámbar/rojo en salud crítica `< 25 %`) con interpolación suave al recibir daño o curación.
     - **Dos sub-barras inferiores:**
       - Izquierda: **Barra segmentada cian de Energía / Esquiva** (`#2CE2FF`, icono de rayo + segmentos reales vinculados a disponibilidad/recarga de esquiva o energía).
       - Derecha: **Píldora violeta de Carga Definitiva** (`#8F44FD`, icono de estrella + porcentaje real `Definitiva 0%..100%` calculado desde `PlayerCombat.Remaining(CombatCommand.Ultimate)` / `profile.ultimate.cooldown`).

2. **Centro Superior (`CompassHUD`):**
   - Línea horizontal estilizada con remates romboidales, marcas graduadas y puntos cardinales (`N`, `NE`, `E`, `SE`, `S`, `SO`, `O`, `NO`), resaltando el rumbo frontal sobre un rombo dorado central.
   - Rotación continua vinculada en tiempo real a `orbitCamera.Yaw` (`Camera.main.transform.eulerAngles.y`).
   - Proyección angular real de marcadores sobre la brújula: objetivo activo (`!`), portales/puertas fronterizas cercanas, misiones disponibles y dirección de compañeros de escuadra.

3. **Esquina Superior Derecha (`MinimapController`, `MinimapWorldMapper`, `MinimapMarker`):**
   - **Minimapa circular** con borde dorado fino, insignia cardinal `N`, insignia `[M]` en la esquina superior derecha para abrir el mapa completo del continente y botones discretos de zoom (`+` / `-`) en el borde inferior izquierdo.
   - **Configuración independiente por Reino (`ScriptableObject` por reino / sector de `MundoOoo`):** textura cenital 2D estilizada generada/horneada a partir de la geometría real de cada reino (`Reino Dulce`, `Reino Helado`, `Reino de Fuego`, `Nocheosfera`, `Santuario`) con mapeo exacto mundo 3D ↔ coordenadas UV 2D (`MinimapWorldMapper`) — sin cámara extra pesada salvo que se hornee offline o cueste `< 0.2 ms` medidos.
   - **Marcador central del jugador local:** círculo con **la cara/retrato del personaje controlado actualmente** (`Finn`, `Jake`, `BMO`, `Dulce Princesa` o `Rey Helado`) + cono luminoso cian de orientación/visión y línea punteada opcional hacia el objetivo activo.
   - **Iconos dinámicos filtrados (sin saturar con todos los enemigos menores):** compañeros conectados (puntos/iconos por color), objetivo activo de misión (rombo dorado `!` con sujeción al borde si está lejos), NPC dadores de misión, portales/barreras fronterizas, balizas y jefes/grietas activas.

4. **Debajo del Minimapa (`MissionTrackerHUD`):**
   - Tarjeta azul marino semitransparente (`#0B162ED6`) con borde fino dorado, silueta sutil del reino en marca de agua, cabecera con rombo dorado `!` + **`Misión activa`**, título dorado destacado, descripción breve de la misión, subtítulo `◆ Objetivos` y lista dinámica de objetivos reales con casillas (`□` / `☑`), descripción y contadores reales `(0/1)`, `(2/3)` sincronizados con `QuestCampaign.Current`.
   - Si no hay misión activa, mostrar un estado compacto discreto (*"Explora el reino o habla con un habitante para aceptar una misión"*).

5. **Parte Inferior Izquierda (`ControlsHintHUD`):**
   - Lista vertical discreta con filete lateral dorado e iconos limpios de ratón/teclas/mando leídos dinámicamente desde `InputActionAsset` (`RealmControls`): `Ataque`, `Especial`, `Habilidad`, `Definitiva` (e `Interactuar`), con opción/atajo (`F1`) para mostrar u ocultar este recordatorio.

6. **Parte Inferior Central (`PartyHealthHUD` — Obligatorio):**
   - Fila horizontal con hasta **4 tarjetas de compañeros conectados** (además del jugador local):
     - Retrato circular con aro dorado, icono de rol + nombre/alias real del jugador, barra de salud verde con texto `Actual / Máximo` (`100 / 100`), alerta roja en vida baja, estado claro de **`Abatido`** (`Downed`) o **`Derrotado`** con icono + texto (sin depender solo del color) y actualización inmediata si un compañero entra, sale o se desconecta.
   - En partidas con menos de 5 jugadores humanos, mostrar únicamente los compañeros conectados (o aliados activos según reglas explícitas de sesión, nunca valores falsos de demostración). Cada cliente debe ver la salud real replicada de sus compañeros en `RealmSession`, sin consultas pesadas por frame.

7. **Parte Inferior Derecha (`AbilityBarHUD` + `InteractionPromptHUD`):**
   - Separador vertical dorado con rombo seguido de **4 medallones circulares grandes**:
     1. **Ataque Principal / Combo** (icono de arma/golpe + pastilla con tecla real de `RealmControls`).
     2. **Habilidad Especial** (icono de especial + barrido circular radial `Image.fillAmount` de cooldown + tecla real).
     3. **Esquiva / Habilidad Activa** (icono de movimiento/habilidad + barrido circular de cooldown + tecla real).
     4. **Habilidad Definitiva** (medallón mayor con **marco dorado luminoso**, icono de corona/definitiva, carga real, pulso discreto al completarse y tecla real).
   - **Encima de la barra de habilidades:**
     - **Píldora contextual de interacción (`InteractionPromptHUD`):** p. ej. **`[E] ✋ Hablar con Guardia Banana`** / **`[E] ✋ Interactuar`**, visible únicamente cuando `RealmPlayer` tiene un `WorldInteractable` válido en rango y con tecla leída de `Input System`.
     - **Indicador de poción/carga curativa o reliquia consumible** al costado derecho cuando el sistema de consumibles/reliquias de `TAREA 16` esté disponible.
   - **Menú compacto de Sala (`Esc`):** sustituir la caja `OnGUI` de `RealmSession` (copiar código de sala / salir de la sala / ocultar ayudas) por un subpanel modal limpio en `uGUI` activable con `Esc`.

---

## 3. Diseño Responsivo, Organización y Arquitectura de Scripts

### 3.1 Resoluciones Obligatorias a Validar
Configurar `CanvasScaler` (`Scale With Screen Size`, referencia `1920 × 1080`, `matchWidthOrHeight = 0.5`) con anclajes estrictos por esquina/borde y `AspectRatioFitter` / dimensiones fijas en retratos y minimapa para garantizar cero deformaciones ni solapamientos en:
- **`1920 × 1080`** (Full HD — referencia principal)
- **`2560 × 1440`** (QHD)
- **`1366 × 768`** (HD portátil)

### 3.2 Estructura de Carpetas Requerida
```text
Assets/_HoraAventura/UI/GameplayHUD/
├── Prefabs/          (GameplayHUD.prefab reutilizable + subprefabs PartySlot, ObjectiveRow, AbilitySlot, MinimapMarker)
├── Sprites/          (marcos 9-slice azul/dorado, máscara circular minimapa, separadores, barras)
├── Icons/            (iconos vectoriales/PNG limpios: reinos, armas, habilidades, teclas/ratón, objetivos, estados)
├── Portraits/        (retratos consistentes de Finn, Jake, BMO, Dulce Princesa, Rey Helado y mapas 2D por reino)
├── Materials/        (materiales UI opcionales ligeros)
├── Scripts/          (componentes modulares desacoplados)
└── Settings/         (HUDTheme.asset y MinimapRealmConfig.asset por cada reino)
```

### 3.3 Componentes C# Modulares (Observadores sin Duplicar Estado)
- `GameplayHUDController` (raíz orquestadora y enlace limpio con `RealmPlayer` / `RealmSession` / `QuestCampaign` / `FinalBattle`)
- `HUDTheme` (`ScriptableObject` con paleta, fuentes, colores de estado y sprites compartidos)
- `PlayerStatusHUD` (banner del reino + distancia real + retrato + barras de salud, energía y definitiva)
- `CompassHUD` (brújula dinámica + proyección de marcadores del mundo)
- `MinimapController`, `MinimapWorldMapper` y `MinimapMarker` (minimapa circular con retrato del jugador local como marcador central, zoom y mapas por reino)
- `MissionTrackerHUD` (panel de misión activa, descripción, casillas y contadores reales)
- `PartyHealthHUD` (hasta 4 tarjetas de compañeros conectados en tiempo real)
- `AbilityBarHUD` (4 medallones con barrido circular de cooldown y bindings reales de `Input System`)
- `ControlsHintHUD` y `InteractionPromptHUD` (recordatorio inferior izquierdo ocultable, prompt `[E]` contextual, diálogo estilizado y barra contextual superior para Jefes/Batalla Final).
- **Cero asignaciones `GC` innecesarias por cuadro:** usar `SetText(...)` o actualizar textos únicamente cuando cambie el valor numérico/estado observado.

---

## 4. Plan de Implementación por Etapas (Etapas A a K)

- **Etapa A:** Auditar los 5 `OnGUI` de partida (`RealmPlayer`, `QuestCampaign`, `RealmNpc`, `FinalBattle`, `RealmSession`) y exponer propiedades de solo lectura limpias donde falten (sin romper tests ni red).
- **Etapa B:** Crear `HUDTheme`, sprites `9-slice` dorados/azul marino, iconos limpios (cero emojis) y el prefab base `GameplayHUD.prefab`.
- **Etapa C:** Implementar `PlayerStatusHUD` (cinta del reino con distancia real al objetivo + retrato + salud + energía + definitiva).
- **Etapa D:** Implementar `MinimapController` + `MinimapWorldMapper` + texturas cenitales reales por reino + **cara del héroe local como marcador central orientado** + zoom `+`/`-`.
- **Etapa E:** Implementar `CompassHUD` conectada a `orbitCamera.Yaw` y marcadores espaciales reales.
- **Etapa F:** Implementar `MissionTrackerHUD` conectada a `QuestCampaign` (título, resumen, objetivos con casillas y progreso `(x/y)`).
- **Etapa G:** Implementar `PartyHealthHUD` conectada a los compañeros reales de `RealmSession` (`1 a 5` jugadores, daño, curación, abatido y desconexión).
- **Etapa H:** Implementar `AbilityBarHUD` con los 4 medallones, barrido radial de cooldown, borde dorado en definitiva y lectura real de `RealmControls`.
- **Etapa I:** Implementar `ControlsHintHUD` ocultable, `InteractionPromptHUD` (`[E] ...`), caja de diálogo estilizada, barra contextual de Jefe/Santuario y menú `Esc` de sala, retirando los `OnGUI` antiguos de gameplay.
- **Etapa J:** Integrar con multijugador (`1–5` jugadores) y cambios de reino / sectores de `MundoOoo`.
- **Etapa K:** QA visual, técnico y de rendimiento: capturas reales en Unity a **`1920 × 1080`**, **`2560 × 1440`** y **`1366 × 768`** cotejadas contra [`gameplay_hud_reference.jpg`](evidence/hud/gameplay_hud_reference.jpg), `0` advertencias de fuentes TMP, `0` errores de consola y medición de `GC Alloc` / FPS.
