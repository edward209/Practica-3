using Lab04.Entities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab04.Controlles
{
    internal class AlumnoController
    {
        private Alumno[] alumnos = new Alumno[100];
        private int cont = 0;

        public Alumno[] ListarTodo() { return alumnos; }

        public void Registrar(Alumno alumno) 
        {
            alumnos[cont] = alumno;
            cont++;
        }

        public void Eliminar(String codigo)
        {
            int posicion = Array.FindIndex(alumnos, Alumno => Alumno.Codigo == codigo);

            for (int i = 0; i < cont; i++) 
            {
                if (i >= posicion) 
                {
                    alumnos[i] = alumnos[i + 1];
                }
            }
            cont--;
        }

        private class MetodoComparacion : IComparer 
        {
            int IComparer.Compare(object x, object y) 
            {
                if (((Alumno)x).Promedio < ((Alumno)y).Promedio) return -1;
                else if (((Alumno)x).Promedio == ((Alumno)y).Promedio) return 0;
                else return 1;
            }
        }

        public Alumno[] Ordenar() 
        {
            Array.Sort(alumnos, 0, cont, new MetodoComparacion());
            return alumnos;
        }

        public Alumno[] BuscarPorCodigo(String codigo){
            return Array.FindAll(alumnos, Alumno => Alumno != null && Alumno.Codigo.Contains(codigo));


        }

    }
}
