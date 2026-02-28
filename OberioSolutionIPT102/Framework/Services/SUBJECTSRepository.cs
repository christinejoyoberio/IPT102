using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Repositories;
using System.Collections.Generic;

namespace Framework.Services
{
    public class SUBJECTSService : ISUBJECTSService
    {
        private readonly ISUBJECTSRepository _repository;

        public SUBJECTSService(ISUBJECTSRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<SUBJECTSModel> GetSubjects()
            => _repository.GetAll();

        public IEnumerable<SUBJECTSModel> SearchSubjects(string keyword)
            => _repository.Search(keyword);

        public void CreateSubject(SUBJECTSModel subject)
        {
            if (string.IsNullOrWhiteSpace(subject.SubjectName))
                throw new System.Exception("Subject Name is required");

            _repository.Add(subject);
        }

        public void EditSubject(SUBJECTSModel subject)
            => _repository.Update(subject);

        public void RemoveSubject(int id)
            => _repository.Delete(id);
    }
}
