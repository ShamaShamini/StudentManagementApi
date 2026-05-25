using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Data;
using StudentManagementApi.DTOs;
using StudentManagementApi.Models;

namespace StudentManagementApi.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;
    public StudentRepository(AppDbContext context) { _context = context; }

    public async Task<PagedResultDto<StudentDto>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm, string? sortBy, bool isAscending)
    {
        var query = _context.Students.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(s => s.Name.ToLower().Contains(searchTerm.ToLower()) || s.Email.ToLower().Contains(searchTerm.ToLower()) || s.PhoneNumber.Contains(searchTerm));
        }

        query = sortBy?.ToLower() switch
        {
            "name" => isAscending ? query.OrderBy(s => s.Name) : query.OrderByDescending(s => s.Name),
            "createddate" => isAscending ? query.OrderBy(s => s.CreatedDate) : query.OrderByDescending(s => s.CreatedDate),
            _ => query.OrderBy(s => s.CreatedDate)
        };

        var totalCount = await query.CountAsync();
        var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(s => new StudentDto { Id = s.Id, Name = s.Name, Email = s.Email, PhoneNumber = s.PhoneNumber, CreatedDate = s.CreatedDate })
            .ToListAsync();

        return new PagedResultDto<StudentDto> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
    }

    public async Task<StudentDto?> GetByIdAsync(string id)
    {
        return await _context.Students.Where(s => s.Id == id)
            .Select(s => new StudentDto { Id = s.Id, Name = s.Name, Email = s.Email, PhoneNumber = s.PhoneNumber, CreatedDate = s.CreatedDate })
            .FirstOrDefaultAsync();
    }

    public async Task<StudentDto> CreateAsync(Student student)
    {
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        return new StudentDto { Id = student.Id, Name = student.Name, Email = student.Email, PhoneNumber = student.PhoneNumber, CreatedDate = student.CreatedDate };
    }

    public async Task<StudentDto?> UpdateAsync(Student student)
    {
        _context.Students.Update(student);
        await _context.SaveChangesAsync();
        return new StudentDto { Id = student.Id, Name = student.Name, Email = student.Email, PhoneNumber = student.PhoneNumber, CreatedDate = student.CreatedDate };
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null) return false;
        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return true;
    }
}