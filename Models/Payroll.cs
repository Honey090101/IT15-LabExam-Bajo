using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IT15_LabExam_Bajo.Models
{
    public class Payroll
    {
        [Key]
        public int PayrollId { get; set; }

        [Required]
        [Display(Name = "Employee")]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Date is required.")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Days Worked is required.")]
        [Range(0.1, 31, ErrorMessage = "Days Worked must be between 0.1 and 31.")]
        [Display(Name = "Days Worked")]
        [Column(TypeName = "decimal(5,1)")]
        public decimal DaysWorked { get; set; }

        [Display(Name = "Gross Pay")]
        [Column(TypeName = "decimal(12,2)")]
        public decimal GrossPay { get; set; }

        [Required(ErrorMessage = "Deduction is required.")]
        [Range(0, double.MaxValue, ErrorMessage = "Deduction cannot be negative.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Deduction { get; set; }

        [Display(Name = "Net Pay")]
        [Column(TypeName = "decimal(12,2)")]
        public decimal NetPay { get; set; }

        // Navigation property
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
    }
}
