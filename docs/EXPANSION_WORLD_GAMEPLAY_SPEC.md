# Especificación de Expansión Mayor v2 — Mundo Conectado, 100 % de Modelos/Animaciones y Jugabilidad Profunda

**Proyecto:** `Hora Aventura: Fractured Realms`  
**Dirección Técnica y Diseño de Juego:** Antigravity (Senior Unity Technical Director, Game Designer & QA Lead)  
**Implementación:** Codex  
**Estado:** `MANDATORY BEFORE WINDOWS RELEASE BUILD` (el ejecutable final pasa de `TAREA 14` a **`TAREA 20`**)

---

## 1. Diagnóstico Actual y Objetivo de la Expansión

Tras completar la base técnica en `TAREAS 00–13`, la revisión creativa del usuario identificó cuatro limitaciones clave que deben resolverse **antes** de empaquetar el ejecutable final de Windows:

1. **Mapas fragmentados en escenas aisladas:** Actualmente los 4 reinos (`ReinoDulce`, `ReinoHelado`, `ReinoFuego`, `Nocheosfera`) viven en escenas separadas con cargas intermedias. **Requisito nuevo:** Unir los **4 reinos en una sola escena conectada (`MundoOoo.unity`)** mediante puentes/pasos físicos, donde en multijugador cada jugador pueda aparecer en un reino distinto simultáneamente y **no pueda cruzar las fronteras entre reinos hasta completar las misiones que desbloquean cada Barrera de la Fractura**.
2. **Modelos y animaciones de Blender desaprovechados:**
   - De los **37 prefabs de personajes/NPC** ya importados, **9 prefabs completos no se usan en ninguna escena de juego**:
     - `CiudadanosGomita/amarillo/normal` y `corrompida`
     - `CiudadanosGomita/azul/normal` y `corrompida`
     - `CiudadanosGomita/rojo/normal` y `corrompida`
     - `CiudadanosGomita/verde/corrompida`
     - `Flambo/corrompida`
     - `LoboFuego/corrompida`
   - Además, los controladores `Showcase.controller` ya importados contienen **cientos de clips creados en Blender** (`561` clips en el manifiesto) que hoy no se reproducen en partida: Marceline tocando el bajo (`MAR_Bass_Hold/Play/Expressive/Stop`), Pingüino Reggaetón bailando (`REG_Dance`), Pingüinos deslizándose de panza (`IPN_Slide`), Guardias de Fuego bloqueando y abriendo el paso (`FG_BlockPassage`, `FG_OpenPassage`, `FG_Salute`), Mayordomo Menta leyendo y haciendo rituales (`PB_Read`, `PB_RitualStart/Loop/End`, `PB_CastSpell`, `PB_Purify`), Lobos olfateando/aullando/saltando (`FW_Sniff`, `FW_TailWag`, `FW_Bark`, `FW_Howl`, `FW_PounceAttack`, `FW_FireBreath`), Flambos en modo cuadrúpedo/llama (`FL_Quadruped_Run`, `FL_FlameForm`, `FL_Excited`, `FL_Laugh`), Princesa Flama en su trono y gestos reales (`FP_Throne_Sit/Idle/Stand`, `FP_Idle_Royal`, `FP_Rap_Gesture`), Canela saludando/protegiendo/celebrando (`CB_Greet`, `CB_Protect`, `CB_Celebrate`), combos completos de enemigos (`Attack01..03`), hechizos de hielo de Rey Helado (`IK_IceBolt`, `IK_IceSpikes`, `IK_IceBeam`, `IK_Blizzard`, `IK_IceShield`) y clips de **caído/reanimación cooperativa** (`Finn_Downed_Start/Idle`, `Finn_Revive`, `Princess_Downed_Start/Idle`, `Princess_Revive`).
3. **Misiones demasiado cortas y lineales:** Las 8 misiones actuales se resuelven en pocos minutos hablando y tocando esferas. Se requiere expandir a **28+ misiones variadas** (defensa de rituales, escolta, limpieza de grietas por oleadas, puzles elementales, rescate de escuadrones, carreras/contrarreloj, coleccionables y apertura ceremonial de fronteras).
4. **Falta de bucle de juego profundo ("horas de diversión") e interfaz in-game en `OnGUI`:** Se incorporan mecánicas probadas de referentes cooperativos 3D (*Genshin Impact*, *Minecraft Dungeons*, *Enshrouded*, *Portal Knights*, *Grounded*) y se reemplazan todas las cajas grises `OnGUI` de partida por un **HUD estilizado en `uGUI` + `TextMeshPro`**.

