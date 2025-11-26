using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace SYS_App_BL.ViewModel
{
    public class AppUsers : IdentityUser
    {
        public string Name { get; set; }
        public string Image { get; set; }
        public bool ActiveUser { get; set; }
    }
}
