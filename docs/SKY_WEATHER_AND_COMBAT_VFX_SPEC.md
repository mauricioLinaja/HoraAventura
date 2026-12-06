# Especificación Técnica y Artística — TAREA 24: Cielo Vivo con Nubes, Clima Dinámico Regional y VFX de Combate Anime/Estilizados

**Referencias visuales oficiales para fidelidad 1:1 en `TAREA 24`:**
- **Cielos y Climas de los 4 Reinos:** [`docs/evidence/vfx/sky_weather_reference.jpg`](evidence/vfx/sky_weather_reference.jpg) *(Cuadrícula 2×2: arriba-izq. Reino Dulce con nubes algodón rosadas/doradas, sol y lluvia cristalina; arriba-der. Reino Helado con nubes cian, aurora boreal y copos de nieve; abajo-izq. Reino de Fuego con nubes volcánicas iluminadas desde abajo y gotas de fuego cayendo; abajo-der. Nocheosfera con nebulosa estelar, luna creciente magenta con rayos, nubes púrpura, lluvia espectral y fuegos fatuos).*
- **Efectos de Combate Anime/Slash:** [`docs/evidence/vfx/combat_vfx_reference.jpg`](evidence/vfx/combat_vfx_reference.jpg) *(Arcos curvos de corte en medialuna con núcleo blanco e irradiación cian/violeta, destello estrellado de impacto, haz diagonal luminoso de punta a punta, chispas radiales estiradas y contador de combo).*

---

## 1. Sistema de Cielo Panorámico Ilustrado `360°` con Transición entre Reinos (`FracturedSky`)

### 1.1 Texturas Panorámicas Oficiales Listas para Importar (`docs/evidence/vfx/skies/`)
Para garantizar que el cielo en el juego se vea **idéntico** al arte ilustrado estilo *Hora de Aventura* aprobado por el usuario, ya están generadas y listas las **4 texturas panorámicas de cúpula celeste** (sin montañas ni lluvia fija, con la misma arquitectura de nubes y altura de horizonte para fundirse sin saltos al cruzar puentes):
1. `docs/evidence/vfx/skies/sky_dulce.jpg` — Reino Dulce (cielo celeste/durazno, nubes rosadas/blancas iluminadas y sol radiante).
2. `docs/evidence/vfx/skies/sky_helado.jpg` — Reino Helado (cielo ártico azul/turquesa, nubes cian, estrellas tenues y aurora boreal).
3. `docs/evidence/vfx/skies/sky_fuego.jpg` — Reino de Fuego (cielo carmesí/ámbar y nubes de humo volcánico iluminadas desde abajo en naranja incandescente).
4. `docs/evidence/vfx/skies/sky_nocheosfera.jpg` — Nocheosfera (nebulosa estelar púrpura, luna creciente magenta con venas de rayo y nubes oscuras).

### 1.2 Implementación en Unity URP (`Assets/_HoraAventura/Art/Sky/` + `FracturedSky.shader`)
1. Importar las 4 texturas en `Assets/_HoraAventura/Art/Sky/` (`2048` / `MaxSize 2048` o `4096`, `sRGB = true`, `WrapMode = Repeat` en U y `Clamp` en V; pre-suavizar o mezclar una banda de `~6 %` en el borde horizontal `u = 0 / 1` al importar o dentro del shader para garantizar **cero costura vertical visible en `360°`**).
2. Crear **`FracturedSky.shader`** (Skybox panorámico cilíndrico/esférico ligero en URP, `< 0.25 ms` GPU):
   - Proyecta la dirección de vista `dir` a coordenadas panorámicas sobre la banda superior del horizonte (`dir.y` desde `-0.08` hasta `+0.88`), fundiendo suavemente el cenit extremo (`dir.y > 0.82`) al color cenital del reino y el nadir/horizonte bajo (`dir.y < 0.02`) a la bruma del horizonte (`RenderSettings.fogColor`) para evitar pellizcos polares.
   - Añade rotación acimutal lenta con el viento (`_Time.y * 0.0035`) y pulso sutil de brillo en sol/aurora/lava/luna.
   - Soporta interpolación suave entre dos texturas/pesos (`_SkyTexA`, `_SkyTexB`, `_Blend` o pesos de los 4 reinos actualizados desde `RegionalStreamer`) para que al cruzar cualquiera de los 8 puentes en `MundoOoo` el cielo cambie progresivamente de un reino a otro sin cortes bruscos.
   - Aplicar también en las escenas regionales, `SalaMultijugador` (usando cielo astral/Nocheosfera o transición suave) y `SantuarioFractura`.

