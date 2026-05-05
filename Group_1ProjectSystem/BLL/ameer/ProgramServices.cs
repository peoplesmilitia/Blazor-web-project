
using Microsoft.EntityFrameworkCore;
using Group_1ProjectSystem;


namespace Group_1ProjectSystem.BLL.ameer;

public class ProgramService
{
    private readonly StarTEDContext _context;

    public ProgramService(StarTEDContext context)
    {
        _context = context;
    }

    public async Task<List<Program>> GetAllProgramsAsync()
    {
        return await _context.Programs
            .Include(p => p.SchoolCodeNavigation)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task AddProgramAsync(Program program)
    {
        _context.Programs.Add(program);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateProgramAsync(Program program)
    {
        _context.Update(program);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteProgramAsync(int id)
    {
        var hasEmployees = await _context.Employees.AnyAsync(e => e.ProgramID == id);
        if (hasEmployees)
            throw new Exception("Cannot delete: Program has active employees.");

        var program = await _context.Programs.FindAsync(id);
        if (program == null) return false;

        _context.Programs.Remove(program);
        await _context.SaveChangesAsync();
        return true;
    }
}