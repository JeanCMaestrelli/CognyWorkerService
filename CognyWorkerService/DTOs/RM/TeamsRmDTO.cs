using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CognyWorkerService.DTOs.RM
{
    public class TeamsRmDTO
    {
        public int CODCOLIGADA { get; set; }
        public string? IDINTERNO { get; set; }
        public string? IDEXTERNO { get; set; }
        public string? TIMES { get; set; }
        public string? NOME { get; set; }
        public string? RECCREATEDBY { get; set; }
        public DateTime RECCREATEDON { get; set; }
        public string? RECMODIFIEDBY { get; set; }
        public DateTime RECMODIFIEDON { get; set; }
    }

    public class ResponseTeamsRmDTO
    {
        public int id { get; set; }
        public string? name { get; set; }
        
    }
}