---

## 2. Referentes de Diseño Investigados y Mecánicas Adaptadas

| Juego Referente | Mecánica Clave Probada | Adaptación en `Hora Aventura: Fractured Realms` |
| :--- | :--- | :--- |
| **Enshrouded / Valheim** | Niebla/barreras regionales ligadas a jefes y altares de progreso | **Barreras Fronterizas de la Fractura:** puentes físicos entre los 4 reinos custodiados por sellos mágicos y guardias (`FG_BlockPassage` → `FG_OpenPassage`) que solo se abren al completar el arco regional. |
| **Genshin Impact** | Mundo continuo con eventos de Ley Line por oleadas, puzles elementales, balizas y % de exploración | **Grietas de la Fractura (12–16 arenas de 3 oleadas + campeón)**, **Puzles de Pilares/Braseros/Espejos**, **Balizas de Viaje Rápido** (solo entre reinos ya desbloqueados) y **% de Completado por Reino**. |
| **Minecraft Dungeons** | Progresión accesible de niveles, encantamientos y artefactos cooperativos | **Niveles de Héroe (1–20)**, mejora de salud/daño y **12 Reliquias de Ooo** equipables (robo de vida, ralentización glacial, quemadura solar, recarga rápida, doble esquiva, sinergia de aliados). |
| **Grounded / Left 4 Dead** | Estado abatido (`Downed`) y reanimación cooperativa bajo presión | **Sistema `Abatido y Reanimar`:** al llegar a `0 HP`, el héroe entra en `Downed` y otro jugador (o aliado cercano) puede reanimarlo manteniendo/pulsando `E` (`Revive`). |
| **LEGO Adventures / Portal Knights** | Mundo vivo lleno de personajes animados, secretos, retos contrarreloj y coleccionables | **20 Fragmentos del Enchiridión**, **Cofres de los Reinos**, **Desafíos Contrarreloj de Anillos** y **rutinas vivas** en los 50+ NPC del continente. |

---

## 3. Arquitectura del Mundo Conectado (`MundoOoo.unity`)

### 3.1 Disposición Espacial de los 4 Reinos en Una Sola Escena
Dimensiones base verificadas en `Exports/TAREA01/manifest.json`:
- `ReinoDulce`: `~260 × 214 m` (`300` mallas)
- `ReinoHelado`: `~646 × 564 m` (`179` mallas; evaluar props/asentamientos adicionales de `IceKingdom_Expanded_Master.blend` si aportan riqueza sin degradar FPS)
- `ReinoFuego`: `~900 × 900 m` (`2,621` mallas)
- `Nocheosfera`: `~996 × 992 m` (`2,108` mallas)

**Topología en `Assets/_HoraAventura/Scenes/World/MundoOoo.unity`:**
- Situar una **Explanada Central — Cruce de los Cuatro Reinos (`(0, 0, 0)`)** que aloja el **Gran Portal/Puente al Santuario de la Fractura** (sellado por los 4 Sellos Mayores) y **4 Puentes Monumentales Transitables** que conectan físicamente con cada reino sin solapar geometrías (`|x|, |z| <= 1600 m` para máxima precisión en `float32`):
  1. **Noroeste — Reino Dulce** (conectado al Cruce Central y por el Paso Dulce-Helado hacia Reino Helado).
  2. **Noreste — Reino Helado** (conectado al Cruce Central, a Reino Dulce y al Paso Térmico hacia Reino de Fuego).
  3. **Suroeste — Reino de Fuego** (conectado al Cruce Central, a Reino Helado y al Abismo Ígneo hacia Nocheosfera).
  4. **Sureste — Nocheosfera** (conectado al Cruce Central, a Reino de Fuego y al Sendero Sombrío hacia Reino Dulce).
- Hornear `NavMesh` continuo sobre los 4 reinos y los puentes de unión (o `NavMeshSurface` enlazados con `NavMeshLink` limpios en los estribos de puente).
- `SantuarioFractura` puede integrarse como la ciudadela central elevada dentro de la misma experiencia o accesible desde el Cruce Central una vez abiertos los 4 Sellos Mayores.

