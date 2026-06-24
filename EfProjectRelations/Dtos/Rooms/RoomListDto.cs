using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfProjectRelations.Dtos.Rooms
{
    internal class RoomListDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string[] Groups { get; set; }
    }
}
