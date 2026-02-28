using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Services;
using SubjectsManagement.Commands;
using System.Collections.ObjectModel;

namespace SubjectsManagement.ViewModels
{
    public class HomeSubjectsViewModel : BaseViewModel
    {
        private readonly ISUBJECTSService _service;
        private readonly MainViewModel _main;

        public ObservableCollection<SUBJECTSModel> Subjects { get; set; }
        public SUBJECTSModel? SelectedSubject { get; set; }
        public string? SearchText { get; set; }

        public RelayCommand SearchCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand UpdateCommand { get; }
        public RelayCommand OpenAddSubjectCommand { get; }

        public HomeSubjectsViewModel(ISUBJECTSService service, MainViewModel main)
        {
            _service = service;
            _main = main;

            Subjects = new ObservableCollection<SUBJECTSModel>(_service.GetSubjects());

            SearchCommand = new RelayCommand(_ => Search());
            DeleteCommand = new RelayCommand(_ => Delete());
            UpdateCommand = new RelayCommand(_ => Update());
            OpenAddSubjectCommand = new RelayCommand(_ => _main.OpenAddSubjectCommand.Execute(null));
        }

        private void Search()
        {
            var result = _service.SearchSubjects(SearchText);
            Subjects.Clear();
            foreach (var item in result)
                Subjects.Add(item);
        }

        private void Delete()
        {
            if (SelectedSubject == null) return;
            _service.RemoveSubject(SelectedSubject.Id.Value);
            Subjects.Remove(SelectedSubject);
        }

        private void Update()
        {
            if (SelectedSubject == null) return;
            _service.EditSubject(SelectedSubject);
        }
    }
}