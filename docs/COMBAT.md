# TAREA 05 · Combate y efectos

## Recorrido de auditoría

Abre `ReinoDulce.unity` en Unity 6000.5.6f1 y entra en Play Mode. El Guardia Banana corrompido está delante del punto de llegada. Los otros reinos tienen un encuentro equivalente con Pingüino, Guardia de Fuego y Marceline.

- **Clic izquierdo** inicia el ataque básico. Pulsa de nuevo durante el primer ataque, cerca del impacto, para encadenar el remate.
- **Q** activa el especial, **F** la habilidad y **G** la definitiva. El HUD muestra los segundos restantes de recarga.
- **Ctrl** esquiva. Si recibes un impacto fuera de la esquiva, pierdes salud y se interrumpe el ataque. **R** devuelve el personaje al spawn y restaura la salud para repetir el recorrido.
- Cuando un objetivo queda debilitado, acércate y pulsa **E** para purificarlo. Su forma normal aparece en el mismo sitio.
- **1–5** cambia de personaje. El mando usa RB para el básico, LB para el especial, Y para la habilidad y RT para la definitiva.

## Implementación

Los cinco perfiles de combate configuran alcance, arco, daño, momento de impacto y cooldown. Los personajes reutilizan sus propios clips Generic. Finn, Jake, BMO y Dulce Princesa reutilizan clips entre movimientos donde el banco de origen carece de un clip exclusivo. Rey Helado tiene clips distintos para los cinco movimientos.

El cálculo se ejecuta una vez al alcanzar el momento de impacto. La consulta física comprueba distancia, dirección, obstáculos y una sola aplicación por objetivo. Las chispas URP son un efecto aparte, de hasta 0,36 s por partícula, con persistencia y tamaño acotados. El tablero de combate mantiene su posición en una esquina de la pantalla.

El motor conserva la gravedad y cede el Animator durante un ataque, una reacción o la derrota. Al recuperar el control, vuelve a evaluar el estado de locomoción. La pose provisional de salto se neutraliza cuando entra una reacción. Los objetivos de auditoría usan ataque cercano con aviso y cambian de corrompidos a debilitados y purificados. La patrulla, el reclutamiento y la autoridad multijugador quedan para sus tareas.

[Resultados observados](TEST_RESULTS.md#tarea-05--27-de-noviembre-de-2026).

[Captura del aviso de ataque](evidence/tarea05/aviso-de-ataque.jpg).
