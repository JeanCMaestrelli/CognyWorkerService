using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CognyWorkerService.DTOs.Skore
{
    public class CreateTeamDTO
    {
        public string? name { get; set; }
        public int[]? user_ids { get; set; }
        public int[]? space_ids { get; set; }
    }

    public class UpdateTeamDTO
    {
        public string? name { get; set; }
        public int[]? space_ids { get; set; }
    }

    public class CreateTeamResponseDTO
    {
        public int id { get; set; }
        public string? name { get; set; }
    }


    public class GetTeamResponseDTO
    {
        public Item[]? items { get; set; }
        public int total { get; set; }
    }

    public class Item
    {
        public int id { get; set; }
        public string? name { get; set; }
        public bool _default { get; set; }
        public long createdAt { get; set; }
        public long updatedAt { get; set; }
        public int usersCount { get; set; }
        public int spacesCount { get; set; }
        public int total { get; set; }
        public object[]? userIds { get; set; }
        public object[]? spaceIds { get; set; }
        public int companyId { get; set; }
    }


}
