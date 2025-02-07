using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CognyWorkerService.DTOs.Skore
{
    public class SkTokenDTO
    {
        public string? token { get; set; }
        public string? token_refresh { get; set; }
        public int company_id { get; set; }
    }
}
