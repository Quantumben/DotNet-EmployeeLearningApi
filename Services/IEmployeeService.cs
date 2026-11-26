using EmployeeLearningApi.DTOs;

namespace EmployeeLearningApi.Services;

public interface IEmployeeService
{
    Task<IReadOnlyList<EmployeeReadDto>> GetAllAsync();
    Task<EmployeeReadDto?> GetByIdAsync(int id);
    Task<EmployeeReadDto> CreateAsync(CreateEmployeeDto dto);
    Task<EmployeeReadDto?> UpdateAsync(int id, UpdateEmployeeDto dto);
    Task<bool> DeleteAsync(int id);
}
