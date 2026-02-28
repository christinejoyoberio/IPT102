using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Framework.Services;
using SubjectsManagement.Commands;

namespace SubjectsManagement.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private BaseViewModel _currentView;

        public BaseViewModel CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        public RelayCommand OpenHomeCommand { get; }
        public RelayCommand OpenAddSubjectCommand { get; }

        private readonly ISUBJECTSService _service;

        public MainViewModel(ISUBJECTSService service)
        {
            _service = service;

            OpenHomeCommand = new RelayCommand(_ => OpenHome());
            OpenAddSubjectCommand = new RelayCommand(_ => OpenAdd());

            OpenHome();
        }

        private void OpenHome()
            => CurrentView = new HomeSubjectsViewModel(_service, this);

        private void OpenAdd()
            => CurrentView = new AddSubjectsViewModel(_service, this);
    }
}