using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using System.Collections.Generic;

namespace Framework.Services
{
    public interface ISUBJECTSService
    {
        IEnumerable<SUBJECTSModel> GetSubjects();
        IEnumerable<SUBJECTSModel> SearchSubjects(string keyword);
        void CreateSubject(SUBJECTSModel subject);
        void EditSubject(SUBJECTSModel subject);
        void RemoveSubject(int id);
    }
}