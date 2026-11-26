using EmployeeLearningApi.Models;
using EmployeeLearningApi.Repositories;

namespace EmployeeLearningApi.Services;

public class EmployeeService
{
    private readonly IEmployeeRepository _repository;

    public EmployeeService(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }
}