using EmployeeLearningApi.Models;

namespace EmployeeLearningApi.Repositories;

public interface IEmployeeRepository
{
    Task<List<Employee>> GetAllAsync();

    Task<Employee?> GetByIdAsync(int id);

    Task AddAsync(Employee employee);

    void Delete(Employee employee);

    Task SaveChangesAsync();
}