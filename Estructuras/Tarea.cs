using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estructuras
{
    internal class Tarea
    {
        private int numero;
        private string titulo;
        private int ponderacion;

        public Tarea(int numero, string titulo, int ponderacion)
        {
            this.numero = numero;
            this.titulo = titulo;
            this.ponderacion = ponderacion;
        }

        public int Numero { get => numero; set => numero = value; }
        public string Titulo { get => titulo; set => titulo = value; }
        public int Ponderacion { get => ponderacion; set => ponderacion = value; }

        public override bool Equals(object obj)
        {
            return obj is Tarea tarea &&
                   numero == tarea.numero &&
                   titulo == tarea.titulo &&
                   ponderacion == tarea.ponderacion;
        }

        public override int GetHashCode()
        {
            int hashCode = 39772402;
            hashCode = hashCode * -1521134295 + numero.GetHashCode();
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(titulo);
            hashCode = hashCode * -1521134295 + ponderacion.GetHashCode();
            return hashCode;
        }

        public override string ToString()
        {
            return $"Tarea {numero}: {titulo} (Ponderación: {ponderacion})";
        }
    }
}