---

## 2. Sistema de Clima Dinámico Regional Anclado a Cámara (`RegionalWeather`)

Para lograr lluvia, nieve y lluvia de fuego densas y vistosas con **coste casi nulo (`< 0.2 ms`)**, el emisor **NO** debe cubrir los `2,500 × 2,500 m` del mapa, sino **seguir a la cámara local** en una caja de emisión (`~30 × 18 × 30 m`) usando `ParticleSystemSimulationSpace.World`:

1. **Reino Dulce — Brisa Dulce y Lluvia Ligera Dinámica:**
   - Alterna suavemente entre brisa soleada (motas brillantes doradas/rosas flotando) y **lluvia cristalina suave** (gotas estilizadas inclinadas con `Stretched Billboard` que caen del cielo nublado).
2. **Reino Helado — Nevada Continua y Ventisca Suave:**
   - **Copos de nieve blancos/celestes** cayendo con turbulencia lateral sinusoidal (`Noise module` ligero) y neblina fría sutil a ras de vista.
3. **Reino de Fuego — Lluvia de Gotas de Fuego, Brasas y Ceniza Volcánica:**
   - **Gotas incandescentes de fuego/magma** cayendo diagonalmente con estela luminosa naranja/amarilla HDR + pavesas/brasas ascendentes que parpadean.
4. **Nocheosfera — Lluvia Espectral / Chispas de Fractura:**
   - Gotas/hilos finos violeta-cian y motas de ceniza abisal suspendidas en el aire.
5. *(En `SantuarioFractura` y `SalaMultijugador`: motas astrales/chispas de fractura sutiles acordes al espacio interior).*

---

## 3. Efectos de Pelea Anime / Action-RPG (`StylizedCombatVFX` — Fiel a `combat_vfx_reference.jpg`)

### 3.1 Problema Actual
`CombatEffects.cs` solo emite diminutas partículas cuadradas de `0.075 m`, sin estelas de ataque, sin destellos de impacto ni sensación de fuerza.

### 3.2 Arquitectura del Nuevo Sistema de VFX de Combate (con Object Pooling, `0 B` GC en pelea)
Reemplazar/ampliar `CombatEffects.cs` y conectar tanto ataques de los **5 héroes** (`Basic`, `Combo`, `Special`, `Ability`, `Ultimate`), como impactos cuerpo a cuerpo/proyectiles de **aliados, enemigos y jefes** (replicado en red a través de los eventos/estados de acción existentes en `RealmPlayer` y `RealmNpc`):

1. **Arcos Curvos 3D de Corte en Medialuna (`SlashArc` — el elemento protagonista de `combat_vfx_reference.jpg`):**
   - Generar una malla curva de medialuna ahusada (`Tapered Crescent Ribbon Mesh`, `24–32` segmentos suaves) con un **shader URP Additive / Premultiplied HDR (`StylizedSlash.shader`)** que anime el barrido angular UV de cola a punta en `0.14–0.24 s`:
     - **Doble capa cromática como en la imagen de referencia:** núcleo interior **blanco incandescente** + halo exterior vibrante y un **segundo contra-arco cruzado traslúcido en violeta/magenta o cian** en golpes de combo, especiales y definitivas.
     - Orientación real según el golpe:
       - `AttackBasic`: tajo diagonal `-32°` amplio (`~2.4 m` de radio).
       - `AttackCombo`: tajo cruzado inverso `+35°` + contra-arco secundario magenta/cian.
       - `AttackSpecial`: anillo/torbellino `360°` doble (como el giro de Finn) o onda expansiva frontal.
       - `Ability` y `Ultimate`: gran ráfaga multicapa (`3.5–5.0 m`) con anillos de energía y pilares/estelas de luz.
     - Paleta personalizada por héroe:
       - **Finn:** Cian eléctrico + contra-arco violeta/magenta y núcleo blanco (idéntico a `combat_vfx_reference.jpg`), oro solar en `Ultimate`.
       - **Jake:** Ámbar/oro ardiente + ondas de choque blancas.
       - **BMO:** Turquesa digital + magenta neón.
       - **Dulce Princesa:** Rosa alquímico + lavanda brillante.
       - **Rey Helado:** Azul glaciar + blanco cristalino y esquirlas de hielo.
