using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CognyWorkerService.DTOs.Skore
{
    public class SkListUserDTO
    {
        public string? continuation { get; set; }
        public Result[]? results { get; set; }

        public class Result
        {
            public int id { get; set; }
            public Metadata? metadata { get; set; }
            public string? name { get; set; }
            public string? username { get; set; }
            public string? email { get; set; }
            public bool active { get; set; }
            public string? role { get; set; }
            public Team[]? teams { get; set; }
            public Preferences? preferences { get; set; }
            public Link? link { get; set; }
            public bool is_leader { get; set; }
            public int company_id { get; set; }
            public DateTime created_at { get; set; }
        }

        public class Preferences
        {
            public string? language { get; set; }
        }

        public class Link
        {
            public string? login { get; set; }
        }

        public class Team
        {
            public int id { get; set; }
            public string? name { get; set; }
            public bool _default { get; set; }
            public int company_id { get; set; }
            public DateTime created_at { get; set; }
        }

    }

}
