using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SEGMENT_TREE
{
    internal class SegmentTree
    {
        private int[] arreglo;
        private int[] tree;
        private int n;

        public SegmentTree(int[] datos)
        {
            arreglo = datos;
            n = datos.Length;

            tree = new int[4 * n];

            Build(1, 0, n - 1);
        }

        
        // BUILD

        private void Build(int nodo, int inicio, int fin)
        {
            if (inicio == fin)
            {
                tree[nodo] = arreglo[inicio];
            }
            else
            {
                int medio = (inicio + fin) / 2;

                Build(2 * nodo, inicio, medio);
                Build(2 * nodo + 1, medio + 1, fin);

                tree[nodo] = tree[2 * nodo] + tree[2 * nodo + 1];
            }
        }


        // QUERY

        private int Query(int nodo, int inicio, int fin, int l, int r)
        {
            if (r < inicio || l > fin)
                return 0;

            if (l <= inicio && fin <= r)
                return tree[nodo];

            int medio = (inicio + fin) / 2;

            return Query(2 * nodo, inicio, medio, l, r)
                 + Query(2 * nodo + 1, medio + 1, fin, l, r);
        }

        public int Query(int l, int r)
        {
            return Query(1, 0, n - 1, l, r);
        }

        
        // UPDATE

        private void Update(int nodo, int inicio, int fin, int indice, int valor)
        {
            if (inicio == fin)
            {
                arreglo[indice] = valor;
                tree[nodo] = valor;
            }
            else
            {
                int medio = (inicio + fin) / 2;

                if (indice <= medio)
                    Update(2 * nodo, inicio, medio, indice, valor);
                else
                    Update(2 * nodo + 1, medio + 1, fin, indice, valor);

                tree[nodo] = tree[2 * nodo] + tree[2 * nodo + 1];
            }
        }

        public void Update(int indice, int valor)
        {
            Update(1, 0, n - 1, indice, valor);
        }
        public int[] ObtenerTree()
        {
            return tree;
        }

        public int CantidadElementos()
        {
            return n;
        }
    }
}
