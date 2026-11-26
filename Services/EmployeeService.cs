using EmployeeLearningApi.DTOs;
using EmployeeLearningApi.Models;
using EmployeeLearningApi.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLearningApi.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repository;

    public EmployeeService(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<EmployeeReadDto>> GetAllAsync()
    {
        var employees = await _repository.GetAllAsync();
        return employees.ConvertAll(ToReadDto);
    }

    public async Task<EmployeeReadDto?> GetByIdAsync(int id)
    {
        var employee = await _repository.GetByIdAsync(id);
        return employee is null ? null : ToReadDto(employee);
    }

    public async Task<EmployeeReadDto> CreateAsync(CreateEmployeeDto dto)
    {
        var employee = new Employee
        {
            Name = dto.Name,
            Department = dto.Department
        };

        await _repository.AddAsync(employee);
        await _repository.SaveChangesAsync();
        return ToReadDto(employee);
    }

    public async Task<EmployeeReadDto?> UpdateAsync(int id, UpdateEmployeeDto dto)
    {
        var employee = await _repository.GetByIdAsync(id);
        if (employee is null)
        {
            return null;
        }

        employee.Name = dto.Name;
        employee.Department = dto.Department;
        return await SaveExistingEmployeeAsync() ? ToReadDto(employee) : null;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await _repository.GetByIdAsync(id);
        if (employee is null)
        {
            return false;
        }

        _repository.Delete(employee);
        return await SaveExistingEmployeeAsync();
    }

    private async Task<bool> SaveExistingEmployeeAsync()
    {
        try
        {
            await _repository.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }

    private static EmployeeReadDto ToReadDto(Employee employee)
    {
        return new EmployeeReadDto(employee.Id, employee.Name, employee.Department);
    }
}
