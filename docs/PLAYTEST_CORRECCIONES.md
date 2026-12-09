# Correcciones del playtest

- Se amplió a 4,6 m el alcance de los marcadores de inspección y se retiró su comprobación de línea de visión para que el prop decorativo permita interactuar.
- Un pedestal fuera de orden conserva el paso actual. Los contrarrelojes disponen de 60 segundos.
- Las balizas sintonizadas permiten viajar sin sello. El HUD incorpora los marcadores de misiones disponibles sin el filtro de 260 m.
- Se elevó la barra de habilidades y se ajustó el tamaño del nombre del héroe.

Pendientes de implementación y prueba integral: guía en el mundo, encadenado y orden flexible de misiones, lista y viajes desde el mapa, aparición cooperativa conjunta, barreras y ayuda rápida.

## Segunda ronda

- La campaña regional inicia el capítulo disponible al entrar. Entregar un capítulo encadena su sucesor del mismo reino. Los eventos de conversación e inspección se registran por misión y se pueden completar fuera de orden. Las entregas muestran NPC y reino.
- El HUD proyecta el objetivo con distancia y dirección al borde. V alterna los chevrones sobre el NavMesh. H muestra la ayuda breve y conserva la curación.
- M muestra la leyenda, sellos, nombres regionales y una lista paginada de misiones seleccionables. Incorpora viaje a balizas y reunión con un compañero mediante solicitudes al anfitrión.
- En Mundo Ooo se abren los pasos físicos. El portal del Santuario conserva el requisito de los cuatro sellos. El cliente recién creado intenta aparecer en el NavMesh junto al anfitrión.
- La secuencia de pedestales conserva su avance durante la escena y su aviso indica el paso pendiente.

Pendientes de auditoría general: selector de aparición por reino, elección de compañero entre varios y validación de recorridos, resoluciones y transportes.

## Indicadores y Sellos Mayores

Los NPC de misión muestran un icono dorado cuando tienen un encargo disponible, cian cuando son un objetivo pendiente y verde cuando reciben una entrega. El objetivo seguido se distingue mediante un haz vertical y un anillo pulsante. Al conseguir un sello, la pantalla muestra el reino y el total. La guía prioriza la entrega principal y después dirige al siguiente reino pendiente. Con los cuatro sellos señala el portal del Santuario, salvo que el jugador elija seguir otro encargo desde el mapa.

Verificación local en Play Mode: haz y anillo habilitados, 13 NPC relevantes y, con progreso temporal, aviso de Reino Dulce (1/4), destino Reino Helado y redirección al Santuario con 4/4.
