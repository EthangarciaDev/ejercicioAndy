using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Colaaaas
{
  public partial class Form1 : Form
  {
    private Cola miCola;

    public Form1()
    {
      InitializeComponent();
      miCola = new Cola(5);
    }

    private void Form1_Load(object sender, EventArgs e)
    {

    }

    private void BtnEncolar_Click_Click(object sender, EventArgs e)
    {
      try
      {
        int elemento = int.Parse(txtElemento.Text);
        if (miCola.Enqueue(elemento))
        {
          lblResultado.Text = $"Resultado: Elemento {elemento} encolado exitosamente";
          txtElemento.Clear();
        }
        else
        {
          lblResultado.Text = "Resultado: Error - La cola está llena";
        }
        ActualizarVisualizacion();
      }
      catch (FormatException)
      {
        lblResultado.Text = "Resultado: Por favor ingrese un número válido";
      }
    }

    private void ActualizarVisualizacion()
    {
      lstCola.Items.Clear();

      if (miCola.EstaVacia())
      {
        lstCola.Items.Add("Cola vacía");
      }
      else
      {
        lstCola.Items.Add("FRENTE → FINAL");
        lstCola.Items.Add("─────────────");

        for (int i = 0; i < miCola.Tamaño(); i++)
        {
          int indice = (miCola.ObtenerFrente() + i) % miCola.ObtenerMax();
          int elemento = miCola.ObtenerElemento(indice);

          if (i == 0)
            lstCola.Items.Add($"→ [{elemento}] (frente)");
          else
            lstCola.Items.Add($"  [{elemento}]"); 
        }
      }

      // Actualizar información de estado
      lblInfo.Text = $"Elementos: {miCola.Tamaño()}\n" +
                    $"Estado: {(miCola.EstaVacia() ? "Vacía" : miCola.EstaLlena() ? "Llena" : "Con elementos")}\n" +
                    $"Primer elemento: {(miCola.EstaVacia() ? "N/A" : miCola.Peek().ToString())}";
    }

    private void BtnCrear_Click_Click(object sender, EventArgs e)
    {
      try
      {
        int tamaño = int.Parse(txtTamaño.Text);
        if (tamaño > 0)
        {
          miCola = new Cola(tamaño);
          lblResultado.Text = $"Resultado: Nueva cola creada con tamaño {tamaño}";
          ActualizarVisualizacion();
        }
        else
        {
          lblResultado.Text = "Resultado: El tamaño debe ser mayor a 0";
        }
      }
      catch (FormatException)
      {
        lblResultado.Text = "Resultado: Por favor ingrese un número válido para el tamaño";
      }
    }

    private void BtnDesencolar_Click_Click(object sender, EventArgs e)
    {
      int elemento = miCola.Dequeue();
      if (elemento != -1)
      {
        lblResultado.Text = $"Resultado: Elemento desencolado: {elemento}";
      }
      else
      {
        lblResultado.Text = "Resultado: Error - La cola está vacía";
      }
      ActualizarVisualizacion();
    }

    private void BtnPeek_Click_Click(object sender, EventArgs e)
    {
      int elemento = miCola.Peek();
      if (elemento != -1)
      {
        lblResultado.Text = $"Resultado: Primer elemento (Peek): {elemento}";
      }
      else
      {
        lblResultado.Text = "Resultado: La cola está vacía";
      }
    }

    private void lblResultado_Click(object sender, EventArgs e)
    {

    }

    private void lblInfo_Click(object sender, EventArgs e)
    {

    }

    private void label5_Click(object sender, EventArgs e)
    {

    }
  }
}
