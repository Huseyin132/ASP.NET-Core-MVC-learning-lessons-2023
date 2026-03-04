using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Abc.Northwind.MvcWeb.Entities
{
    public class CustomIdentityRole : IdentityRole
    {
        public string Name { get; set; }
    }
}
