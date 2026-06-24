using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfProjectRelations.Models
{
    internal class Student : BaseEntity
    {
        public string FullName { get; set; }
        public ICollection<StudentGroup> StudentGroups { get; set; }
    }
}
