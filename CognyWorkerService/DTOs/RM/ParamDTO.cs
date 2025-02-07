using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CognyWorkerService.DTOs.RM
{
    public class ParamDTO
    {
        public int CODCOLIGADA { get; set; }
        public string? TOKEN { get; set; }
        public string? TOKEN_REFRESH { get; set; }
        public DateTime? DATAINICIAL { get; set; }
        public DateTime? DATAULTIMAINT { get; set; }
        public string? INTFUNCIONARIO { get; set; }
        public string? INTSECAO { get; set; }
        public string? INTFUNCAO { get; set; }
        public string? INTDEMISSAO { get; set; }
        public string? IDOCORRENCIA { get; set; }
        public string? INTOCORRENCIAS { get; set; }
        public string? RECCREATEDBY { get; set; }
        public DateTime? RECCREATEDON { get; set; }
        public string? RECMODIFIEDBY { get; set; }
        public DateTime? RECMODIFIEDON { get; set; }
        public string? APIURL { get; set; }
        public string? TOKENQULTURE { get; set; }
        public int COMPANY_ID { get; set; }
        public string? EMAIL { get; set; }
        public string? PASSWORD { get; set; }

    }
}
