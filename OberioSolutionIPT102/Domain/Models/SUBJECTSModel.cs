using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Domain.Models
{
    public class SUBJECTSModel
    {
        public int? Id { get; set; }
        public string? SubjectName { get; set; }
        public string? Department { get; set; }
        public int? Units { get; set; }
    }
}