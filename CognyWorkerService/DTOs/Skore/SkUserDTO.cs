using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CognyWorkerService.DTOs.Skore
{
    public class SkUserDTO
    {
        public string? email { get; set; }
        public string? name { get; set; }
        public string? password { get; set; }
        public string? role { get; set; }
        public string? language { get; set; }
        public string? username { get; set; }
        public int[]? team_ids { get; set; }
        public int[]? leader_ids { get; set; }
        public Metadata? metadata { get; set; }
       
    }
    public class Metadata
    {
        public string? tribo { get; set; }
        public string? chapter { get; set; }
        public string? qr_company_id { get; set; }
        public string? qr_contract_id { get; set; }
        public string? qr_user_id { get; set; }
        public string? departamento { get; set; }
        public string? data_de_admissao { get; set; }
        public string? filial { get; set; }
        public string? cargo { get; set; }
        public string? cpf { get; set; }
    }

    public class responseCreateDTO
    {
        public string? message { get; set; }
        public string? error { get; set; }
        public int statusCode { get; set; }
    }

}
