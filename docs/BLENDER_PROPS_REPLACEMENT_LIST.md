# Lista Completa de Placeholders (Cápsulas, Cubos, Esferas y Cilindros) para Reemplazar con Modelos de Blender

Este inventario detalla **todos los objetos geométricos provisionales (primitivas de Unity)** que Codex colocó en `MundoOoo.unity` y `SantuarioFractura.unity` para representar mecánicas jugables, junto con sus medidas exactas en metros para que al modelarlos en **Blender** encajen `1:1` sin romper colisiones ni misiones.

> **Convención recomendada en Blender para todos estos props:**
> - **Escala:** `1 unidad = 1 metro` (`Ctrl + A -> Apply All Transforms` antes de exportar a `.fbx`).
> - **Pivote (Origin):** en el **centro de la base (`Z = 0`)** para todo objeto apoyado en el suelo, o en el centro geométrico para objetos flotantes (aros/fragmentos).
> - **Estilo:** Cartoon 3D limpio de *Hora de Aventura* (siluetas redondeadas/expresivas, colores sólidos vibrantes o materiales por cara sin texturas ruidosas).

---

## Prioridad 1 — Objetos Interactivos del Mundo Abierto (`MundoOoo.unity`)
*(Son los más visibles durante la exploración y las capturas, donde aparecen las cápsulas moradas, cubos y esferas).*

| # | Qué ves ahora en Unity | Cantidad en el mapa | Nombre sugerido del archivo `.blend` / `.fbx` | Medidas recomendadas (Ancho × Profundo × Alto) | Qué modelar en Blender |
|---|---|---|---|---|---|
| **1** | **Cápsula morada vertical** (`Capsule`) | **12** (3 por reino) | `SM_Grieta_Fractura` | `1.25 m × 1.25 m × 2.70 m` | **Pilar / Cristal de Grieta Corrupta:** obelisco de roca agrietada con un cristal/fisura mágica morada-magenta flotando en el centro. *(Opcional: animación loop suave de flotación/giro).* |
| **2** | **Cubo dorado achatado** (`Cube`) | **16** (4 por reino) | `SM_Cofre_Tesoro` | `1.15 m × 0.78 m × 0.80 m` | **Cofre de Tesoro estilo Ooo:** cofre cartoon abombado de madera y bordes dorados con cerradura de gema. Si separas `Base` y `Tapa` (o animas `Open`), se puede abrir al interactuar con `[E]`. |
| **3** | **Esfera pequeña flotante** (`Sphere`) | **20** (5 por reino) | `SM_Fragmento_Enchiridion` | `0.55 m × 0.20 m × 0.65 m` | **Página / Tablilla del Enchiridión:** pergamino grueso o losa antigua dorada con la espada/escudo del Enchiridión en relieve para coleccionar. |
| **4** | **Cilindro alto luminoso** (`Cylinder`) | **4** (1 por reino) | `SM_Baliza_Viaje` | `1.25 m × 1.25 m × 2.60 m` | **Baliza de Viaje Rápido:** poste/farol real o monolito viajero coronado por un cristal celeste/dorado que brilla al desbloquearse. |
| **5** | **Cilindro bajo tipo altar** (`Cylinder`) | **12** (3 por reino) | `SM_Pedestal_Reliquia` | `0.75 m × 0.75 m × 0.90 m` | **Pedestal de Reliquia:** columna corta ceremonial de piedra tallada y oro con cojín o runa superior donde reposa cada una de las 12 reliquias equipables *(opcional: modelar también mini-iconos 3D flotantes encima como la Espada de Pasto, Bajo-Hacha, Corona, etc.)*. |
| **6** | **Disco cilíndrico en el suelo** (`Cylinder`) | **20** (4 circuitos × 5 pasos) | `SM_Aro_Contrarreloj` | `2.20 m ancho × 0.35 m fondo × 2.20 m alto` *(o plataforma circular de `1.3 m`)* | **Arco / Anillo de Carrera Contrarreloj:** aro mágico dorado/celeste por el que pasa el jugador corriendo (o plataforma circular rúnica con flechas de velocidad). |
| **7** | **Prisma vertical pequeño (`Cube`) — Puzles Regionales** | **12** (3 por reino, 4 tipos) | 4 modelos pequeños:<br>• `SM_Puzle_PilarAzucar` (×3)<br>• `SM_Puzle_RunaHielo` (×3)<br>• `SM_Puzle_BraseroFuego` (×3)<br>• `SM_Puzle_CampanaAlmas` (×3) | `0.65 m × 0.65 m × 1.50 m` cada uno | **Tótems de Puzle de cada Reino:**<br>1. **Dulce:** columna de caramelo/azúcar con cristal rosa.<br>2. **Helado:** estalagmita tallada con runa celeste.<br>3. **Fuego:** brasero volcánico de hierro negro con llamas.<br>4. **Nocheosfera:** pedestal gótico con campana de almas verde/violeta. |
| **8** | **Esfera mediana de pista de misión** (`Sphere`) | **4** (1 por reino) | `SM_Hito_Pista` | `0.70 m × 0.70 m × 0.90 m` | **Marcador de Investigación (`Examinar...`):** atril pequeño, cristal lupa o rastro mágico brillante en el suelo para los objetivos de investigar pistas. |

