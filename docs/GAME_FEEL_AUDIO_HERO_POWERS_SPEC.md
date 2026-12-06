# Especificación Técnica y de Diseño — TAREA 25: Audio Dinámico Total, Espada/Poderes Únicos de los 5 Héroes, Game Feel RPG y Vida Social Cooperativa

Por selección directa del usuario (`puntos #1, #2, #3 y #6`), esta tarea incorpora cuatro pilares de inmersión y sensación de juego (*Game Feel* AAA) antes del Ejecutable Final (`TAREA 26`), manteniendo **`p95 < 16.67 ms` (`>= 60 FPS`) a `1920 × 1080` en la GTX 1650** y **`0` errores en Local, LAN y Unity Relay**.

---

## 1. Pilar `#1` — Sistema de Audio Dinámico Completo (`RealmAudioDirector`)

Actualmente el proyecto tiene `0` archivos de audio. Se implementará un director de audio modular sin dependencias propietarias externas (generando clips `.wav` limpios y musicales mediante síntesis multipista en Python o procedural de alta calidad en `Assets/_HoraAventura/Audio/`, con controles de volumen en el menú `Esc` y en la Guía):

1. **Música Regional Adaptativa con *Crossfade* Suave (`1.8 s`):**
   - **Portada / Sala Cooperativa:** tema cálido astral de aventura con arpegios y campanas suaves.
   - **Reino Dulce:** melodía alegre, luminosa y aventurera estilo *Adventure Time* (sintetizador chiptune cálido + cuerdas/marimba).
   - **Reino Helado:** tema cristalino, místico e invernal (campanas celestes, pads etéreos y pulso suave).
   - **Reino de Fuego:** percusión rítmica intensa, metales graves y energía volcánica.
   - **Nocheosfera:** línea de **bajo eléctrico oscuro** + sintetizador gótico. Además, durante el evento de cierre/concierto de Marceline (`MAR_Bass_Play`), reproducir un *riff* protagonista de bajo eléctrico sincronizado.
   - **Música de Jefe / Santuario de la Fractura:** cuando hay un `RealmBoss` activo en combate cercano o dentro de `SantuarioFractura`, fundir automáticamente a un tema épico de batalla y regresar al tema regional al vencerlo.
2. **Efectos de Sonido Jugosos (`SFX` 3D/2D con variación ligera de *pitch* `0.94–1.06`):**
   - **Combate:** *whoosh* afilado de espada/ataque (`Basic`/`Combo`), giro energético (`Special`), estallido mágico (`Ability`), trueno heroico (`Ultimate`), impacto contundente anime al golpear enemigos, cristal de **Esquiva Perfecta**, curación (`H`) y caída/reanimación.
   - **Mundo e Interfaz:** clic dorado y confirmación en botones del HUD/Portada, fanfarria corta al abrir cofres (`SM_Cofre_Tesoro`), recoger fragmentos del Enchiridión, cruzar un aro de contrarreloj, desbloquear un portón fronterizo y pasos rítmicos suaves.
   - **Ambiente Climático:** bucle sutil de lluvia suave (Dulce), viento ártico (Helado), crepitar volcánico (Fuego) y murmullo espectral (Nocheosfera).

---

## 2. Pilar `#2` — Espada 3D Real de Finn + Poderes Visuales Icónicos de los 5 Héroes

Cada uno de los 5 personajes jugables debe sentirse visualmente único al combatir (tanto en local como replicado en los demás jugadores por red):

1. **Finn — Espada 3D Equipada (`Finn_Sword.fbx`) + Estela de Hoja:**
   - Importar `C:\Users\Usuario\Documents\realidadVirutal\PfinalBlender\personajesPrincipales\finn\Finn_Sword.fbx` en `Assets/_HoraAventura/Art/Props/Weapons/Finn_Sword.fbx` con materiales URP (hoja metálica luminosa y empuñadura dorada) y anclarla con escala y rotación naturales en el hueso `Hand.R` del prefab de Finn (jugable y showcase de combate) junto con un `TrailRenderer` cian/dorado activo durante los ataques.
2. **Jake — Estiramiento y Puños/Cuerpo Gigante (`Elastic Stretch`):**
   - Durante `Special`, `Ability` y `Ultimate`, escalar dinámicamente con curva elástica suave (`AnimationCurve`) los huesos de antebrazos/manos (`2.2×–2.8×` en golpes pesados) o la escala general del modelo (`1.65×` breve en `Ultimate`) acompañado de un anillo dorado de grieta sísmica en el suelo.
3. **BMO — Ráfaga de Píxeles y Cubos 8-Bit:**
   - Sus ataques y habilidades proyectan vóxeles/píxeles luminosos turquesa, verde y magenta estilo videojuego retro que estallan al impactar.
4. **Dulce Princesa — Cristales y Esferas Alquímicas Rosas:**
   - Sus habilidades lanzan proyectiles/estallidos cristalinos rosa-lavanda con anillos de alquimia brillante en el punto de impacto.
