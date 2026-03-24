using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace vizitk
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Datacontext context = new Datacontext();
        public MainWindow()
        {
            InitializeComponent();
            DataContext = context;
        }
        public class Udaje {
            public string Name { get; set; }
            public string Surname { get; set; }
            public int Age { get; set; }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var Udaje = new Udaje
            {
                Name = NameBox.Text,
                Surname = SurNameBox.Text,
                Age = ((int)AgeSlider.Value),
            };
            string filename = "Vizitka.json";
            string jsonString = JsonSerializer.Serialize(Udaje);
           File.WriteAllText(filename, jsonString);
            MessageBox.Show("Udaje boli zapisane ");


        }
    }
}