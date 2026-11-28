# TAREA 04 · Controlador y cámara

## Recorrido de auditoría

Abre `ReinoDulce.unity` en Unity 6000.5.6f1 y entra en Play Mode. El personaje inicial es Finn. Puedes iniciar la revisión desde cualquiera de los cuatro reinos.

- **WASD** mueve, **Mayús** corre, **Espacio** salta y **Ctrl** esquiva.
- Mueve el ratón con su botón derecho pulsado o usa las **flechas** para orbitar. La cámara tiene una distancia libre de 4,5 m y un campo visual de 65°. Se acerca ante una obstrucción y recupera la distancia de forma amortiguada.
- **1–5** cambia entre Finn, Jake, BMO, Dulce Princesa y Rey Helado. **R** vuelve al punto de aparición del personaje.
- **E** interactúa cuando se muestra el aviso de un portal. También puedes viajar cruzando el vano. El reino de destino conserva el personaje y usa su propio punto de aparición.
- El mapa de acciones incluye controles de mando con los dos sticks, pulsación del stick izquierdo para correr, botón sur para saltar, este para esquivar y oeste para interactuar.

## Integración

`PlayerMotor` aplica gravedad, movimiento y esquiva al `CharacterController`. Cada modelo usa un controlador de animación de locomoción con Avatar Generic y Root Motion desactivado. Jake, BMO y Rey Helado tienen clips de despegue, aire y aterrizaje. Finn usa `Finn_Jump`. Dulce Princesa usa una inclinación provisional durante el salto porque la exportación carece de un clip dedicado.

`ThirdPersonCamera` consulta la geometría de la capa Default e ignora los triggers. `RealmPlayer` selecciona el personaje, carga su punto de aparición y detecta el `WorldInteractable` visible más cercano en la capa `WorldInteraction`. Los portales usan la misma operación de carga al pulsar E y al cruzar el trigger.

[Resultados detallados](evidence/tarea04/results.json).
