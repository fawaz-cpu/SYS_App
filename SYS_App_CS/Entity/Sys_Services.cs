using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYS_App_CS.Entity
{
    public class Sys_Services
    {
        public int Id { get; set; }
        [Required(ErrorMessageResourceType = typeof(Resoures.ResourceData), ErrorMessageResourceName = ("Def_MandatoryField"))]
        [MaxLength(50,ErrorMessageResourceType = typeof(Resoures.ResourceData), ErrorMessageResourceName =("Def_MaxLengthMass"))]
        public string NameAr { get; set; }
        [Required(ErrorMessageResourceType = typeof(Resoures.ResourceData), ErrorMessageResourceName = ("Def_MandatoryField"))]
        [MaxLength(50, ErrorMessageResourceType = typeof(Resoures.ResourceData), ErrorMessageResourceName = ("Def_MaxLengthMass"))]
        public string NameEn { get; set; }
        public string DescriptionEn { get; set; }
        public string DescriptionAr { get; set; }

        [Required(ErrorMessageResourceType = typeof(Resoures.ResourceData), ErrorMessageResourceName = ("Def_MandatoryField"))]
        [MaxLength(100, ErrorMessageResourceType = typeof(Resoures.ResourceData), ErrorMessageResourceName = ("Def_MaxLengthMass"))]
        public string Icon { get; set; }
        public bool IsActive { get; set; } = false;
        [Required(ErrorMessageResourceType = typeof(Resoures.ResourceData), ErrorMessageResourceName = ("Def_MandatoryField"))]
        [MaxLength(250, ErrorMessageResourceType = typeof(Resoures.ResourceData), ErrorMessageResourceName = ("Def_MaxLengthMass"))]
        public string Url { get; set; }
        [MaxLength(250, ErrorMessageResourceType = typeof(Resoures.ResourceData), ErrorMessageResourceName = ("Def_MaxLengthMass"))]
        public string MobileUrl { get; set; }

        
        public int CategoryId { get; set; }
        [ForeignKey("ServiceCategoryId")]
        public ServiceCategory Category { get; set; }
        public int RileId { get; set; }

        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }

    }
}