5. **Rey Helado — Picos Glaciares 3D del Suelo:**
   - Al ejecutar sus hechizos/especiales/definitiva, emergen del suelo coronas de estalagmitas/cristales de hielo 3D cian translúcido (`0.35 s` de subida rápida y disolución limpia, usando *pool* sin GC).

---

## 3. Pilar `#3` — Números de Daño Flotantes, Esquiva Perfecta (*Flash Dodge*) y Golpe Final Cinematográfico

1. **Números de Daño Flotantes (`DamagePopupsHUD` en `GameplayHUD`, `0 B` GC):**
   - Pool preasignado de etiquetas `TextMeshProUGUI` proyectadas desde la posición 3D del enemigo golpeado con arco parabólico corto (`0.65 s`):
     - Golpes básicos: blanco/crema nítido con contorno azul noche (`28`).
     - Golpes fuertes / `Special` / `Ability` / `Ultimate`: dorado imperial más grande con escala de rebote (**`¡76!`**).
     - Curación propia/aliada: verde esmeralda (`+35`).
2. **Esquiva Perfecta (`Flash Dodge` con Silueta Fantasma Cian):**
   - Si el jugador pulsa `Dodge` cuando hay un ataque enemigo inminente o aviso telegráfico cercano (`<= 3.8 m` o dentro de área de telegraph a punto de detonar, con enfriamiento interno de `2.0 s`), activar **Esquiva Perfecta**:
     - Dejar una **silueta fantasma semitransparente cian brillante (*afterimage*)** en la pose exacta del héroe que se desvanece en `0.35 s`.
     - Otorgar breve invulnerabilidad (`0.40 s`), sonido cristalino y **`+20 %` de carga de Definitiva** (procesado con autoridad del Host en `PlayerCombat` / `RealmPlayer`).
3. **Golpe Final Cinematográfico contra Jefes y Campeones:**
   - Al derrotar un `RealmBoss`, Campeón de Élite de Grieta o fase final del Santuario:
     - En partida de **1 jugador (offline):** aplicar micro *hit-stop / slow-motion* seguro (`Time.timeScale = 0.28f` durante `0.32 s` reales `unscaledTime`, restaurando siempre `1.0f` incluso al cambiar de escena).
     - En partida **multijugador en red:** **NO** alterar `Time.timeScale` global (para no afectar ticks de `UnityTransport`/NGO); ejecutar impulso de FOV de cámara local (`-5°` suave y retorno), destello radial dorado y sonido de remate épico para todos los jugadores cercanos.

---

## 4. Pilar `#6` — Globitos de Diálogo Vivos en Ciudadanos + Pings Cooperativos en Red

1. **Globitos Flotantes de Vida Cotidiana (`NpcAmbientBubbles` en `GameplayHUD`):**
   - Hasta `3` globitos simultáneos en pantalla (estilo `HUDTheme` compacto, azul noche/borde dorado) sobre ciudadanos y guardias amistosos cercanos (`<= 16 m`) que no estén en combate, rotando cada `5–8 s` frases cortas y carismáticas en español propias de cada reino (Reino Dulce, Reino Helado, Reino de Fuego, Nocheosfera y Puentes).
2. **Sistema de Pings y Avisos Rápidos Cooperativos Sincronizados (`Tecla [T]` / Rueda o Pulsación):**
   - Permitir a cualquier jugador enviar un **Ping Cooperativo** hacia el punto mirado (o su propia posición si está abatido: **`¡Ayuda!`**, **`¡Por aquí!`**, **`¡Enemigo / Jefe!`** contextual según lo que apunte la cámara):
     - Replicar el ping de forma ligera por `RealmSession` (con límite anti-spam de `1.2 s` por jugador).
     - Mostrar durante `5.0 s` un **haz/baliza vertical luminosa en el mundo 3D**, un icono pulsante en el **Minimapa y la Brújula** y una etiqueta flotante con el nombre del compañero (`"Jake: ¡Por aquí! · 34 m"`) + sonido corto de aviso.

---

## 5. Verificación y Evidencia (`docs/evidence/tarea25/`)

1. **Rendimiento:** `p95 < 16.67 ms` (`>= 60 FPS`) a `1920 × 1080` en la GTX 1650 con audio, cielo, clima, espada/poderes, números flotantes y globitos activos, y `0 B` de basura por golpe una vez calentados los pools.
2. **Multijugador:** Local, LAN (5 jugadores) y Unity Relay (2 jugadores) verificando replicación de la espada de Finn, poderes visuales, pings cooperativos y `0` errores de consola / `0` avisos TMP.
3. **Capturas Reales `1920 × 1080`:**
   - Finn empuñando su `Finn_Sword` con estela luminosa y números de daño flotantes en pantalla.
   - Jake agigantado / Rey Helado invocando picos de hielo / Esquiva Perfecta con silueta fantasma cian.
   - Ciudadanos con globitos de diálogo + Ping cooperativo activo en el mundo y minimapa.