### 3.2 Aparición Distribuida por Reino y Reglas de Barreras Fronterizas
1. **Aparición Inicial por Reino (`Spawns Regionales`):**
   - **Cooperativo (2 a 5 jugadores):** Cada plaza/héroe aparece inicialmente en su reino asignado dentro de la **misma escena `MundoOoo.unity`** para que cada jugador viva su apertura regional en simultáneo:
     - **Dulce Princesa / Plaza 0** → `Reino Dulce`
     - **Rey Helado / Plaza 1** → `Reino Helado`
     - **Jake / Plaza 2** → `Reino de Fuego`
     - **BMO / Plaza 3** → `Nocheosfera`
     - **Finn / Plaza 4** → `Reino Dulce` (o el reino con menos jugadores activos para equilibrar apoyo cooperativo).
   - **Un jugador (1 jugador):** Comienza en su reino inicial (`Reino Dulce` por defecto o el reino natal de su héroe, asegurando que el reino inicial tenga su propio arco Acto I autónomo para abrir su primera frontera hacia el reino vecino). *Crítico de diseño:* **Las misiones que desbloquean la frontera de un reino NUNCA deben exigir cruzar antes a otro reino bloqueado** (evitar deadlocks al 100 %).
2. **Barreras Fronterizas (`RealmFrontierGate`):**
   - Cada puente inter-reino y acceso al Cruce Central tiene una **Puerta/Barrera Física de la Fractura** (`Collider` sólido + campo de energía `LobbyGlow` + guardias animados con `FG_BlockPassage` / `PB_RitualLoop` e indicador claro de requisitos en español: ej. *"Barrera Helada · Completa el Acto Regional de Reino Dulce o Reino Helado (0/3 misiones + Jefe purificado)"*).
   - En cuanto **cualquiera de los dos reinos conectados completa su Sello Regional** (o ambos, según la puerta), el Host desbloquea la barrera en `CampaignSave`, los guardias reproducen `FG_OpenPassage` / `PB_Celebrate`, el muro físico se abre para toda la sesión y **los jugadores ya pueden cruzar caminando libremente de un reino a otro para reunirse y ayudarse**.

### 3.3 Presupuesto de Rendimiento y Red en Mundo Único
- **Culling por Distancia y Sectores (`RegionalStreamer / CullDistances`):**
  - Mantener siempre activas las siluetas principales de terreno/castillos para vista panorámica entre reinos y mantener activos todos los `Collider` + `NavMesh` en el Host (para que 5 jugadores repartidos en 4 reinos se simulen sin fallos físicos).
  - Desactivar en cámara local (o por `layerCullDistances` / grupos de detalle/partículas/luces secundarias a `> 260 m`) los miles de micro-objetos decorativos de reinos lejanos (especialmente los `2,621` objetos de `ReinoFuego`), garantizando **`>= 60 FPS` estables**.
- ** Atmósfera Regional Dinámica:**
  - Un `Volume` local con `BoxCollider (isTrigger)` y `blendDistance = 35 m` + ajuste suave de niebla/luz ambiental por cada reino para conservar la identidad cromática de cada mapa al caminar de uno a otro.
- **Filtrado de Interés Espacial en `RealmSession.SendWorld`:**
  - Con `50–65` NPC/enemigos en el mundo conectado, replicar a `30 Hz` los jugadores siempre (son máximo 5) y los NPC cercanos (`<= 95 m` de cada cliente), y a baja frecuencia (`2–3 Hz` o por lotes rotativos) los NPC lejanos, manteniendo paquetes ligeros y sin saltos visuales.

---

## 4. Integración del 100 % de Modelos y Animaciones de Blender

### 4.1 Cero Prefabs Sin Usar (`37 / 37` Prefabs Activos en `MundoOoo`)
Es obligatorio instanciar con propósito jugable todos los prefabs de `Assets/_HoraAventura/Prefabs/Characters/`:
- **5 Jugables:** `Finn`, `Jake`, `BMO`, `DulcePrincesa`, `ReyHelado`.
- **Reino Dulce (13 prefabs NPC):**
  - `Canela/normal`
  - `MayordomoMenta/normal`
  - `GuardiaBanana/normal` y `GuardiaBanana/corrompida` (patrullas múltiples)
  - `GuardianChicle/normal` y `GuardianChicle/corrompida`
  - **Los 8 prefabs de `CiudadanosGomita`:** `amarillo`, `azul`, `rojo` y `verde` tanto en variante **`normal`** (aldeanos vivos en calles/plaza/mercado) como **`corrompida`** (oleadas de asaltantes en barrios exteriores y grietas).
