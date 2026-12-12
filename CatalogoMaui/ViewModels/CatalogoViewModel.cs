using CatalogoMaui.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CatalogoMaui.ViewModels
{
    public class CatalogoViewModel
    {
        // Cada objeto de esta lista se convertirá en una tarjeta.
        public List<Producto> Productos { get; } = new()
{
new Producto
{
Nombre = "Mochila urbana",
Descripcion = "Con espacio para laptop y cuadernos.",
Precio = 499.00m,
Foto = "mochila.png",
Detalle = "Mochila de uso diario con bolsillo frontal.",
},
new Producto
{
Nombre = "Libreta A5",
Descripcion = "80 hojas rayadas con pasta dura.",
Precio = 89.50m,
Foto = "cuaderno.png",
Detalle = "Libreta de tamaño A5 con hojas rayadas y pasta dura para proteger el contenido.",
},
new Producto
{
Nombre = "Termo de acero",
Descripcion = "Botella reutilizable de 500 ml.",
Precio = 219.00m,
Foto = "termo.png",
Detalle = "Termo de acero inoxidable con tapa a prueba de fugas y capacidad de 500 ml.",
}
};
    }
}
