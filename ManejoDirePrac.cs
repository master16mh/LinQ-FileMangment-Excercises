using System;
using System.Collections.Generic;
using System.Text;

namespace PracticaLinq
{
    public class ManejoDirePrac
    {
        string ruta = @"C:\Documentos\Trabajo\Informe.pdf";
    }

    
}

/*Ejercicio 1 - Crear una carpeta llamada:C:\Practica\NuevaCarpeta
 Mostrar: Carpeta creada correctamente
 
 Ejercicio 2 - Crear directorios anidados
  C:\Practica
 └── Proyectos
      └── CSharp
Utilizando un único CreateDirectory().

Ejercicio 3 - Listar directorios

Dada una ruta: var ruta = @"C:\Practica"; Mostrar todos los directorios que contiene. ej:
C:\Practica\Fotos
C:\Practica\Documentos
C:\Practica\Videos

Ejercicio 4 - Contar directorios

Mostrar cuántos directorios existen dentro de: var ruta = @"C:\Practica";

Ejercicio 5 - Directorios recursivos =ostrar todos los directorios y subdirectorios utilizando:

SearchOption.AllDirectories

Ejercicio 6 - Verificar si existe: Dada una ruta: var ruta = @"C:\Practica\Fotos";
Verificar si existe el directorio.

Si existe: El directorio existe (sino) El directorio no existe

Ejercicio 7 - Eliminar directorio: Eliminar la carpeta= C:\Practica\Eliminar, Luego mostrar:Directorio eliminado

Ejercicio 8 - Buscar carpetas por nombre: Recorrer todos los directorios de= var ruta = @"C:\Practica";Y mostrar únicamente los que contengan la palabra:Fotos

Ejercicio 9 - Listar archivos TXT : Mostrar únicamente los archivos .txt contenidos en una carpeta. Pista: Directory.EnumerateFiles(ruta, "*.txt");

Ejercicio 10 - Parcial completo

Dada una carpeta: C:\Practica 
Crear una carpeta llamada Respaldo.
Mostrar todos los subdirectorios.
Mostrar todos los archivos .txt.
Contar cuántos directorios existen.
Mostrar un mensaje final: Proceso finalizado correctamente
 */