- **Reino Helado (4 prefabs NPC, múltiples instancias):**
  - `CriaturaNieve/normal` (guardián/aliado en explanadas y cuevas)
  - `Pinguino/normal` (colonia de pingüinos deslizándose y caminando)
  - `Pinguino/reggaeton` (escenario musical / carrera sobre hielo)
  - `Pinguino/corrompida` (manadas hostiles + Jefe Alfa)
- **Reino de Fuego (8 prefabs NPC):**
  - `PrincesaFlama/normal` y `PrincesaFlama/corrompida`
  - `Flambo/normal` y **`Flambo/corrompida`** (manadas ígneas en grietas y cañones)
  - `GuardiaFuego/normal` y `GuardiaFuego/corrompida` (centinelas de puentes/puertas y patrullas corruptas)
  - `LoboFuego/normal` y **`LoboFuego/corrompida`** (manadas salvajes corruptas y lobos domesticables/rescatables)
- **Nocheosfera (7 prefabs NPC):**
  - `Hunson/normal`, `Hunson/corrompida` y `Hunson/monstruosa`
  - `Marceline/normal`, `Marceline/corrompida` y `Marceline/murcielago`
  - (Más campamento expedicionario con `MayordomoMenta` y `Flambo`).

### 4.2 Sistema de Vida Ambiental (`NpcLifeDirector`), Combate Multi-Clip y Aliados Activos
1. **Prohibido dejar NPCs estáticos en `Idle` perpetuo:**
   - Ampliar `RealmNpc` con soporte para **bancos de clips contextuales** tomados de los estados ya existentes en sus `Showcase.controller`:
     - **`ambientClips[]`:** cada `6–14 s` en reposo o parada de patrulla, el NPC ejecuta animaciones de personalidad (`MAR_Bass_Play` / `MAR_Idle_Casual` / `MAR_Vampire_Float`; `REG_Dance`; `IPN_Slide`; `PB_Read` / `PB_InspectCorruption` / `PB_RitualLoop`; `FW_Sniff` / `FW_TailWag` / `FW_Bark` / `FW_Howl` / `FW_Play`; `FL_Excited` / `FL_Laugh` / `FL_FlameForm`; `FP_Idle_Royal` / `FP_Rap_Gesture`; `FG_GuardIdle` / `FG_Inspect` / `FG_ShieldStance`; `GG_Talk` / `GG_Celebrate`).
     - **`greetClip` y `celebrateClip`:** al acercarse un jugador (`< 5 m`) saludan (`CB_Greet`, `GG_Greet`, `PB_Greet`, `FG_Salute`, `FP_Greet`, `MAR_Greet`, `HUN_Greet`), y al purificar una grieta o entregar misión celebran (`Celebrate` / `Happy`).
     - **`gateBlockedClip` / `gateOpenClip`:** los Guardias de Fuego en puertas fronterizas usan `FG_BlockPassage` mientras la frontera está sellada y reproducen `FG_OpenPassage` al desbloquearse.
2. **Enemigos con Combos Variados (`attackClips[]`):**
   - `CombatTarget` debe rotar/elegir entre **múltiples clips de ataque** (`Attack01`, `Attack02`, `Attack03`, `Pounce`, `FireBreath`, `FlameBurst`, `FireCast`, `Special`) y usar `Chase`/`Run` al perseguir y `Stun`/`Hit` al recibir impactos fuertes, además de usar las animaciones de transición de jefes (`GGU_Boss_PhaseTransition`, `GGU_Boss_Roar`, `FP_Corrupt_Transformation`, `MAR_Corrupt_Transformation`, `HUN_Transform_RevealMonstrous`, `HUN_Monster_Roar`).
3. **Aliados Reclutados que Pelean de Verdad:**
   - Los aliados en estado `NpcState.Ally` detectan enemigos corruptos cercanos (`<= 9 m` del jugador líder), se acercan y ejecutan ataques reales de apoyo (con daño equilibrado Host-Authoritative y enfriamiento propio) usando sus clips de combate normales (`BG_Attack` / `GGU_GumballShot` / `FW_BiteAttack` / `FL_FireAttack` / `FG_SpearThrust` / `MAR_Vampire_Dash` / `CriaturaNieve Attack_01`), además de celebrar tras limpiar un encuentro.
