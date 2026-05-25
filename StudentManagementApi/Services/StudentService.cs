using StudentManagementApi.DTOs;
using StudentManagementApi.Models;
using StudentManagementApi.Repositories;

namespace StudentManagementApi.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;
    public StudentService(IStudentRepository repository) { _repository = repository; }

    public async Task<PagedResultDto<StudentDto>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm, string? sortBy, bool isAscending)
    {
        return await _repository.GetAllAsync(pageNumber, pageSize, searchTerm, sortBy, isAscending);
    }

    public async Task<StudentDto?> GetByIdAsync(string id) => await _repository.GetByIdAsync(id);

    public async Task<StudentDto> CreateAsync(StudentCreateDto dto)
    {
        var student = new Student { Id = Guid.NewGuid().ToString(), Name = dto.Name, Email = dto.Email, PhoneNumber = dto.PhoneNumber, Password = dto.Password };
        return await _repository.CreateAsync(student);
    }

    public async Task<StudentDto?> UpdateAsync(string id, StudentUpdateDto dto)
    {
        var student = new Student { Id = id, Name = dto.Name, Email = dto.Email, PhoneNumber = dto.PhoneNumber, Password = dto.Password ?? string.Empty };
        return await _repository.UpdateAsync(student);
    }

    public async Task<bool> DeleteAsync(string id) => await _repository.DeleteAsync(id);
}