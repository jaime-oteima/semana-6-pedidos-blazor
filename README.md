# Registro de pedidos con Blazor

Proyecto inicial de la semana 6 de Programación III, correspondiente al 10 de
octubre de 2026.

Practicarás la captura de datos, la validación de un formulario y la creación
de un objeto a partir de una interacción en la interfaz.

## Requisitos y ejecución

Necesitas el SDK de .NET 10 y un editor compatible, como Visual Studio o
Visual Studio Code.

Desde la carpeta del proyecto, ejecuta:

```sh
dotnet restore
dotnet run
```

Abre la dirección local que aparezca en la terminal. También puedes abrir
`PedidoEventos.sln` en Visual Studio y ejecutar el proyecto.

## Qué hace la aplicación

El formulario solicita plato, bebida y cantidad. Todos los campos son
obligatorios y la cantidad debe estar entre 1 y 20. Cuando los datos son
válidos, se crea un `Pedido` y se muestra el resultado. Los datos permanecen
en memoria durante la interacción; no se guardan en una base de datos.

## Actividad: agregar el nombre del cliente

Incorpora el nombre del cliente como dato obligatorio del pedido. El nombre
debe capturarse en el formulario, validarse antes del registro, recibirse en
el constructor de `Pedido` y mostrarse en el resultado.

Revisa estos archivos para seguir el recorrido de los datos:

- `Components/Pages/Home.razor`: controles, enlace de datos y registro.
- `PedidoFormulario.cs`: datos del formulario y reglas de validación.
- `Pedido.cs`: estado del pedido y comprobaciones del constructor.

## Comprueba tu trabajo

1. Envía el formulario con el nombre vacío: debe mostrar un mensaje y conservar
   el formulario sin registrar el pedido.
2. Prueba un nombre formado solo por espacios: también debe rechazarse.
3. Deja el plato o la bebida sin completar y verifica sus mensajes.
4. Prueba una cantidad vacía, 0 y 21: deben rechazarse. Comprueba que 1 y 20
   sí se aceptan cuando los demás datos son válidos.
5. Registra un pedido válido y verifica que el resultado muestre el nombre,
   plato, bebida y cantidad ingresados.

Explica qué ocurre desde que pulsas «Registrar pedido» hasta que aparece el
resultado, y por qué un formulario inválido no debe crear un pedido.
