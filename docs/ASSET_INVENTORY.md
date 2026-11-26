# Inventario de recursos Blender

**TAREA 00 · Hora Aventura: Fractured Realms · 26 de noviembre de 2026**

Origen indicado por el usuario: `PfinalBlender (origen local)`. Las rutas de este inventario parten de esa carpeta. Se localizaron 230 archivos `.blend` en las tres áreas de trabajo: 41 de mapas, 108 de NPC y 81 de personajes principales. Los totales incluyen respaldos y etapas de producción.

Se abrieron 59 archivos candidatos en Blender `5.2.3 LTS` con la ejecución automática deshabilitada. Se verificaron las escenas, mallas, armaduras, materiales y Actions con claves. En esos archivos no se detectaron imágenes de archivo faltantes ni bibliotecas `.blend` enlazadas. Los recuentos de Actions incluyen poses y animaciones auxiliares. La validación de clips exportables, materiales procedurales, drivers, rendimiento y compatibilidad de rigs queda para la exportación e importación según el plan. Los originales quedaron en su ubicación y no se generaron FBX ni se importaron assets en Unity.

## Mapas

- **Reino Dulce.** `mapas/CandyKingdom/Candy_Kingdom_Optimized.blend`, con 399 objetos de malla y 19 materiales. Candidato inicial por ser la etapa optimizada.
- **Reino Helado.** `mapas/IceKingdom/Blender/IceKingdom_Expanded_Master.blend`, con 1.172 objetos de malla y 21 materiales. Conservar como opciones independientes `IceKingdom_Master.blend`, `IceKingdom_Refined_Master.blend` e `IceKingdom_Multiplayer_Master.blend`. El informe de la expansión registra rutas y prototipos de LOD con validación de navegación y multijugador pendiente en Unity. Revisar ambas variantes de alcance antes de fijar el mapa de integración.
- **Reino de Fuego.** `mapas/ReinoDeLava/FireKingdom_Final_Master.blend`, con 2.981 objetos de malla y 64 materiales. Su informe registra una validación en una escena Unity aislada y materiales de lava adaptados a URP.
- **Nocheosfera.** `mapas/Nocheosfera/Nightosphere_Final_Master.blend`, con 2.225 objetos de malla y 81 materiales. Considerar también el kit modular de la misma carpeta para la fase de integración.

## Cinco personajes principales

- **Finn.** `personajesPrincipales/finn/Finn_Master.blend`. Un rig y 13 Actions con claves.
- **Jake.** `personajesPrincipales/jake/Jake_Master_Rigged.blend`. Un rig y 13 Actions con claves.
- **BMO.** `personajesPrincipales/BMO/BMO_Animation_Master.blend`. Un rig y 15 Actions con claves. Su guía registra 14 clips de juego. Existe `BMO_Unity_Export.blend` como derivado separado.
- **Rey Helado.** `personajesPrincipales/iceking/IceKing_Animation_Master.blend`. Un rig y 85 Actions con claves, incluyendo datos auxiliares. Su guía identifica 16 acciones `IK_…` para revisión individual.
- **Princesa.** `personajesPrincipales/pincess/Princesa_Rig_Animaciones.blend`. Un rig y 12 Actions con claves. El máster y el README la identifican como «Princesa». Se conserva esa denominación hasta confirmar el nombre de juego. **Princesa Flama** está en otro archivo dentro de `PersonajesNPC`.

## NPC con variante normal y corrompida confirmadas

En los másteres que contienen ambas formas, se conserva el archivo completo y se registra cómo distinguirlas. Las etapas anteriores se conservan como puntos de referencia. Las formas especiales y las transiciones se registran por separado para que la integración pueda elegir sus rigs, clips y VFX correspondientes.

### Reino Dulce

- **Guardia Banana.** `PersonajesNPC/reinoDulce/guardiaBanana/BananaGuard_Final_Master.blend`. Colecciones `BG_GUARD_NORMAL` y `BG_GUARD_CORRUPTED`, un rig y 28 Actions. Fuentes por etapa: `BananaGuard_04_NormalAnimations.blend` y `BananaGuard_05_Corrupted.blend`.
- **Ciudadanos Gomita.** `PersonajesNPC/reinoDulce/ciudadanosGomita/GummyCitizens_Final_Master.blend`. Azul, verde, rojo y amarillo tienen cada uno rig normal y corrompido. Ocho rigs y 22 Actions compartidas en el máster. Fuentes: `GummyCitizens_04_NormalAnimations.blend` y `GummyCitizens_05_Corrupted.blend`.
- **Guardián de Chicle.** `PersonajesNPC/reinoDulce/guardianChicle/GumballGuardian_Final_Master.blend`. `GGU_NORMAL` y `GGU_CORRUPTED`, dos rigs y 34 Actions. `GGU_Boss_PhaseTransition` es una transición animada del jefe. Se confirmaron dos variantes de modelo. Fuentes: `GumballGuardian_04_NormalAnimations.blend` y `GumballGuardian_05_CorruptedBoss.blend`.

### Reino Helado

