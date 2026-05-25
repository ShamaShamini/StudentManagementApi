using StudentManagementApi.DTOs;

namespace StudentManagementApi.Services;

public interface IStudentService
{
    Task<PagedResultDto<StudentDto>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm, string? sortBy, bool isAscending);
    Task<StudentDto?> GetByIdAsync(string id);
    Task<StudentDto> CreateAsync(StudentCreateDto dto);
    Task<StudentDto?> UpdateAsync(string id, StudentUpdateDto dto);
    Task<bool> DeleteAsync(string id);
}