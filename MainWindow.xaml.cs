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

namespace ProjetDigitalPhishing
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly List<Contrat> listContrat = [];
        private readonly List<Magazine> listMagazine = [];
        private readonly List<Pigiste> listPigiste = [];



        public MainWindow()
        {
            InitializeComponent();

            Pigiste unPigiste1 = new Pigiste(1, "Dupont", "Jean", "10 rue de Paris", "75001", "Paris", "jean.dupont@mail.com", "1234567890123", "CDD");
            Pigiste unPigiste2 = new Pigiste(2, "Martin", "Sophie", "25 avenue des Champs", "75008", "Paris", "sophie.martin@mail.com", "9876543210987", "CDI");
            Pigiste unPigiste3 = new Pigiste(3, "Lemoine", "Pierre", "5 place de la République", "33000", "Bordeaux", "pierre.lemoine@mail.com", "5678901234567", "Freelance");

            Magazine unMagazine1 = new Magazine(1, "01/12/2024", "05/12/2024", "10/12/2024", 5000);
            Magazine unMagazine2 = new Magazine(2, "15/12/2024", "20/12/2024", "25/12/2024", 7500);
            Magazine unMagazine3 = new Magazine(3, "10/01/2025", "15/01/2025", "20/01/2025", 10000);

            Contrat unContrat1 = new Contrat(1, "Accord signé", 1, 12345, 202301, 1000, 900.5, "15/12/2024", unPigiste1, unMagazine1);
            Contrat unContrat2 = new Contrat(2, "Accord signé", 2, 67890, 202302, 1200, 1100.75, "20/12/2024", unPigiste2, unMagazine2);
            Contrat unContrat3 = new Contrat(3, "Accord signé", 1, 23456, 202303, 1500, 1450.25, "25/12/2024", unPigiste3, unMagazine3);
            Contrat unContrat4 = new Contrat(4, "Accord signé", 1, 34567, 202304, 800, 750.6, "30/12/2024", unPigiste1, unMagazine2);
            Contrat unContrat5 = new Contrat(5, "Accord signé", 2, 45678, 202305, 950, 900.5, "05/01/2025", unPigiste2, unMagazine3);
            Contrat unContrat6 = new Contrat(6, "Accord signé", 1, 56789, 202306, 1100, 1050.45, "10/01/2025", unPigiste3, unMagazine1);


            MessageBox.Show($"Informations du contrat n°{unContrat1.Num} :\n" +
                           $"Pigiste : {unContrat1.LePigiste.Nom} {unContrat1.LePigiste.Prenom}\n" +
                           $"Magazine : {unContrat1.LeMagazine.Num}\n" +
                           $"Montant : {unContrat1.MontantN}€\n" +
                           $"Date Paiement : {unContrat1.DatePaiement}");

            DtgMagazine.ItemsSource = listMagazine;
            DtgPigiste.ItemsSource = listPigiste;
            DtgContrat.ItemsSource = listContrat;


        }



    }
}