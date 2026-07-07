using System.ComponentModel.DataAnnotations;

namespace EmployeMangementProject.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeID { get; set; }
        [Required(ErrorMessage = "Name is Required")]
        [StringLength (50)]
        public string Name { get;set;  }
        [Required(ErrorMessage ="Email is Required ")]
        [EmailAddress(ErrorMessage =" Invalid Email format ")]
        public string Email { get;set;  }
        [Required(ErrorMessage = "Phone number is required ")]
        [Phone(ErrorMessage = "Invalid phone number")]
        public string Phone { get; set; }
        [Required]
        [Range(1000,1000000,ErrorMessage ="salary must be 1000 to 10000000")]
        public decimal Salary { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime JoiningDate { get;set; }
        public string PhotoPath { get; set; }
        // Foreign Key
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }
        // Navigation Property
        public Department Department { get; set; }
    }
}
