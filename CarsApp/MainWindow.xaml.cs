using CarsApp.Business;
using CarsApp.Business.Handlers;
using CarsApp.Business.Xml;
using Microsoft.Win32;
using System.IO;
using System.Windows;

namespace CarsApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            var ofd = new OpenFileDialog()
            {
                Filter = "XML soubory (*.xml)|*.xml"
            };

            var dialogResult = ofd.ShowDialog();

            if (!dialogResult.GetValueOrDefault())
            {
                return;
            }

            var handler = new CarDataHandler(new XmlCarDataReader());
            try
            {
                var result = handler.GetWeekendCarsFromFile(ofd.FileName);
                mainWindowDataGrid.ItemsSource = result.Rows;
                statusText.Text = $"Načteno záznamů: {result.CountOfAllRecords} | Modelů ve výsledku: {result.Rows.Count}";
            }
            catch (InvalidDataException ex)
            {                
                MessageBox.Show(this, ex.Message, "Chyba validace", MessageBoxButton.OK, MessageBoxImage.Warning);
                statusText.Text = "Chyba při validaci souboru.";
                LogError(ex);
            }
            catch (Exception ex)
            {
                statusText.Text = "Chyba při čtení souboru.";
                LogError(ex);
            }

        }

        private void LogError(Exception ex)
        {
            // Project specific logging. Now just write to console, but in a real application, you might log to a file or logging service.
            Console.WriteLine($"Error: {ex.Message}");
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}