---

## Prioridad 2 — Portones Fronterizos y Arena del Jefe Final (`SantuarioFractura.unity`)

| # | Qué ves ahora en Unity | Cantidad | Nombre sugerido | Medidas recomendadas | Qué modelar en Blender |
|---|---|---|---|---|---|
| **9** | **Arcos cuadrados con pared translúcida** (`2 Pilastras + 1 Dintel + 1 Sello de energía`) | **9** (8 accesos de puentes + 1 Portal Mayor) | `SM_Porton_Frontera` | Luz libre interior: **`12.0 m` ancho × `7.2 m` alto** (exterior `~14.2 m × 1.5 m × 8.5 m`) | **Gran Arco Fronterizo de los Reinos:** dos torres/pilares ornamentales unidos por un arco superior, dejando en el centro una malla separada llamada `Sello_Energia` (`12 m × 7.2 m`) para que el juego la apague automáticamente al romper la barrera. |
| **10** | **Columnas cuadradas oscuras con cubo rosa arriba** (`Columna de obsidiana` + `Punta luminosa`) | **12** (en `SantuarioFractura`) | `SM_Columna_Santuario` | `1.40 m × 1.40 m × 7.50 m` | **Columna de Obsidiana del Santuario:** pilar tallado facetado con vetas mágicas y un cristal puntiagudo emisivo en la cúspide. |
| **11** | **Bloque rosa inclinado central + esfera final** (`Fractura activa` / `Sello restaurado`) | **1 + 1** (en `SantuarioFractura`) | `SM_Nucleo_EcoFractura` y `SM_Sello_Restaurado` | `2.60 m × 2.60 m × 5.50 m` | **Cristal Central del Jefe Final (`Eco de la Fractura`):** gran monolito cristalino fracturado rodeado de escombros flotantes, más su versión armoniosa dorada/celeste cuando los héroes salvan Ooo. |
| **12** | **Marco rectangular de portal** (`2 Pilares + Dintel + Luz`) | **2** (Nocheosfera → Santuario y regreso) | `SM_Portal_Santuario` | `4.50 m ancho × 1.20 m fondo × 5.50 m alto` | **Portal Dimensional Antiguo:** arco circular o gótico rúnico con plano central emisivo de vórtice. |

---

## Prioridad 3 (Opcional) — Tramos Modulares de los 8 Puentes y Cruce Central

| # | Qué ves ahora en Unity | Cantidad | Nombre sugerido | Medidas recomendadas | Qué modelar en Blender |
|---|---|---|---|---|---|
| **13** | **Losas grises/coloreadas con muros bajos** (`Tablero`, `Pretil`, `Estribo pavimentado`) | **8 puentes** | `SM_Modulo_Puente_12x20m` | **`12.0 m` ancho calzada × `20.0 m` largo** (barandillas de `1.8–2.2 m` a los lados) | **Tramo Repetible de Puente Real:** calzada de piedra/ladrillo cartoon con arcos inferiores, barandillas estilizadas y postes laterales para sustituir las cajas estiradas manteniendo el `NavMesh` de `12 m` de ancho. |
| **14** | **Plataforma cuadrada central** (`Explanada central`) | **1** (centro de Ooo) | `SM_Rotonda_CruceCentral` | **`55.0 m × 55.0 m`** (altura base `1.6 m`, superficie plana caminable en `Z = 0`) | **Gran Plaza del Cruce de los Cuatro Reinos:** explanada octogonal o circular con mosaico de los 4 elementos (Dulce, Hielo, Fuego y Nocheosfera) convergiendo hacia el Portal Mayor. |
