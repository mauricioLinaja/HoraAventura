# Especificación de Expansión Pre-Ejecutable v3: Mundo Densamente Poblado, Pantalla de Inicio Premium e Integración de Props Blender

Por instrucción directa del usuario antes de generar el ejecutable final, se incorporan tres hitos obligatorios previos al Build Release de Windows x64 (`TAREAS 20–23`):

1. **`TAREA 20` — Población Masiva de NPCs Buenos y Malos en Todo el Continente (`MundoOoo.unity`)**
2. **`TAREA 21` — Rediseño Completo de la Pantalla de Inicio y Sala Cooperativa (`HUDTheme` / Estilo Fractured Realms)**
3. **`TAREA 22` — Reemplazo de Primitivas/Placeholders por Modelos 3D de Blender creados por el Usuario (`BLENDER_PROPS_REPLACEMENT_LIST.md`)**
4. **`TAREA 23` — Build Final Release Windows x64 (`Builds/Windows64/`) y Documentación de Entrega**

---

## 1. TAREA 20 — Población Masiva y Distribución Total de NPCs (`200+` NPCs Residentes)

### 1.1 Objetivo de Diseño
El jugador nunca debe encontrar calles vacías, barrios desiertos, montañas solitarias ni caminos largos sin vida. **Todo el territorio caminable de los 4 reinos y los accesos/descansos de los puentes** debe estar poblado tanto por **NPCs amistosos/ciudadanos/guardias** como por **enemigos/patrullas corruptas**, sin importar qué tan lejos estén de la plaza principal.

### 1.2 Meta Cuantitativa y Distribución Espacial
- Pasar de `55` NPCs residentes a **entre `200` y `240` NPCs residentes únicos** (además de los `48` luchadores de grieta bajo demanda = **`~250–288` actores totales**), repartidos en **cada cuadrante y distrito exterior** de los 4 reinos y zonas intermedias:
  1. **Reino Dulce (`~50–60` residentes):**
     - **Buenos (`~28–32`):** `CiudadanosGomita` (amarillo, azul, rojo, verde normales), `GuardiaBanana` normal, `Canela`, `MayordomoMenta`, `GuardianChicle` normal repartidos por todas las avenidas, casas periféricas, jardines, murallas exteriores y cabeceras de puentes.
     - **Malos (`~22–28`):** patrullas y grupos emboscados de `CiudadanosGomita` corrompidos (4 colores) y `GuardiaBanana` corrompido en callejones lejanos, bosques periféricos de árboles dulces, bordes del reino y rutas hacia fronteras.
  2. **Reino Helado (`~50–60` residentes):**
     - **Buenos (`~24–28`):** colonias de `Pinguino` normal y `Pinguino` reggaeton (bailando/animando en aldeas de iglús, laderas, cascada helada y miradores altos) y `CriaturaNieve` amistosas/neutrales en valles exteriores.
     - **Malos (`~26–32`):** manadas y centinelas de `Pinguino` corrompido y `CriaturaNieve` hostiles custodiando pasos de montaña, cavernas (`Navajas Heladas`), acantilados del norte, explanadas de hielo lejanas y cabeceras de puente.
  3. **Reino de Fuego (`~50–60` residentes):**
     - **Buenos (`~22–26`):** `Flambo` normal, `GuardiaFuego` normal y `LoboFuego` domesticados/neutrales en almacenes exteriores, fraguas, aldeas periféricas y bastiones de lava.
     - **Malos (`~28–34`):** manadas agresivas de `LoboFuego` corrompido, escuadrones de `GuardiaFuego` corrompido y `Flambo` corrompido repartidos por todas las llanuras de roca volcánica, cráteres lejanos, senderos exteriores y accesos a pasos térmicos.
  4. **Nocheosfera (`~50–60` residentes):**
     - **Buenos / Habitantes pacíficos o aliados (`~18–22`):** habitantes no hostiles / vigías rebeldes (`Flambo` normal, `Pinguino` extraviado, aliados patrullando sectores seguros/fronteras liberadas).
     - **Malos (`~32–38`):** hordas y patrullas densas de `GuardiaFuego` corrompido, `LoboFuego` corrompido, `GuardiaBanana` corrompido, variantes corruptas de `Marceline`/`Hunson` (esbirros de sombra con escala/nombre de acólito sin duplicar barras de jefe) repartidas por los sectores `ABI`, `ARE`, `BOS`, `CAV`, `CIU`, `EXT`, `FRO`, `PAL`, `POR`, `PRI` y `VAL`.
  5. **Puentes y Cruce Central (`~16–20` residentes):**
     - Centinelas amistosos en los estribos seguros y pequeñas patrullas corruptas en los descansos intermedios de los puentes largos (`Paso Dulce-Helado`, `Paso Térmico`, `Abismo Ígneo`, `Sendero Sombrío`) y alrededor del Cruce Central.

### 1.3 Requisitos Técnicos de IA, Animación y Red para Escalar a `200+` NPCs
1. **100 % sobre `NavMesh` válido y sin solapamientos:** cada nuevo NPC debe tener `npcId` único y estable, colocarse mediante muestreo verificado sobre `NavMesh` con separación mínima (`>= 2.2 m`) respecto a geometría, grietas y otros NPCs, y usar rutinas vivas variadas (`Patrol` con rutas amplias de `8–25 m`, `Converse` en parejas/tríos, `Guard`, `Cheer`/`Dance`, `Wander`) para que se vean caminando, conversando, vigilando o patrullando desde lejos.
2. **LOD de Simulación en Host y Renderizado Cliente (`>= 60 FPS` a 1080p):**
   - En el Host: escalonar la frecuencia de decisión/repaso de `NavMeshAgent` y sensores de combate para NPCs a `> 95 m` de cualquier jugador activo (p. ej. actualización cada `0.25–0.50 s` o suspensión de costosos chequeos físicos cuando no hay jugadores en su sector, reactivándose al instante al acercarse cualquier jugador).
   - En Cliente y Local: ocultar/pausar `Animator` (`CullingMode.CullUpdateTransforms` o `CullCompletely` a larga distancia + gestión de visibilidad espacial) para que `200+` `SkinnedMeshRenderer` no degraden CPU ni draw calls fuera del radio visual (`~135–155 m`).
