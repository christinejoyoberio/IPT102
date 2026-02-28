using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Services;
using SubjectsManagement.Commands;

namespace SubjectsManagement.ViewModels
{
    public class AddSubjectsViewModel : BaseViewModel
    {
        private readonly ISUBJECTSService _service;
        private readonly MainViewModel _main;

        public string? SubjectName { get; set; }
        public string? Department { get; set; }
        public int? Units { get; set; }

        public RelayCommand SaveCommand { get; }
        public RelayCommand BackCommand { get; }

        public AddSubjectsViewModel(ISUBJECTSService service, MainViewModel main)
        {
            _service = service;
            _main = main;

            SaveCommand = new RelayCommand(_ => Save());
            BackCommand = new RelayCommand(_ => _main.OpenHomeCommand.Execute(null));
        }

        private void Save()
        {
            var subject = new SUBJECTSModel
            {
                SubjectName = SubjectName,
                Department = Department,
                Units = Units
            };

            _service.CreateSubject(subject);
            _main.OpenHomeCommand.Execute(null);
        }
    }
}