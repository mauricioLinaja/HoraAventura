# TAREA 07 · Misiones y diálogos

## Recorrido de auditoría

Entra en Play Mode desde `ReinoDulce.unity`. El diario de la derecha muestra las misiones y el saldo de Sellos de Luz. Acércate a los NPC y pulsa **E** para avanzar una línea. La última pulsación acepta la misión, confirma la conversación o entrega la recompensa, según el aviso.

- **Una luz para la plaza.** Habla con Canela, visita a Mayordomo Menta e inspecciona la baliza verde cuando se active. Vuelve con Canela y recibe dos Sellos de Luz.
- **Volver a casa.** Después de la primera entrega, habla con Gomita verde. Debilita al Guardia Banana, purifícalo y reclútalo con E. Vuelve con Gomita para recibir un sello. Si el guardia ya fue rescatado, el diario reconoce ese progreso.
- **Huellas bajo la nieve.** Después de la primera entrega, viaja al Reino Helado. Habla con Criatura de Nieve, inspecciona el rastro helado y confirma el hallazgo con Pingüino explorador. Criatura de Nieve entrega dos sellos.

## Datos de campaña

Las definiciones son ScriptableObjects con identificadores estables, categorías, prerrequisitos, objetivos ordenados, diálogos por etapa y recompensas. Las conversaciones, las marcas de exploración y el rescate aportan al mismo registro de campaña. El registro vive durante los cambios de escena y es compartido por los personajes locales. La sincronización de red se integra en la TAREA 08.

El guardado local se escribe en `Application.persistentDataPath/campaign/progress.json`. Cada cambio confirmado se escribe en un archivo temporal y reemplaza el guardado. `progress.json.bak` contiene la versión válida anterior. Si el archivo principal falla, se intenta cargar esa copia. El aviso indica si hubo recuperación. Si ambos archivos fallan o el formato pertenece a una versión futura, se conservan los archivos y el diario explica el fallo. La recompensa se deriva del registro de misiones entregadas, por lo que volver a hablar no suma sellos otra vez.

Los Sellos de Luz quedan registrados como recompensa de campaña. Las reglas sobre su uso y la integración de todas las misiones de los cuatro reinos quedan para el hito de campaña.

[Pruebas de extremo a extremo](TEST_RESULTS.md#tarea-07--27-de-noviembre-de-2026).