3. **Escalabilidad de `RealmSession` (`SendWorld`):**
   - Verificar que todos los buffers, diccionarios e índices de `RealmSession` soporten holgadamente **`320+` NPCs registrados** sin truncamientos ni desbordes de paquete, replicando a cada cliente únicamente los NPCs relevantes por interés espacial (`~95–110 m` alrededor de los jugadores) más estado crítico de jefes/misiones, manteniendo ancho de banda `< 220 KiB/s` con 5 jugadores en reinos distintos y `p95 < 16.67 ms` a `1920 × 1080` en la GTX 1650.

---

## 2. TAREA 21 — Interfaz de Inicio y Sala Cooperativa Premium (`SalaMultijugador.unity`)

### 2.1 Dirección Visual Obligatoria
La pantalla inicial del juego y el lobby multijugador deben compartir **exactamente la misma dirección artística premium** que el HUD de partida aprobado en `TAREA 18` (`HUDTheme` / estilo *Fractured Realms*):
- Paneles en **azul marino profundo translúcido (`#101A33` / `#162447`)** con **doble marco biselado en oro imperial (`#E8C266` / `#FFF0B8`)**, esquinas en chaflán/diamante, divisores con rombos dorados, tipografía `TextMeshPro` nítida con contornos suaves y **cero `OnGUI`**.
- Fondo 3D vivo del Santuario en `SalaMultijugador.unity` con iluminación cálida/astral, cámara cinematográfica suave y los héroes en poses vivas (`Finn_Idle_Lobby` y animaciones showcase sin T-pose).

### 2.2 Flujo Completo de Pantallas en `SalaMultijugador`
1. **Pantalla de Portada / Inicio (`Title Screen`):**
   - Emblema / cabecera monumental en la parte superior: **`HORA DE AVENTURA`** + subtítulo dorado **`FRACTURED REALMS`** enmarcado con filigrana real y los 4 sellos de los reinos.
   - Menú principal estilizado con botones biselados dorados/azul noche (con estados hover, press y sonido/feedback visual):
     - **Jugar en Solitario / Continuar Campaña** (muestra resumen del progreso guardado: nivel máximo, sellos obtenidos `X/4` y misiones completadas `X/28`).
     - **Crear Sala Cooperativa (Host 1–5 Jugadores)** — permite elegir **LAN** o **Internet (Unity Relay)** con conmutador premium.
     - **Unirse a Partida** — modal limpio azul/oro para pegar **Código de Sala Relay** o dirección **LAN + Puerto**.
     - **Guía de Controles y Reinos** — modal visual con los controles e iconos reales de `HUDTheme`.
     - **Salir del Juego**.
2. **Vista de Sala Cooperativa y Selección de Héroe (`Hero & Squad Lobby`):**
   - **Selector inferior/lateral de los 5 Héroes (`Finn`, `Jake`, `BMO`, `Dulce Princesa`, `Rey Helado`):** medallones circulares dorados con los retratos reencuadrados de `TAREA 18`, indicador de quién lo ocupa en la escuadra y nivel actual del héroe.
   - **Ficha del Héroe Seleccionado:** nombre, rol, nivel, estadísticas y vista previa de sus **4 habilidades** usando exactamente los mismos medallones e iconos del `AbilityBarHUD`.
   - **Panel `ESCUADRA (X/5)` y Sala:** tarjetas de los hasta 5 miembros estilo `PartyHealthHUD`, código de sala Relay/LAN grande con botón **`Copiar código`** (con confirmación `¡Copiado!`), botón **`Listo / En espera`**, botón **`Volver al Inicio`** y botón principal dorado luminoso **`¡ENTRAR A OOO!`** para el Host.
3. **Verificación y Capturas Reales:**
   - Capturas reales `1920 × 1080` y `1366 × 768` en `docs/evidence/tarea21/` mostrando la **Pantalla de Portada**, el **Modal de Unirse / Controles**, y la **Sala Cooperativa con Escuadra**, con `0` errores y `0` avisos TMP en Local, LAN y Relay.

---

## 3. TAREA 22 y TAREA 23 — Reemplazo de Modelos de Blender y Ejecutable Final

- **`TAREA 22`:** Una vez el usuario entregue los modelos `.blend` / `.fbx` de [`BLENDER_PROPS_REPLACEMENT_LIST.md`](BLENDER_PROPS_REPLACEMENT_LIST.md), exportarlos/importarlos en `Assets/_HoraAventura/Art/Props/`, reemplazar las primitivas en `MundoOoo.unity` y `SantuarioFractura.unity` conservando colisionadores, `NavMesh`, lotes estáticos y scripts interactivos, y validar visualmente + rendimiento (`p95 < 16.67 ms`).
- **`TAREA 23`:** Build Final Release para Windows x64 (`StandaloneWindows64`, `BuildOptions.None` sin `Development Build`) en `Builds/Windows64/`, prueba de humo real en el `.exe` (Local, LAN y Relay) y documentación final (`README.md` y `docs/RELEASE_NOTES.md`).
