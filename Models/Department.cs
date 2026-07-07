using System.ComponentModel.DataAnnotations;

namespace EmployeMangementProject.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set;  }
        [Required(ErrorMessage ="Department name is required ")]
        [StringLength (100)]
        public string DepartmentName { get; set; }
        [Required(ErrorMessage ="Location is Required ")]
        [StringLength (100)]
        public string Location {  get; set; }
        // Navigation Property (One Department has many Employees)
        public ICollection<Employee> Employees { get; set; }
        
   

    }
}
