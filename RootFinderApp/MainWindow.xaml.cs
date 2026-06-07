// MainWindow.xaml.cs
using MathSolverLibrary.IO;
using MathSolverLibrary.Math;
using MathSolverLibrary.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.SkiaSharp;

using OxyDataPoint = OxyPlot.DataPoint;

namespace RootFinderApp
{
    public partial class MainWindow : Window
    {
        private MathProblem currentProblem = new();
        private List<MathSolverLibrary.Models.DataPoint> gPoints = new();
        private XmlDataService xmlService = new();

        public MainWindow()
        {
            InitializeComponent();
            dataGrid.ItemsSource = gPoints;
        }

        private void LoadXml_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "XML Files|*.xml" };
            if (ofd.ShowDialog() == true)
            {
                currentProblem = xmlService.Load(ofd.FileName);
                txtPolynomial.Text = currentProblem.Polynomial;
                txtA.Text = currentProblem.A.ToString();
                txtB.Text = currentProblem.B.ToString();
                gPoints = currentProblem.Points;

                dataGrid.ItemsSource = gPoints;
                dataGrid.Items.Refresh();
            }
        }

        private void SaveXml_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "XML Files|*.xml" };
            if (sfd.ShowDialog() == true)
            {
                currentProblem = new MathProblem
                {
                    Polynomial = txtPolynomial.Text,
                    A = double.TryParse(txtA.Text, out double a) ? a : 0,
                    B = double.TryParse(txtB.Text, out double b) ? b : 0,
                    Points = gPoints
                };

                xmlService.Save(sfd.FileName, currentProblem);
                MessageBox.Show("Файл успішно збережено.");
            }
        }

        private void BtnSolve_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double a = double.Parse(txtA.Text);
                double b = double.Parse(txtB.Text);
                double[] coeffs = txtPolynomial.Text
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => double.Parse(s.Trim()))
                    .ToArray();

                var f = new Polynomial(coeffs);
                var g = new LagrangeInterpolator(gPoints);

                Func<double, double> h = x => f.Evaluate(x) - g.Evaluate(x);

                var solver = new BisectionSolver();
                RootSearchResult result = solver.FindAllRoots(h, a, b);


                switch (result.Type)
                {
                    case RootResultType.InfiniteRoots:
                        txtResult.Text = "На заданому інтервалі існує нескінченна кількість коренів.";
                        break;
                    case RootResultType.NoRoots:
                        txtResult.Text = "На заданому інтервалі коренів не знайдено.";
                        break;
                    case RootResultType.SingleRoot:
                        txtResult.Text = $"Знайдено єдиний корінь: x = {result.Roots[0]:F6}";
                        break;
                    case RootResultType.MultipleRoots:
                        txtResult.Text = $"Знайдено {result.Roots.Count} коренів:\n";
                        foreach (var root in result.Roots)
                            txtResult.Text += $"x = {root:F6}\n";
                        break;
                }

                DrawGraph(f, g, a, b, result.Roots);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void DrawGraph(Polynomial f, LagrangeInterpolator g, double a, double b, List<double> roots)
        {
            var model = new PlotModel { Title = "Графік f(x) та g(x)" };

            var fSeries = new LineSeries { Title = "f(x)", StrokeThickness = 2 };
            var gSeries = new LineSeries { Title = "g(x)", StrokeThickness = 2, LineStyle = LineStyle.Dash };

            for (double x = a; x <= b; x += 0.1)
            {
                fSeries.Points.Add(new OxyDataPoint(x, f.Evaluate(x)));
                gSeries.Points.Add(new OxyDataPoint(x, g.Evaluate(x)));
            }

            var rootSeries = new ScatterSeries
            {
                Title = "Корені",
                MarkerType = MarkerType.Circle,
                MarkerSize = 6,
                MarkerFill = OxyColors.Red
            };

            foreach (var root in roots)
            {
                rootSeries.Points.Add(new ScatterPoint(root, f.Evaluate(root)));
            }

            model.Series.Add(fSeries);
            model.Series.Add(gSeries);
            if (roots.Count > 0) model.Series.Add(rootSeries);

            plotView.Model = model;
        }
    }
}
