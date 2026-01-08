using System.Collections.ObjectModel;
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

namespace LudzieEdycja
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
      


        public ObservableCollection<Osoba> osoby { get; set; } = new ObservableCollection<Osoba>();
        public Osoba wybranaOsoba { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            osoby.Add(new Osoba("Jan", "Kowalski", "20.01.2001", true, 1.9));
            osoby.Add(new Osoba("Michał", "Nowak", "15.03.2000", true, 1.82));
            osoby.Add(new Osoba("Anna", "Wiśniewska", "02.07.1999", false, 1.68));
            osoby.Add(new Osoba("Katarzyna", "Kaczmarek", "11.11.2002", false, 1.65));
            osoby.Add(new Osoba("Piotr", "Zieliński", "05.05.1998", true, 1.78));
            osoby.Add(new Osoba("Paweł", "Szymański", "21.09.2001", true, 1.85));
            osoby.Add(new Osoba("Agnieszka", "Dąbrowska", "30.12.1997", false, 1.7));
            osoby.Add(new Osoba("Tomasz", "Lewandowski", "18.04.2003", true, 1.88));
            osoby.Add(new Osoba("Magdalena", "Wójcik", "09.06.2000", false, 1.66));
            osoby.Add(new Osoba("Marcin", "Kamiński", "27.08.1996", true, 1.8));
            osoby.Add(new Osoba("Natalia", "Kowalczyk", "14.02.2004", false, 1.64));
            osoby.Add(new Osoba("Łukasz", "Piotrowski", "03.10.1999", true, 1.83));
            osoby.Add(new Osoba("Karolina", "Grabowska", "22.01.2002", false, 1.69));
            osoby.Add(new Osoba("Mateusz", "Pawlak", "07.07.1998", true, 1.86));
            osoby.Add(new Osoba("Julia", "Michalska", "19.05.2001", false, 1.67));
            osoby.Add(new Osoba("Sebastian", "Król", "25.12.1997", true, 1.9));
            osoby.Add(new Osoba("Dominika", "Wieczorek", "01.09.2003", false, 1.63));
            DataContext = this;
        }

        private void dodaj_Click(object sender, RoutedEventArgs e)
        {  //tworzymy nową osobę (jej dane sa puste)
            Osoba osoba = new Osoba();
            // gdy tworzymy nowe okno to przekazujemy obiekt osoba
            OsobaWindow window = new OsobaWindow(osoba);
            //otwiera sie okno, które blokuje progam i oczekuje na
            //to aż użytkownik kliknie jakiś przycisk
            var result = window.ShowDialog();

            if (result == true) 
            {
                osoby.Add(osoba);
            }
        }
    }
}