2. **Destello Estrellado de Impacto + Haz Diagonal Largo (`HitFlash & CrossBeam` — centro exacto de `combat_vfx_reference.jpg`):**
   - Al impactar un golpe (`ResolveStrike` en jugador y golpes de NPC/Jefe):
     - **Estrella de impacto multicapa (`Starburst Quad`):** destello puntiagudo de 8–12 puntas con centro blanco puro y borde magenta/cian que escala rápido en `0.09 s`.
     - **Haz de luz diagonal largo (`Cross Slash Ray`):** línea luminosa afilada y alargada (`3.5–6.0 m` de punta a punta con núcleo blanco y halo magenta/cian, tal cual la línea brillante que cruza toda la imagen de referencia) en golpes de combo, críticos, habilidades y definitivas.
     - **Chispas radiales estiradas (`Speed-Line Sparks`) + Anillo de onda de choque (`Shockwave Ring`)** reemplazando por completo los cuadritos antiguos.
3. **Post-Procesado URP `Bloom` Calibrado + Impulso de Cámara + Contador de Combo en `GameplayHUD`:**
   - Asegurar `Bloom` activo y limpio en el `Volume` de juego (`threshold ~1.05`, `intensity ~0.55`, `scatter ~0.65`) para que los arcos blancos/cian/magenta brillen de verdad sin quemar la UI (el Canvas Overlay queda fuera del post-procesado o sin sobreexposición).
   - Añadir sacudida corta de cámara (`0.06–0.10 s`, amplitud sutil `0.08–0.16 m`) al conectar golpes fuertes/especiales/definitivas.
   - **Widget de Combo en `GameplayHUD` (inspirado en `"14 Hits / Damage"` de la referencia, estilizado con `HUDTheme`):** al encadenar `>= 2` impactos seguidos dentro de `3.0 s`, mostrar a la derecha media de la pantalla un contador dinámico con pulso de escala (**`14 GOLPES`** + **`Daño total`**) que se desvanece suavemente al terminar la racha.

---

## 4. Criterios de Aceptación y Rendimiento (`TAREA 24`)

1. **Presupuesto estricto `p95 < 16.67 ms` (`>= 60 FPS`) a `1920 × 1080` en la GTX 1650** con el nuevo cielo de nubes, el clima activo Y combates con efectos de corte/impacto en pantalla (`Object Pool` preasignado, `0` instanciaciones con `GC` por golpe).
2. **Sincronización Cooperativa:** en LAN y Unity Relay, los compañeros ven los arcos de corte y destellos de impacto de los demás jugadores en tiempo real con `0` errores.
3. **Evidencia Visual (`docs/evidence/tarea24/`):**
   - Capturas reales `1920 × 1080` mostrando:
     1. El nuevo cielo con nubes + clima activo en cada uno de los **4 reinos** (lluvia/brisa en Dulce, nevada en Helado, lluvia de gotas de fuego en Fuego y cielo/clima espectral en Nocheosfera).
     2. **Combate en acción** capturado en el instante exacto del tajo e impacto (mostrando los grandes arcos curvos cian/magenta, el destello estrellado, el haz diagonal luminoso y el contador de `GOLPES` en el HUD, para compararlo directamente contra [`combat_vfx_reference.jpg`](evidence/vfx/combat_vfx_reference.jpg)).
