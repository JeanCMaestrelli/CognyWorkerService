using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CognyWorkerService.DTOs.Culture
{
    public class UserImporterDTO
    {
        public UserImporter? user_importer { get; set; }
    }
    public class UserImporter
    {
        public bool send_invite_mails { get; set; }
        public DadosUsuario[]? data { get; set; }
    }

    public class DadosUsuario
    {
        public string? name { get; set; }
        public bool active { get; set; }
        public string? email { get; set; }
        public string[]? tags { get; set; }
        public string? supervisor_email { get; set; }
        public string? supervisor_cpf { get; set; }
        public string? area { get; set; }
        public string? location { get; set; }
        public string? level { get; set; }
        public string? rg { get; set; }
        public string? cpf { get; set; }
        public string? country { get; set; }
        public string? education { get; set; }
        public string? department { get; set; }
        public string? job_title { get; set; }
        public string? nickname { get; set; }
        public string? sex { get; set; }
        public string? gender { get; set; }
        public bool remove_supervisor { get; set; }
        public object? termination_reason { get; set; }
        public object? termination_cause { get; set; }
        public string? birth_date { get; set; }
        public object? termination_date { get; set; }
        public string? admission_date { get; set; }
        public string? last_career_move_date { get; set; }
        public string? subs1ccusto { get; set; }
        public string? subs2diretoria { get; set; }
        public string? external_uid { get; set; }
    }

    public class ResponseUserImporterDTO
    {
        public User_Importer? user_importer { get; set; }
    }

    public class User_Importer
    {
        public int id { get; set; }
        public int company_id { get; set; }
        public string? state { get; set; }
        public int user_importer_data_id { get; set; }
        public DateTime created_at { get; set; }
    }
}
