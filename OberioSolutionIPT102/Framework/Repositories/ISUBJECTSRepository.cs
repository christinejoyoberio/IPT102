using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using System.Collections.Generic;

namespace Framework.Repositories
{
    public interface ISUBJECTSRepository
    {
        IEnumerable<SUBJECTSModel> GetAll();
        IEnumerable<SUBJECTSModel> Search(string keyword);
        void Add(SUBJECTSModel subject);
        void Update(SUBJECTSModel subject);
        void Delete(int id);
    }
}