using StudentManagementApi.DTOs;
using StudentManagementApi.Models;

namespace StudentManagementApi.Repositories;

public interface IStudentRepository
{
    Task<PagedResultDto<StudentDto>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm, string? sortBy, bool isAscending);
    Task<StudentDto?> GetByIdAsync(string id);
    Task<StudentDto> CreateAsync(Student student);
    Task<StudentDto?> UpdateAsync(Student student);
    Task<bool> DeleteAsync(string id);
}