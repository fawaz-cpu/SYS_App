using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYS_App_CS.Entity
{
    public class ServiceCategory
    {
        public int Id { get; set; }
        [Required(ErrorMessageResourceType = typeof(Resoures.ResourceData),ErrorMessageResourceName = ("Def_MandatoryField"))]
        [MaxLength(50, ErrorMessageResourceType = typeof(Resoures.ResourceData), ErrorMessageResourceName = ("Def_MaxLengthMass"))]
        public string Name { get; set; }
        [Required(ErrorMessageResourceType = typeof(Resoures.ResourceData), ErrorMessageResourceName = ("Def_MandatoryField"))]
        [MaxLength(50, ErrorMessageResourceType = typeof(Resoures.ResourceData), ErrorMessageResourceName = ("Def_MaxLengthMass"))]
        public string NameEn { get; set; }
        public string Description { get; set; }
        public string DescriptionEn { get; set; }
        public bool IsActive { get; set; } = false;
        public int RoleId { get; set; }
        public int CreatedBy { get; set; } 
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }

    }
}
