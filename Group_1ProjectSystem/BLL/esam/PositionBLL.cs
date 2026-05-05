using Microsoft.EntityFrameworkCore;
using Group_1ProjectSystem;

namespace Group_1ProjectSystem.BLL.esam;

public class PositionBLL
{
    private readonly StarTEDContext _context;

    public PositionBLL(StarTEDContext context)
    {
        _context = context;
    }

    public List<Position> ListPositions()
    {
        return _context.Positions.AsNoTracking().OrderBy(p => p.Description).ToList();
    }

    public void SavePosition(Position item)
    {
        if (item.PositionID == 0)
        {
            _context.Positions.Add(item);
        }
        else
        {
            _context.Positions.Update(item);
        }
        _context.SaveChanges();
    }

    public void DeletePosition(int id)
    {
        var hasEmployees = _context.Employees.Any(e => e.PositionID == id);
        if (hasEmployees)
        {
            throw new Exception("This position is in use by employees and cannot be deleted.");
        }

        var existing = _context.Positions.Find(id);
        if (existing != null)
        {
            _context.Positions.Remove(existing);
            _context.SaveChanges();
        }
    }
}