using System.ComponentModel.DataAnnotations;

namespace EmployeeLearningApi.DTOs;

public class UpdateEmployeeDto
{
    [Required]
    [StringLength(80, MinimumLength = 2)]
    public string Name { get; set; } = "";

    [Required]
    [StringLength(60, MinimumLength = 2)]
    public string Department { get; set; } = "";
}
