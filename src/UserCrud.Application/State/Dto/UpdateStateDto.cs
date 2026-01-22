using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserCrud.State.Dto
{
    public class UpdateStateDto
    {
        public int Id { get; set; }
        public string name { get; set; }

        public int CountryId { get; set; }
    }
}
