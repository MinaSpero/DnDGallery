using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using DnDGallery.Views;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace DnDGallery.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private Window _mainWindow;
        private Window _demonstrationWindow;

        private string _log;
        public string Log
        {
            get { return _log; } 
            set { SetProperty(ref _log, value); }
        }

        private ObservableCollection<string> _images;
        public ObservableCollection<string> Images
        {
            get { return _images; }
            set { SetProperty(ref _images, value); }
        }

        /*private ICommand _command;
        public ICommand Command
        {
            get { return _command; }
            set { SetProperty(ref _command, value); }
        }*/

        public MainWindowViewModel()
        {
            Images = new ObservableCollection<string>() { "image1", "image2", "image3"};

            _mainWindow = ((IClassicDesktopStyleApplicationLifetime)Application.Current.ApplicationLifetime).MainWindow;

            _demonstrationWindow = new DemonstrationView
            {
                DataContext = new DemonstrationViewModel()
            };
            _demonstrationWindow.Show();

            //Command = new CommunityToolkit.Mvvm.Input.RelayCommand(TestCommand);
            Log = "";
        }

        public void TestCommand()
        {
            Log += "!";
        }

        public void DemonstrationWindowFullScreen(bool state)
        {
            if (!_demonstrationWindow.IsVisible)
            {
                _demonstrationWindow = new DemonstrationView
                {
                    DataContext = new DemonstrationViewModel()
                };
                _demonstrationWindow.Show();
            }

            if (state) _demonstrationWindow.WindowState = WindowState.FullScreen;
            else _demonstrationWindow.WindowState = WindowState.Normal;
        }
    }
}