4. **Clips Completos en los 5 Héroes Jugables:**
   - Verificar que `Rey Helado` aproveche sus animaciones específicas de hielo (`IK_IceBolt`, `IK_IceSpikes`, `IK_IceBeam`, `IK_Blizzard`, `IK_IceShield`), activar el estado **`Abatido` (`Downed`) + `Reanimar` (`Revive`)** cooperativo y añadir tecla de gesto de victoria/celebración (`V`).

---

## 5. Jugabilidad Extendida y Campaña de 28+ Misiones

### 5.1 Sistemas Rejugables Obligatorios
1. **Grietas de la Fractura (`FractureRift` — 3 por reino = 12 arenas):**
   - Cristales corruptos activos en el mapa. Al interactuar o entrar al radio, invocan **3 oleadas progresivas** (usando las variantes corruptas de Gomitas, Guardias Banana, Pingüinos, Lobos de Fuego, Flambos y Guardias de Fuego, cerrando con un Campeón de Élite). Otorgan XP, Esencia de Luz, Reliquia garantizada en la primera limpieza y modo rejugable de desafío.
2. **Progresión RPG de Héroe (`Niveles 1–20`) y `12 Reliquias de Ooo`:**
   - Barra de XP y Nivel persistida en `CampaignSave`. Cada nivel incrementa salud máxima y poder base.
   - **12 Reliquias desbloqueables** (3 por reino) con 2–3 ranuras activas por jugador (ej.: *Espada de Pasto*, *Escudo Dulce*, *Corona Escarchada*, *Botas Pingüino*, *Núcleo de Lava*, *Colmillo de Lobo Ígneo*, *Bajo-Hacha de Marceline*, *Grimorio de Menta*, *Batería Turbo de BMO*, *Guantelete Elástico*, *Sello Real*, *Corazón de Ooo*).
3. **Puzles Regionales, Carreras Contrarreloj y Coleccionables:**
   - **Al menos 1 Puzle Ambiental por reino (4 en total):** secuencia de Pilares Dulces, Espejos/Runas de Hielo, Braseros Temporizados de Fuego y Campanas de Almas en Nocheosfera.
   - **4 Desafíos Contrarreloj de Anillos (1 por reino):** circuitos de velocidad/plataformas con medalla de bronce/plata/oro.
   - **20 Fragmentos del Enchiridión + 16 Cofres de los Reinos** repartidos en zonas elevadas, cuevas, castillos y puentes laterales, contabilizados en el porcentaje de exploración (`0 % – 100 %`) de cada reino.

### 5.2 Estructura de las 28+ Misiones en Español
Cada uno de los **4 Reinos** debe contar con **al menos 7 misiones (4 de Historia Regional + 3 Secundarias/Gremio = 28+ misiones totales)** con objetivos compuestos (`Talk`, `Explore`, `DefeatCount`, `ClearRift`, `SolvePuzzle`, `DefendNpc`, `TimeTrial`, `CollectItem`, `Purify`, `Recruit`, `UnlockGate`):
- **Arco Regional (4 misiones principales por reino = 16):**
  1. *Reconocimiento y Socorro Inicial* (rescate de habitantes bajo ataque activo).
  2. *Sabotaje/Puzle y Limpieza de Grietas* (resolver el puzle del reino y cerrar grietas de corrupción).
  3. *Defensa del Ritual Fronterizo / Asalto a la Fortaleza* (proteger a Menta/Canela/Explorador/Flambo mientras canalizan el ritual contra oleadas).
  4. *Purificación del Gobernante/Jefe y Apertura de la Barrera Fronteriza* (derrotar y purificar al Jefe del reino y abrir el puente hacia los demás reinos).
- **Misiones Secundarias y de Personaje (3+ por reino = 12+):**
  - *Reino Dulce:* Rescate de los Ciudadanos Gomita de los 4 colores, Patrulla perdida del Guardia Banana, Investigación arcana de Mayordomo Menta.
  - *Reino Helado:* Fiesta y pista de baile del Pingüino Reggaetón, Deslizamiento contrarreloj con la colonia de Pingüinos, El juramento protector del Gólem de Nieve.
  - *Reino de Fuego:* Domesticar y purificar a la manada de Lobos de Fuego, El desafío ardiente de los hermanos Flambo, Centinelas del Puente de Brasas.
  - *Nocheosfera:* Las cuerdas perdidas del bajo de Marceline (concierto al completarla), Ecos del Enchiridión en la prisión sombría, Juicio de las Sombras de Hunson.
