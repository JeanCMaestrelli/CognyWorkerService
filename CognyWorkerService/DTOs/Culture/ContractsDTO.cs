using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CognyWorkerServiceService.DTOs.Culture
{
    public class ContractsDTO
    {
        public Contract[]? contracts { get; set; }
    }
    public class Contract
    {
        public bool active { get; set; }
        public string? admission_date { get; set; }
        public object? area { get; set; }
        public string? birth_date { get; set; }
        public int company_id { get; set; }
        public string? country { get; set; }
        public string? cpf { get; set; }
        public DateTime? created_at { get; set; }
        public string? department { get; set; }
        public string? education { get; set; }
        public string? email { get; set; }
        public int id { get; set; }
        public string? job_title { get; set; }
        public object? last_career_move_date { get; set; }
        public DateTime? last_invitation_sent_at { get; set; }
        public object? level { get; set; }
        public string? location { get; set; }
        public string? name { get; set; }
        public object? nickname { get; set; }
        public Objectives_Average_By_Cycle? objectives_average_by_cycle { get; set; }
        public string? rg { get; set; }
        public string? role { get; set; }
        public string? sex { get; set; }
        public int? supervisor_id { get; set; }
        public object? termination_date { get; set; }
        public object? termination_reason { get; set; }
        public object? salary_range { get; set; }
        public bool one_on_one_enabled { get; set; }
        public object? last_inactivated_at { get; set; }
        public object? username { get; set; }
        public User? user { get; set; }
    }

    public class Objectives_Average_By_Cycle
    {
    }

    public class User
    {
        public int id { get; set; }
        public string? name { get; set; }
        public string? email { get; set; }
        public object? profile_picture_cloudinary_id { get; set; }
        public string? preferred_language { get; set; }
        public DateTime created_at { get; set; }
        public int sign_in_count { get; set; }
    }
}
