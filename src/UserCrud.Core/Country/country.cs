using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserCrud.Country
{
    public class Countries:FullAuditedEntity<int>
    {
        public string name { get; set; }

        public int studentId { get; set; }
        
    }
}
