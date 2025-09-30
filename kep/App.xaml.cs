using kep.Model;
using kep.ViewModel;
using System.Configuration;
using System.Data;
using System.Windows;

namespace kep
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private KepModel _model;
        private KepViewModel _viewModel;
        private MainWindow _view;

        public App()
        {
            Startup += App_Startup;
        }

        private void App_Startup(object sender, StartupEventArgs e)
        {
            _model = new KepModel();
            _viewModel = new KepViewModel(_model);
            _view = new MainWindow();
            _view.DataContext = _viewModel;
            _view.Show();
        }
    }
}