- **Pingüino normal / corrompido.** Archivos separados en `PersonajesNPC/reinoHelado/pinguino`. Normal en `pinguinoGounter/06_Pinguino_Normal_ANIMACIONES.blend`, un rig y ocho Actions `IPN_`. También existe `pinguinoGounter/07_Pinguino_Normal_UNITY.blend`. Corrompido en `Penguin_Corrupted/06_Penguin_Corrupted_ANIMACIONES.blend`, escena `PENGUIN_CORRUPTED`, un rig y diez Actions `COR_`. Conservar ambas fuentes. Falta comprobar si comparten esqueleto o pueden reutilizar clips en Unity.

### Reino de Fuego

- **Princesa Flama.** `PersonajesNPC/reinoFuego/princesaFlama/FlamePrincess_Final_Master.blend`. `FP_NORMAL` en la escena normal `Scene` y variante corrompida en `FP_CORRUPTED`. Dos rigs y 71 Actions, entre ellas `FP_Corrupt_Transformation`. Fuentes: `FlamePrincess_04_NormalAnimations.blend` y `FlamePrincess_05_Corrupted.blend`.
- **Flambo.** `PersonajesNPC/reinoFuego/FLAMBO/Flambo_Final_Master.blend`. `FL_NORMAL` y `FL_CORRUPTED`, dos rigs y 59 Actions. Fuentes: `Flambo_04_NormalAnimations.blend` y `Flambo_05_Corrupted.blend`.
- **Guardia de Fuego.** `PersonajesNPC/reinoFuego/guardiadFuego/FireGuard_Final_Master.blend`. `FG_NORMAL` y `FG_CORRUPTED`, dos rigs y 50 Actions. Fuentes: `FireGuard_04_NormalAnimations.blend` y `FireGuard_05_Corrupted.blend`.
- **Lobo de Fuego.** `PersonajesNPC/reinoFuego/loboFuego/FireWolf_Final_Master.blend`. `FW_NORMAL` y `FW_CORRUPTED`, dos rigs y 52 Actions. Fuentes: `FireWolf_04_NormalAnimations.blend` y `FireWolf_05_Corrupted.blend`.

### Nocheosfera

- **Marceline.** `PersonajesNPC/nocheosfera/marceline/Marceline_Final_Master.blend`. Escenas `MAR_NORMAL`, `MAR_CORRUPTED` y `MAR_BAT_FORM`. Tres rigs y 66 Actions con claves. La forma de murciélago tiene su propio rig. El máster contiene `MAR_Corrupt_Transformation` y `MAR_Bat_Transformation`. Fuentes: `Marceline_04_NormalAnimations.blend` y `Marceline_05_Corrupted.blend`.
- **Hunson Abadeer.** `PersonajesNPC/nocheosfera/Hunson/Hunson_Final_Master.blend`. Escenas `HUN_NORMAL`, `HUN_CORRUPTED` y `HUN_MONSTROUS`, más `HUN_TRANSFORM_CORRUPTED` y `HUN_TRANSFORM_MONSTROUS`. Siete rigs contando los auxiliares de transición y 69 Actions. La forma monstruosa es un modelo separado. Fuentes: `Hunson_04_NormalAnimations.blend` y `Hunson_05_PowersAndCorrupted.blend`. Su QA previo registra UV incompletas y materiales procedurales, aspectos que requieren revisión al exportar.

## Otros NPC identificados

- **Canela.** `PersonajesNPC/reinoDulce/canela/CinnamonBun_Final_Master.blend`, un rig y 30 Actions. La etapa `CinnamonBun_05_SpecialAnimations.blend` añade animaciones especiales. Variante corrompida sin verificar.
- **Mayordomo Menta.** `PersonajesNPC/reinoDulce/mayordomoMenta/PeppermintButler_Final_Master.blend`, un rig y 24 Actions. `PeppermintButler_05_Magic.blend` añade magia. `PB_InspectCorruption` y `PB_Purify` describen acciones del personaje. Variante corrompida sin verificar.
- **Criatura de Nieve.** `PersonajesNPC/reinoHelado/golem/Snow_Golem_Normal.blend`, un rig y diez Actions. `ICE_SNOW_GOLEM_ETAPA06.blend` también conserva diez Actions. Variante corrompida sin verificar.
- **Pingüino Reggaetón.** `PersonajesNPC/reinoHelado/pinguino/Penguin_Reggaeton/06_Penguin_Reggaeton_ANIMACIONES.blend`, un rig y nueve Actions. Existe `07_Penguin_Reggaeton_UNITY.blend`. Se registra como variante independiente del pingüino corrompido.
- **Diablillo Demoníaco y Carcelero Demoníaco.** No se localizaron como archivos `.blend` dedicados por nombre en el árbol inventariado. Su presencia dentro de otra escena o bajo otra denominación queda por verificar.

## Entrega a Antigravity

Revisar que las fuentes seleccionadas coincidan con las versiones aprobadas, en especial los másteres del Reino Helado y la identificación de la Princesa. Comprobar la relación de rigs del pingüino, los clips de cambio de forma y qué referencias de VFX o scripts embebidos necesita cada vista previa antes de preparar una exportación. El inventario corresponde a una inspección de lectura. La revisión de Antigravity y la verificación de los recursos dentro del proyecto Unity principal están pendientes.
