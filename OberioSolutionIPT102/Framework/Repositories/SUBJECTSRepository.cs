using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Domain.Models;
using Framework.Data;
using System.Collections.Generic;
using System.Data;

namespace Framework.Repositories
{
    public class SUBJECTSRepository : ISUBJECTSRepository
    {
        private readonly AppDbContext _context;

        public SUBJECTSRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<SUBJECTSModel> GetAll()
        {
            using var connection = _context.CreateConnection();
            return connection.Query<SUBJECTSModel>(
                "GetAllSubjects",
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<SUBJECTSModel> Search(string keyword)
        {
            using var connection = _context.CreateConnection();
            return connection.Query<SUBJECTSModel>(
                "SearchSubjects",
                new { Keyword = keyword },
                commandType: CommandType.StoredProcedure);
        }

        public void Add(SUBJECTSModel subject)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "AddSubject",
                new
                {
                    subject.SubjectName,
                    subject.Department,
                    subject.Units
                },
                commandType: CommandType.StoredProcedure);
        }

        public void Update(SUBJECTSModel subject)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "UpdateSubject",
                subject,
                commandType: CommandType.StoredProcedure);
        }

        public void Delete(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "DeleteSubject",
                new { Id = id },
                commandType: CommandType.StoredProcedure);
        }
    }
}