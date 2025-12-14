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
using System.Windows.Threading;

namespace WPFOyun
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        DispatcherTimer timer = new DispatcherTimer();
        int kalanZaman = 30;
        int tutlanSayi = 0;
        Random rand = new Random();
        public MainWindow()
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            tutlanSayi = rand.Next(1, 101);
            timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            
            kalanZaman--;
            txtSure.Text = "KALAN SÜRE :" + kalanZaman.ToString();
            
            if (kalanZaman<=0)
            {
                timer.Stop();
                tahmin.IsEnabled = false;
                ipucu.Text= "Süre bitti! Kaybettin. Sayı: " +tutlanSayi.ToString();
                string resimYolu2 = "/Images/nah.jpg";
                imgSonuc.Source = new BitmapImage(new Uri(resimYolu2, UriKind.Relative));
                imgSonuc.Visibility = Visibility.Visible;

            }
        }

        private void tahmin_Click(object sender, RoutedEventArgs e)
        {
            int girilenSayi = Convert.ToInt32(txtBox.Text);
            if (girilenSayi< tutlanSayi)
            {
                ipucu.Text = "Yukarı çık! ⬆️";
            } else if (girilenSayi> tutlanSayi)
            {
                ipucu.Text = "Aşağı in! ⬇️";
            } else
            {
                ipucu.Text = "TEBRİKLER! Bildin! 🎉";
                timer.Stop();
                string resimYolu = "/Images/tebrik.jpg";
                imgSonuc.Source= new BitmapImage( new Uri(resimYolu , UriKind.Relative) );
                imgSonuc.Visibility = Visibility.Visible;
            }
            txtBox.Clear();
            txtBox.Focus();
        }
    }
}