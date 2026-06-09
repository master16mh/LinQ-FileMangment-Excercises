using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using static PracticaLinq.LinQ;

namespace PracticaLinq
{
    public class LinQ
    {
        public class Alumno
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public int Edad { get; set; }
            public int Nota { get; set; }
        }

        public class Producto
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Categoria { get; set; }
            public decimal Precio { get; set; }
            public int Stock { get; set; }
        }

        List<Producto> productoList = new List<Producto>()
        {
            new Producto { Id = 1, Nombre = "Mouse", Categoria = "Periféricos", Precio = 15000, Stock = 10 },
            new Producto { Id = 2, Nombre = "Teclado", Categoria = "Periféricos", Precio = 25000, Stock = 5 },
            new Producto { Id = 3, Nombre = "Monitor", Categoria = "Pantallas", Precio = 120000, Stock = 2 },
            new Producto { Id = 4, Nombre = "Auriculares", Categoria = "Audio", Precio = 30000, Stock = 8 },
            new Producto { Id = 5, Nombre = "Parlantes", Categoria = "Audio", Precio = 45000, Stock = 3 },
            new Producto { Id = 6, Nombre = "Webcam", Categoria = "Periféricos", Precio = 35000, Stock = 0 },
            new Producto { Id = 7, Nombre = "Notebook", Categoria = "Computadoras", Precio = 850000, Stock = 4 },
            new Producto { Id = 8, Nombre = "Impresora", Categoria = "Oficina", Precio = 180000, Stock = 1 },
            new Producto { Id = 9, Nombre = "Disco SSD", Categoria = "Almacenamiento", Precio = 90000, Stock = 12 },
            new Producto { Id = 10, Nombre = "Memoria RAM", Categoria = "Componentes", Precio = 70000, Stock = 6 }
        };


        List<Alumno> alumnoList = new List<Alumno>()
        {
            new Alumno { Id = 1, Nombre = "LocoZur", Edad = 26, Nota = 1},
            new Alumno { Id=2, Nombre="Ana", Edad=22, Nota=5 },
            new Alumno { Id=3, Nombre="Pedro", Edad=19, Nota=9 },
            new Alumno { Id=4, Nombre="María", Edad=21, Nota=6 },
        };

      

        public LinQ()
        {
            /*Nivel 1 - Básico*/

            /*Mostrar los alumnos mayores de 20 años.ok*/
            var mayoresA20años = alumnoList.Where(p => p.Edad > 20);
            foreach (var p in mayoresA20años)
            {
                Console.WriteLine($"Mayores a 20: {p.Nombre +"," + "Edad:" + p.Edad}");
            }
            Console.WriteLine("--------------------------------------------------------------------------");

            /*Mostrar los alumnos aprobados(nota >= 6).ok*/
            var aprobados = alumnoList.Where(p => p.Nota >= 6);
            foreach (var p in aprobados)
            {
                Console.WriteLine($"Aprobados mayor o igual a 6: {p.Nombre +"," + "Nota:" + p.Nota}");
            }
            Console.WriteLine("--------------------------------------------------------------------------");

            /*Obtener solamente los nombres de los alumnos.*/
            var nombresAlumnos = alumnoList.Select(p => p.Nombre).ToList();
            foreach (var p in nombresAlumnos)
            {
                Console.WriteLine($"Nombre: {p}");
            }
            Console.WriteLine("--------------------------------------------------------------------------");

            /*Ordenar los alumnos por edad.*/
            var orderByEdad = alumnoList.OrderBy(b => b.Edad).ToList();
            foreach (var b in orderByEdad)
            {
                Console.WriteLine($"{b.Nombre} - {b.Edad}");
            }

            Console.WriteLine("--------------------------------------------------------------------------");

            /*Obtener el alumno con Id = 3.*/
            var alumnoConId3 = alumnoList.Where(c => c.Id == 3).ToList();
            foreach (var c in alumnoConId3)
            {
                Console.WriteLine($"Nombre:{c.Nombre} - Edad:{c.Edad} - Id:{c.Id}");
            }

            /*Contar cuántos alumnos aprobaron.*/
            var cantAlumnAprobados = alumnoList.Count(d => d.Nota >= 6);
            Console.WriteLine($"Cantidad de alumnos aprobados: {cantAlumnAprobados}");

            Console.WriteLine("--------------------------------------------------------------------------");

            /*Nivel 2 - Parcial típico*/
            /*Mostrar los productos con precio mayor a $50.000*/
            var prodPrecioMayorA50mil = productoList.Where(p => p.Precio>50000).ToList();
            foreach (var prec in prodPrecioMayorA50mil)
            {
                Console.WriteLine($"Productos con precio mayores a 50mil: {prec.Nombre} - {prec.Precio}");
            }

            /*Mostrar los nombres de los productos sin stock.*/
            var prodSinStock = productoList.Where(e => e.Stock == 0).ToList();
            foreach (var s in prodSinStock)
            {
                Console.WriteLine($"Productos sin stock: {s.Nombre} - {s.Stock}");
            }

            /*Ordenar por precio descendente.*/
            var precioDesc = productoList.OrderByDescending(e => e.Precio).ToList();
            foreach (var prec in precioDesc)
            {
                Console.WriteLine($"Precio de productos desendiente: {prec.Nombre} - Precio: {prec.Precio}");
            }

            /*Obtener el producto más caro.*/
            var productoMasCaro = productoList.OrderByDescending(p => p.Precio).First();
            Console.WriteLine($"Producto mas caro: {productoMasCaro.Nombre} - {productoMasCaro.Precio}"); 

            
        }
    }
}


