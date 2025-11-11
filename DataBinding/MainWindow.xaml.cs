using DataBinding.Data;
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

namespace DataBinding
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //public List<Person> People { get; set; }
        //public List<Person> People = new List<Person>
        //{
        //    new Person{Name = "Denis", Age = 30},
        //    new Person{Name = "Denis", Age = 80},
        //};
        //Person person = new Person
        //{
        //    Name = "Lana",
        //    Age = 10
        //};
        public MainWindow()
        {
            InitializeComponent();
            //DataBinding.Content = new LoginView();
            //this.DataContext = person;

            //ListBoxNames.ItemsSource = new List<string>()
            //{
            //    "Denis",
            //    "Anton"
            //};
            //ListBoxNames.ItemsSource = People;
        }
        //private void Button_Click(object sender, RoutedEventArgs e)
        //{
        //    MessageBox.Show($"{person.Name} is {person.Age}");
        //}

        //private void Button_Click(object sender, RoutedEventArgs e)
        //{
        //    var sele = ListBoxNames.SelectedItem;
        //    foreach (var item in sele)
        //    {
        //        MessageBox.Show(item.GetType().ToString());
        //    }
        //}
    }
}