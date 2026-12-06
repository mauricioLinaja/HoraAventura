# Especificación Técnica y Artística — TAREA 24: Cielo Vivo con Nubes, Clima Dinámico Regional y VFX de Combate Anime/Estilizados

**Referencias visuales oficiales para fidelidad 1:1 en `TAREA 24`:**
- **Cielos y Climas de los 4 Reinos:** [`docs/evidence/vfx/sky_weather_reference.jpg`](evidence/vfx/sky_weather_reference.jpg) *(Cuadrícula 2×2: arriba-izq. Reino Dulce con nubes algodón rosadas/doradas, sol y lluvia cristalina; arriba-der. Reino Helado con nubes cian, aurora boreal y copos de nieve; abajo-izq. Reino de Fuego con nubes volcánicas iluminadas desde abajo y gotas de fuego cayendo; abajo-der. Nocheosfera con nebulosa estelar, luna creciente magenta con rayos, nubes púrpura, lluvia espectral y fuegos fatuos).*
- **Efectos de Combate Anime/Slash:** [`docs/evidence/vfx/combat_vfx_reference.jpg`](evidence/vfx/combat_vfx_reference.jpg) *(Arcos curvos de corte en medialuna con núcleo blanco e irradiación cian/violeta, destello estrellado de impacto, haz diagonal luminoso de punta a punta, chispas radiales estiradas y contador de combo).*

---

## 1. Sistema de Cielo Estilizado con Nubes Reales (`FracturedSky`)

### 1.1 Problema Actual
Las escenas usan un fondo de cielo plano sin nubes, astro celeste ni movimiento atmosférico, haciendo que el horizonte se perciba vacío.

### 1.2 Solución Técnica en Unity URP (`< 0.4 ms` GPU, `0 B` GC)
1. **Shader de Skybox Procedural Estilizado (`Assets/_HoraAventura/Shaders/FracturedSky.shader`):**
   - **Cúpula atmosférica multicapa** evaluada en fragment shader (cero geometría extra):
     - Gradiente cenit → horizonte → nadir con dispersión cálida alrededor del disco solar/lunar.
     - **Dos capas de nubes cartoon volumétricas estilizadas** (cúmulos esponjosos grandes con borde iluminado *silver-lining* + cirros altos suaves) animadas con desplazamiento lento de viento (`_Time.y`).
     - **Disco celeste** (sol radiante en reinos diurnos / luna mística con halo y estrellas tenues o aurora en Helado y Nocheosfera).
2. **Transición Suave por Reino desde `RegionalStreamer`:**
   - Al caminar entre reinos en `MundoOoo` (y en `SalaMultijugador` / `SantuarioFractura`), interpolar suavemente (`Color.Lerp` / `Mathf.Lerp`) los parámetros del cielo:
     - **Reino Dulce:** cielo azul celeste luminoso, grandes nubes blancas/rosadas tipo algodón de azúcar con bordes dorados cálidos.
     - **Reino Helado:** cielo ártico cian/azul pálido, nubes invernales densas y bandas suaves de **aurora boreal** turquesa/violeta en lo alto.
     - **Reino de Fuego:** cielo volcánico dramático carmesí/ámbar oscuro, nubes de humo iluminadas desde abajo en naranja incandescente.
     - **Nocheosfera:** cielo abisal púrpura/índigo profundo, nubes desgarradas magenta, nebulosa/estrellas y luna carmesí.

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
