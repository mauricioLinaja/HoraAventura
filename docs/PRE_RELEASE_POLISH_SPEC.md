# Especificación de Expansión Pre-Ejecutable v3: Mundo Densamente Poblado, Pantalla de Inicio Premium y Modelado/Integración Blender 1:1

Por instrucción directa del usuario antes de generar el ejecutable final, se incorporan cuatro hitos obligatorios previos al Build Release de Windows x64 (`TAREAS 20–24`):

1. **`TAREA 20` — Población Masiva de NPCs Buenos y Malos en Todo el Continente (`MundoOoo.unity`)**
2. **`TAREA 21` — Rediseño Completo de la Pantalla de Inicio y Sala Cooperativa (`HUDTheme` / Estilo Fractured Realms)**
3. **`TAREA 22` — Modelado 3D en Blender de los 16 Props y Estructuras Fieles 1:1 a las 3 Láminas Oficiales (`docs/evidence/props/`)**
4. **`TAREA 23` — Exportación FBX, Materiales URP Emisivos y Reemplazo Total de Primitivas en Unity (`MundoOoo.unity` y `SantuarioFractura.unity`)**
5. **`TAREA 24` — Build Final Release Windows x64 (`Builds/Windows64/`) y Documentación de Entrega**

---

## 1. TAREA 20 — Población Masiva y Distribución Total de NPCs (`200–240` NPCs Residentes)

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
     - **Buenos / Habitantes pacíficos o aliados (`~18–22`):** habitantes no hostiles / vigías rebeldes en refugios y bordes seguros.
     - **Malos (`~32–38`):** hordas y patrullas densas de enemigos corruptos repartidas por los 11 sectores (`ABI`, `ARE`, `BOS`, `CAV`, `CIU`, `EXT`, `FRO`, `PAL`, `POR`, `PRI` y `VAL`).
  5. **Puentes y Cruce Central (`~16–20` residentes):**
     - Centinelas amistosos en los estribos seguros y patrullas corruptas en los descansos intermedios de los puentes largos y alrededor del Cruce Central.

### 1.3 Requisitos Técnicos de IA, Animación y Red
1. **100 % sobre `NavMesh` válido y sin solapamientos (`>= 2.2 m`):** `npcId` único, rutinas variadas (`Patrol` de `8–25 m`, `Converse`, `Guard`, `Dance`/`Cheer`, `Wander`), cero interferencia con las 28 misiones existentes.
2. **LOD de Simulación en Host y Culling de Animadores Lejanos:** actualización reducida en el Host para NPCs a `> 95 m` de cualquier jugador y ocultación/culling de `Animator`/`SkinnedMeshRenderer` lejanos en cliente/local para sostener **`p95 < 16.67 ms` (`>= 60 FPS`) a `1920 × 1080` en la GTX 1650**.
3. **Escalabilidad de `RealmSession` (`SendWorld`):** soportar `320+` NPCs registrados y mantener ancho de banda `< 220 KiB/s` con 5 jugadores repartidos en los 4 reinos.

---

## 2. TAREA 21 — Interfaz de Inicio y Sala Cooperativa Premium (`SalaMultijugador.unity`)

1. **Dirección Visual:** idéntica al HUD Premium aprobado en `TAREA 18` (`HUDTheme`: azul marino `#101A33` / `#162447`, doble bisel en oro imperial `#E8C266` / `#FFF0B8`, rombos ornamentales, emblema **`HORA AVENTURA · FRACTURED REALMS`**, cero `OnGUI`).
2. **Flujo Completo:**
   - **Pantalla de Portada (`Title Screen`):** emblema real superior + botones biselados (`Jugar en Solitario / Continuar Campaña` con resumen del progreso guardado, `Crear Sala Cooperativa (LAN / Internet Relay)`, `Unirse con Código / IP`, `Guía de Controles y Reinos`, `Salir`).
   - **Vista de Sala Cooperativa y Selección de Héroe (1–5 jugadores):** medallones circulares dorados con los 5 retratos reencuadrados, ficha del héroe con nivel y vista previa de sus 4 habilidades usando los iconos del `AbilityBarHUD`, panel `ESCUADRA (X/5)` estilo `PartyHealthHUD`, botón `Copiar código`, estado `Listo` y botón dorado **`¡ENTRAR A OOO!`**.
