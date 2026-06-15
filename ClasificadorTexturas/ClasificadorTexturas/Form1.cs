using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ClasificadorTexturas
{
    public partial class Form1 : Form
    {
        private string conexion =
            "Data Source=.;Initial Catalog=TexturasDB;Integrated Security=True;TrustServerCertificate=True";

        private Bitmap imagenOriginal;

        private double mediaR;
        private double mediaG;
        private double mediaB;
        private double intensidad;
        private double varianza;
        private double desviacion;


        public Form1()
        {
            InitializeComponent();

            pictureBoxOriginal.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxResultado.SizeMode = PictureBoxSizeMode.StretchImage;

            cmbClase.SelectedIndex = 0;

            btnCargar.Click += BtnCargar_Click;
            btnGuardarMuestra.Click += BtnGuardarMuestra_Click;
            btnClasificar.Click += BtnClasificar_Click;

            pictureBoxOriginal.MouseClick += PictureBoxOriginal_MouseClick;
        }

        //====================================================
        // CARGAR IMAGEN
        //====================================================
        private void BtnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            ofd.Filter = "Imagenes|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                imagenOriginal = new Bitmap(ofd.FileName);

                pictureBoxOriginal.Image = imagenOriginal;
            }
        }

        //====================================================
        // SELECCIONAR MUESTRA
        //====================================================
        private void PictureBoxOriginal_MouseClick(
            object sender,
            MouseEventArgs e)
        {
            if (imagenOriginal == null)
                return;

            int x =
                e.X * imagenOriginal.Width /
                pictureBoxOriginal.Width;

            int y =
                e.Y * imagenOriginal.Height /
                pictureBoxOriginal.Height;

            CalcularCaracteristicasLocal(x, y);

            lblInfo.Text =
    $"R={mediaR:F1} " +
    $"G={mediaG:F1} " +
    $"B={mediaB:F1}\n" +
    $"Int={intensidad:F1}\n" +
    $"Var={varianza:F1}\n" +
    $"Desv={desviacion:F1}";
        }

        //====================================================
        // GUARDAR MUESTRA
        //====================================================
        private void BtnGuardarMuestra_Click(
            object sender,
            EventArgs e)
        {
            if (imagenOriginal == null)
            {
                MessageBox.Show("Cargue una imagen");
                return;
            }

            using SqlConnection con =
                new SqlConnection(conexion);

            con.Open();

            string sql =
            @"INSERT INTO Texturas
            (
                Nombre,
MediaR,
MediaG,
MediaB,
Intensidad,
Varianza,
Desviacion
            )
            VALUES
            (
                @n,
                @r,
                @g,
                @b,
                @i,
                @v,
@d
            )";

            using SqlCommand cmd =
                new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@n",
                cmbClase.Text);

            cmd.Parameters.AddWithValue(
                "@r",
                mediaR);

            cmd.Parameters.AddWithValue(
                "@g",
                mediaG);

            cmd.Parameters.AddWithValue(
                "@b",
                mediaB);

            cmd.Parameters.AddWithValue(
                "@i",
                intensidad);

            cmd.Parameters.AddWithValue(
                "@v",
                varianza);
            cmd.Parameters.AddWithValue("@d", desviacion);

            cmd.ExecuteNonQuery();

            MessageBox.Show(
                "Muestra guardada correctamente");
        }

        //====================================================
        // CLASIFICAR
        //====================================================
        private void BtnClasificar_Click(
            object sender,
            EventArgs e)
        {
            if (imagenOriginal == null)
                return;

            List<Muestra> muestras =
                CargarMuestras();

            if (muestras.Count == 0)
            {
                MessageBox.Show(
                    "No existen muestras guardadas");
                return;
            }

            Bitmap salida =
                new Bitmap(
                    imagenOriginal.Width,
                    imagenOriginal.Height);

            int tamBloque = 10;

            for (int x = 0;
                 x < imagenOriginal.Width;
                 x += tamBloque)
            {
                for (int y = 0;
                     y < imagenOriginal.Height;
                     y += tamBloque)
                {
                    var datos =
                        CaracteristicasBloque(
                            imagenOriginal,
                            x,
                            y,
                            tamBloque);

                    string clase =
                        Clasificar(datos, muestras);

                    Color color;

                    switch (clase)
                    {
                        case "Cesped":
                            color = Color.LimeGreen;
                            break;

                        case "Tierra":
                            color = Color.SaddleBrown;
                            break;

                        case "Cielo":
                            color = Color.Blue;
                            break;

                        case "Asfalto":
                            color = Color.Black;
                            break;

                        default:
                            color = Color.Magenta;
                            break;
                    }

                    PintarBloque(
                        salida,
                        x,
                        y,
                        tamBloque,
                        color);
                }
            }

            pictureBoxResultado.Image = salida;
        }

        //====================================================
        // CALCULO LOCAL
        //====================================================
        private void CalcularCaracteristicasLocal(
            int cx,
            int cy)
        {
            List<int> grises = new();

            double r = 0;
            double g = 0;
            double b = 0;

            int total = 0;

            for (int x = cx - 5;
                 x <= cx + 5;
                 x++)
            {
                for (int y = cy - 5;
                     y <= cy + 5;
                     y++)
                {
                    if (x >= 0 &&
                        y >= 0 &&
                        x < imagenOriginal.Width &&
                        y < imagenOriginal.Height)
                    {
                        Color c =
                            imagenOriginal.GetPixel(x, y);

                        r += c.R;
                        g += c.G;
                        b += c.B;

                        int gris =
                            (c.R + c.G + c.B) / 3;

                        grises.Add(gris);

                        total++;
                    }
                }
            }

            mediaR = r / total;
            mediaG = g / total;
            mediaB = b / total;

            intensidad =
                (mediaR + mediaG + mediaB) / 3.0;

            double suma = 0;

            foreach (int v in grises)
            {
                suma += Math.Pow(
                    v - intensidad,
                    2);
            }

            varianza = suma / grises.Count;
            desviacion = Math.Sqrt(varianza);
        }

        //====================================================
        // CARACTERISTICAS BLOQUE
        //====================================================
        private Muestra CaracteristicasBloque(
            Bitmap img,
            int x0,
            int y0,
            int tam)
        {
            List<int> grises = new();

            double r = 0;
            double g = 0;
            double b = 0;

            int total = 0;

            for (int x = x0;
                 x < x0 + tam &&
                 x < img.Width;
                 x++)
            {
                for (int y = y0;
                     y < y0 + tam &&
                     y < img.Height;
                     y++)
                {
                    Color c =
                        img.GetPixel(x, y);

                    r += c.R;
                    g += c.G;
                    b += c.B;

                    int gris =
                        (c.R + c.G + c.B) / 3;

                    grises.Add(gris);

                    total++;
                }
            }

            double mr = r / total;
            double mg = g / total;
            double mb = b / total;

            double inten =
                (mr + mg + mb) / 3;

            double suma = 0;

            foreach (int v in grises)
            {
                suma += Math.Pow(
                    v - inten,
                    2);
            }

            double var =
                suma / grises.Count;
            double desv = Math.Sqrt(var); 
            return new Muestra
            {
                MediaR = mr,
                MediaG = mg,
                MediaB = mb,
                Intensidad = inten,
                Varianza = var,
                Desviacion = desv
            };
        }

        //====================================================
        // CLASIFICACION
        //====================================================
        private string Clasificar(
    Muestra bloque,
    List<Muestra> muestras)
        {
            var vecinos = muestras
                .Select(m => new
                {
                    Clase = m.Nombre,

                    Distancia =
                        Math.Sqrt(
                        Math.Pow(bloque.MediaR - m.MediaR, 2) +
                        Math.Pow(bloque.MediaG - m.MediaG, 2) +
                        Math.Pow(bloque.MediaB - m.MediaB, 2) +
                        Math.Pow(bloque.Intensidad - m.Intensidad, 2) +
                        Math.Pow(bloque.Varianza - m.Varianza, 2) +
                        Math.Pow(bloque.Desviacion - m.Desviacion, 2))
                })
                .OrderBy(x => x.Distancia)
                .Take(3)
                .ToList();

            return vecinos
                .GroupBy(v => v.Clase)
                .OrderByDescending(g => g.Count())
                .First()
                .Key;
        }

        //====================================================
        // CARGAR MUESTRAS
        //====================================================
        private List<Muestra> CargarMuestras()
        {
            List<Muestra> lista = new();

            using SqlConnection con =
                new SqlConnection(conexion);

            con.Open();

            string sql =
                "SELECT * FROM Texturas";

            using SqlCommand cmd =
                new SqlCommand(sql, con);

            using SqlDataReader dr =
                cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new Muestra
                {
                    Nombre =
                        dr["Nombre"].ToString(),

                    MediaR =
                        Convert.ToDouble(dr["MediaR"]),

                    MediaG =
                        Convert.ToDouble(dr["MediaG"]),

                    MediaB =
                        Convert.ToDouble(dr["MediaB"]),

                    Intensidad =
                        Convert.ToDouble(dr["Intensidad"]),

                    Varianza =
                        Convert.ToDouble(dr["Varianza"]),
                    Desviacion =
    dr["Desviacion"] == DBNull.Value
        ? 0
        : Convert.ToDouble(dr["Desviacion"])
                }
                );
            }

            return lista;
        }

        //====================================================
        // PINTAR BLOQUE
        //====================================================
        private void PintarBloque(
            Bitmap img,
            int x0,
            int y0,
            int tam,
            Color color)
        {
            for (int x = x0;
                 x < x0 + tam &&
                 x < img.Width;
                 x++)
            {
                for (int y = y0;
                     y < y0 + tam &&
                     y < img.Height;
                     y++)
                {
                    img.SetPixel(x, y, color);
                }
            }
        }

        //====================================================
        // CLASE INTERNA
        //====================================================
        private class Muestra
        {
            public string Nombre { get; set; }

            public double MediaR { get; set; }
            public double MediaG { get; set; }
            public double MediaB { get; set; }

            public double Intensidad { get; set; }

            public double Varianza { get; set; }

            public double Desviacion { get; set; }
        }
    }
}