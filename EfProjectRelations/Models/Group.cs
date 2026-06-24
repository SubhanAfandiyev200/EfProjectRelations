using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfProjectRelations.Models
{
    internal class Group : BaseEntity
    {
        public string Name { get; set; }
        public int? RoomId { get; set; }
        public Room Room { get; set; }
        public ICollection<StudentGroup> StudentGroups { get; set; }
    }
}
