using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace A3._1._5_Calculadora
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            CrearBotonesDinamicos();
        }

        private void CrearBotonesDinamicos()
        {
            int numero = 1;

            for (int fila = 0; fila < 3; fila++)
            {
                for (int columna = 0; columna < 3; columna++)
                {
                    Button boton = new Button
                    {
                        Tag = numero,
                        Style = (Style)FindResource("BotonCalculadoraEstilo")
                    };

                    Viewbox vb = new Viewbox();
                    vb.Child = new TextBlock { Text = numero.ToString() };
                    boton.Content = vb;

                    Grid.SetRow(boton, fila);
                    Grid.SetColumn(boton, columna);

                    boton.Click += Button_Click;

                    GridBotones.Children.Add(boton);

                    numero++;
                }
            }

            Button boton0 = new Button
            {
                Tag = 0,
                Style = (Style)FindResource("BotonCalculadoraEstilo")
            };
            Viewbox vb0 = new Viewbox();
            vb0.Child = new TextBlock { Text = "0" };
            boton0.Content = vb0;
            Grid.SetRow(boton0, 3);
            Grid.SetColumn(boton0, 1);
            boton0.Click += Button_Click;
            GridBotones.Children.Add(boton0);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button boton)
            {
                Display.Text += boton.Tag.ToString();
            }
        }
    }
}