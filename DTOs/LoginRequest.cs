using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PetsTudo.DTOs
{
    public class LoginRequest
    {
        [EmailAddress]
        public required string email { get; set; }
        public required string senha { get; set; }
    }
}