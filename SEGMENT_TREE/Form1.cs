using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SEGMENT_TREE
{
    public partial class Form1 : Form
    {
        private SegmentTree st;
        private int[] tree;
        private HashSet<int> nodosResaltados = new HashSet<int>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConstruir_Click(object sender, EventArgs e)
        {
            try
            {
                int[] datos = textArreglo.Text.Split(',').Select(int.Parse).ToArray();

                st = new SegmentTree(datos);
                tree = st.ObtenerTree();

                panelArbol.Invalidate();

                rtbSalida.Clear();
                rtbSalida.AppendText("Árbol construido correctamente.\n");
                rtbSalida.AppendText("Cantidad de elementos: " + datos.Length);
            }
            catch
            {
                MessageBox.Show("Ingrese el arreglo correctamente.\nEjemplo:\n2,5,1,4,9,3,8,7");
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            if (st == null)
            {
                MessageBox.Show("Primero construya el árbol");
                return;
            }

            int l = (int)nudL.Value;
            int r = (int)nudR.Value;

            nodosResaltados.Clear();

            MarcarConsulta(1, 0, st.CantidadElementos() - 1, l, r);

            panelArbol.Invalidate();

            int resultado = st.Query(l, r);

            rtbSalida.AppendText(Environment.NewLine);
            rtbSalida.AppendText($"Consulta [{l},{r}] = {resultado}");
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (st == null)
            {
                MessageBox.Show("Primero construya el árbol");
                return;
            }

            int indice = (int)nudIndice.Value;
            int valor = (int)nudValor.Value;

            st.Update(indice, valor);
            tree = st.ObtenerTree();

            nodosResaltados.Clear();

            panelArbol.Invalidate();

            rtbSalida.AppendText("\n");
            rtbSalida.AppendText("Actualizado índice " + indice + " con valor " + valor);
        }

        private void DibujarNodo(Graphics g,
                         int indice,
                         int x,
                         int y,
                         int separacion)
        {
            if (indice >= tree.Length)
                return;

            if (tree[indice] == 0)
                return;

            int radio = 35;

            Brush colorNodo;

            if (nodosResaltados.Contains(indice))
                colorNodo = Brushes.LightCoral;
            else
                colorNodo = Brushes.LightSkyBlue;

            g.FillEllipse(colorNodo, x, y, radio, radio);
            g.DrawEllipse(Pens.Black, x, y, radio, radio);

            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;

            g.DrawString(tree[indice].ToString(),
                         Font,
                         Brushes.Black,
                         new RectangleF(x, y, radio, radio),
                         sf);

            int hijoIzq = indice * 2;
            int hijoDer = indice * 2 + 1;

            if (hijoIzq < tree.Length && tree[hijoIzq] != 0)
            {
                g.DrawLine(Pens.Black,
                           x + radio / 2,
                           y + radio,
                           x - separacion + radio / 2,
                           y + 80);

                DibujarNodo(g,
                            hijoIzq,
                            x - separacion,
                            y + 80,
                            separacion / 2);
            }

            if (hijoDer < tree.Length && tree[hijoDer] != 0)
            {
                g.DrawLine(Pens.Black,
                           x + radio / 2,
                           y + radio,
                           x + separacion + radio / 2,
                           y + 80);

                DibujarNodo(g,
                            hijoDer,
                            x + separacion,
                            y + 80,
                            separacion / 2);
            }
        }
        private void MarcarConsulta(int nodo, int inicio, int fin, int l, int r)
        {
            if (r < inicio || l > fin)
                return;

            nodosResaltados.Add(nodo);

            if (inicio == fin)
                return;

            int medio = (inicio + fin) / 2;

            MarcarConsulta(nodo * 2, inicio, medio, l, r);
            MarcarConsulta(nodo * 2 + 1, medio + 1, fin, l, r);
        }

        private void panelArbol_Paint(object sender, PaintEventArgs e)
        {
            if (tree == null)
                return;

            DibujarNodo(e.Graphics, 1, panelArbol.Width / 2, 30, panelArbol.Width / 4);
        }
    }
}