3. **Evidencia:** capturas reales `1920 × 1080` y `1366 × 768` en `docs/evidence/tarea21/` con `0` errores y `0` avisos TMP en Local, LAN y Relay.

---

## 3. TAREA 22 — Diseño y Modelado 3D en Blender Fiel a las 3 Láminas Oficiales

1. **Carpeta fuente en Blender:** `C:\Users\Usuario\Documents\realidadVirutal\PfinalBlender\Props_FracturedRealms\`.
2. **Alcance obligatorio:** modelar en Blender (vía scripts Python de Blender + verificación geométrica y de silueta) **los 16 modelos** especificados en [`BLENDER_PROPS_REPLACEMENT_LIST.md`](BLENDER_PROPS_REPLACEMENT_LIST.md) replicando con la máxima fidelidad posible:
   - [`docs/evidence/props/lamina1_props_mundo.jpg`](evidence/props/lamina1_props_mundo.jpg): `SM_Grieta_Fractura`, `SM_Cofre_Tesoro` (con tapa articulada y animación `Open`), `SM_Fragmento_Enchiridion`, `SM_Baliza_Viaje`, `SM_Pedestal_Reliquia`, `SM_Aro_Contrarreloj`.
   - [`docs/evidence/props/lamina2_totems_puzles.jpg`](evidence/props/lamina2_totems_puzles.jpg): `SM_Puzle_PilarAzucar`, `SM_Puzle_RunaHielo`, `SM_Puzle_BraseroFuego`, `SM_Puzle_CampanaAlmas`, `SM_Hito_Pista`.
   - [`docs/evidence/props/lamina3_arquitectura_epica.jpg`](evidence/props/lamina3_arquitectura_epica.jpg): `SM_Porton_Frontera` (con sub-malla `Sello_Energia`), `SM_Columna_Santuario`, `SM_Nucleo_EcoFractura` (corrupto), `SM_Sello_Restaurado` (purificado) y `SM_Portal_Santuario` (con sub-malla `Vortice_Portal`).
3. **Puerta de Calidad Visual en Blender (`docs/evidence/tarea22/`):**
   - Renderizar en Blender tres láminas comparativas de estudio en la misma disposición (`render_lamina1.png`, `render_lamina2.png`, `render_lamina3.png`) + vistas multi-ángulo y métricas de QA geométrico (`0` caras invertidas, escala `1,1,1`, pivote en `Z = 0`, materiales PBR/toon y canales emisivos limpios) y exportar los `.fbx` listos para Unity. Antigravity auditará directamente los renders de Blender contra las 3 imágenes del usuario.

---

## 4. TAREA 23 — Integración en Unity y Reemplazo Total de Primitivas

1. Importar los 16 `.fbx` en `Assets/_HoraAventura/Art/Props/FracturedRealms/` con materiales URP Lit/Unlit configurados (emisión activa en cristales, grietas magenta, runas cian, lava, llamas, vórtice y sello de energía con transparencia limpia).
2. Reemplazar el **100 %** de las primitivas provisionales en `MundoOoo.unity` y `SantuarioFractura.unity`:
   - `12` cápsulas de `FractureRift`, `16` cofres (conectando apertura de tapa), `20` fragmentos del Enchiridión, `4` balizas, `12` pedestales de reliquia, `20` aros de contrarreloj, `12` tótems de puzles, `4` hitos de pista, `9` portones `RealmFrontierGate` (conmutando `Sello_Energia` al abrirse) y las `12` columnas + núcleo corrupto/purificado + portales en `SantuarioFractura` y `Nocheosfera`.
   - Añadir rotación/flotación suave eficiente a los cristales/fragmentos/vórtices visibles y actualizar lotes estáticos si aplica manteniendo **`p95 < 16.67 ms` a 1080p** y `0` errores en Local, LAN y Relay.
3. Entregar capturas reales en Unity a `1920 × 1080` de cada familia de props integrada en el mundo en `docs/evidence/tarea23/`.

---

## 5. TAREA 24 — Build Final Release Windows x64 y Documentación

- Compilar el ejecutable final Release (`StandaloneWindows64`, `BuildOptions.None`, sin `Development Build`) en `HoraAventura\Builds\Windows64\`, validar Local + LAN + Unity Relay sobre el `.exe` Release y publicar `README.md` y `docs/RELEASE_NOTES.md`.