- **Clímax Final (Cruce Central → Santuario de la Fractura):** Una vez abiertos los 4 Sellos Regionales, se desbloquea la entrada central para la **Reunión de Todos los Aliados Reclutados** y la **Batalla Final de 4 Fases**.

### 5.3 Interfaz In-Game Premium (`uGUI` + `TextMeshPro` — Especificación Dedicada)
Eliminar todos los paneles `OnGUI` de partida y construir el prefab reutilizable `Assets/_HoraAventura/UI/GameplayHUD/` siguiendo estrictamente [`docs/GAMEPLAY_HUD_REDESIGN_SPEC.md`](GAMEPLAY_HUD_REDESIGN_SPEC.md) y la referencia visual [`docs/evidence/hud/gameplay_hud_reference.jpg`](evidence/hud/gameplay_hud_reference.jpg):
- **Superior izquierda (`PlayerStatusHUD`):** cinta del Reino actual con icono y distancia real al objetivo (`Reino Dulce — 281 m`), retrato circular con marco dorado, nombre, nivel (`Niv. X`), barra verde de salud (`85 / 100`), sub-barra cian segmentada de energía/esquiva y carga violeta de definitiva (`Definitiva 0%..100%`).
- **Centro superior (`CompassHUD`):** brújula horizontal dinámica (`N, NE, E, SE, S, SO, O, NO`) sincronizada con la cámara y marcadores reales de objetivos, misiones, puertas y compañeros.
- **Superior derecha (`MinimapController` + `MinimapWorldMapper`):** minimapa circular con borde dorado, mapa 2D propio por reino, zoom `+`/`-`, tecla `[M]` y **la cara/retrato del personaje local como marcador central orientado**, más iconos de compañeros, portales y objetivos.
- **Debajo del minimapa (`MissionTrackerHUD`):** tarjeta azul marino semitransparente con bordes dorados, título, descripción breve y lista de objetivos con casillas y contadores reales `(0/1)`.
- **Inferior izquierda (`ControlsHintHUD`):** recordatorio discreto y ocultable de controles reales desde `Input System`.
- **Inferior central (`PartyHealthHUD`):** retratos, nombres, barras de salud (`100 / 100`) y estados (`Abatido` / desconectado) en tiempo real de hasta **4 compañeros conectados**.
- **Inferior derecha (`AbilityBarHUD` + `InteractionPromptHUD`):** 4 medallones grandes de habilidades con barrido circular de cooldown, definitiva con marco dorado luminoso, teclas reales de `RealmControls`, prompt contextual `[E] Interactuar / Hablar con ...` e indicador de cargas curativas (`x3`), validado en `1920×1080`, `2560×1440` y `1366×768`.

---

## 6. Hoja de Ruta por Hitos Verificables (`TAREAS 14 a 20`)

Para mantener ingeniería limpia, revisiones estrictas de Antigravity y cero regresiones, la expansión se divide en **6 tareas previas al Build Final**:

1. **`TAREA 14` · Mundo Conectado (`MundoOoo.unity`), Spawns por Reino y Barreras Fronterizas.**
2. **`TAREA 15` · Población Total de Modelos Blender (`37/37` Prefabs), Vida Animada (`561` Clips) y Aliados Combatientes.**
3. **`TAREA 16` · Mecánicas Rejugables (Grietas de Oleadas, Niveles/Reliquias, Puzles, Contrarreloj, Reanimación Cooperativa y Coleccionables).**
4. **`TAREA 17` · Gran Campaña de 28+ Misiones Multi-Etapa en Español.**
5. **`TAREA 18` · Rediseño Completo del HUD Premium (`GameplayHUD` — Etapas A a K según [`GAMEPLAY_HUD_REDESIGN_SPEC.md`](GAMEPLAY_HUD_REDESIGN_SPEC.md) y [`gameplay_hud_reference.jpg`](evidence/hud/gameplay_hud_reference.jpg)).**
6. **`TAREA 19` · Optimización Integral del Continente Conectado + HUD y QA Cooperativo (`1–5` Jugadores en Distintos Reinos por LAN y Relay).**
7. **`TAREA 20` · Build Final Release para Windows x64 y Documentación de Entrega.**
