using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxiShop.Application.Common
{
    public class ApiWarning
    {
        public String Description { get; set; }

        public ApiWarning(string description)
        {
            Description = description;
        }
    }
}
