using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;

public class BubblePlotForm : Form
{
    private List<PointZ> pontosBolhas = new List<PointZ>();

    // Estrutura customizada para guardar X, Y e Tamanho Z
    public struct PointZ
    {
        public float X, Y, Z;
        public PointZ(float x, float y, float z) { X = x; Y = y; Z = z; }
    }

    public BubblePlotForm()
    {
        this.Text = "Gráfico de Bolhas (Bubble Plot) Aleatório";
        this.Size = new Size(800, 600);
        this.Paint += new PaintEventHandler(DesenharBolhas);
        this.DoubleBuffered = true;

        // Gerar 50 bolhas aleatórias
        Random rand = new Random();
        for (int i = 0; i < 50; i++)
        {
            // X, Y e Z entre 0 e 100
            float x = (float)(rand.NextDouble() * 100);
            float y = (float)(rand.NextDouble() * 100);
            float z = (float)(rand.NextDouble() * 100); // Tamanho da bolha
            pontosBolhas.Add(new PointZ(x, y, z));
        }
    }

    private void DesenharBolhas(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        int margem = 60;
        int larguraGrafico = 650;
        int alturaGrafico = 450;
        int baseGrafico = 500;

        // Desenhar Grade de Fundo
        Pen penGrade = new Pen(Color.FromArgb(230, 230, 230), 1);
        for (int i = 0; i <= 10; i++)
        {
            float passoX = margem + (i * (larguraGrafico / 10f));
            float passoY = baseGrafico - (i * (alturaGrafico / 10f));
            g.DrawLine(penGrade, passoX, baseGrafico, passoX, baseGrafico - alturaGrafico);
            g.DrawLine(penGrade, margem, passoY, margem + larguraGrafico, passoY);
        }

        // Desenhar as Bolhas
        float tamanhoMaximoBolha = 30f; // Tamanho máximo em pixels para o valor Z=100
        foreach (var p in pontosBolhas)
        {
            // Mapeia X e Y para pixels
            float xPixel = margem + (p.X / 100f * larguraGrafico);
            float yPixel = baseGrafico - (p.Y / 100f * alturaGrafico);

            // Calcula o tamanho da bolha proporcional a Z (raio proporcional a sqrt(Z) para área ser proporcional a Z)
            float raio = (float)Math.Sqrt(p.Z / 100f) * tamanhoMaximoBolha;
            float diametro = raio * 2;

            // Desenha a bolha preenchida (Translúcida para sobreposição)
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(100, Color.ForestGreen)))
            {
                g.FillEllipse(brush, xPixel - raio, yPixel - raio, diametro, diametro);
                g.DrawEllipse(Pens.Black, xPixel - raio, yPixel - raio, diametro, diametro); // Contorno preto
            }
        }

        // Eixos
        g.DrawLine(new Pen(Color.Black, 2), margem, baseGrafico, margem + larguraGrafico, baseGrafico); // X
        g.DrawLine(new Pen(Color.Black, 2), margem, baseGrafico, margem, baseGrafico - alturaGrafico - 10); // Y

        // Rótulos simples
        g.DrawString("Variável X", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, margem + larguraGrafico / 2, baseGrafico + 20);
        
        g.TranslateTransform(margem - 50, baseGrafico - alturaGrafico / 2); // Rotaciona para o eixo Y
        g.RotateTransform(-90);
        g.DrawString("Variável Y", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 0, 0);
        g.ResetTransform();
    }

    [STAThread]
    static void Main() { Application.Run(new BubblePlotForm()); }
}