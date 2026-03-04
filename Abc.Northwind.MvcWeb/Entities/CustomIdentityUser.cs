using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Abc.Northwind.MvcWeb.Entities
{
    public class CustomIdentityUser : IdentityUser
    {
        public string Email { get; set; }
        public string UserName { get; set; }
    }
}
