using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserCrud.Country.Dto
{
    public class CountryDto
    {   
        public int Id { get; set; }
        public string name { get; set; }

        public int studentId { get; set; }

    }
}
