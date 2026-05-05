using Microsoft.EntityFrameworkCore;
using Group_1ProjectSystem;

namespace Group_1ProjectSystem.BLL.joe;

public class SchoolService
{
    private readonly StarTEDContext _context; //This accesses the Database Context

    public SchoolService(StarTEDContext context) //This constructor injects the context
    {
        _context = context;
    }

    //Get School by its ID
    public List<School> GetSchools()
    {
        return _context.Schools
                        .OrderBy(x => x.SchoolName)
                        .ToList();
    }

    //Create, Update, Delete

    //Add School
    public void AddSchool(School item)
    {
        //Check if already exists
        if (_context.Schools.Any(x => x.SchoolCode == item.SchoolCode))
            throw new Exception("School code already exists!");

        _context.Schools.Add(item);
        _context.SaveChanges();
    }

    //Update School
    public void UpdateSchool(School item)
    {
        _context.Schools.Update(item).State = EntityState.Modified;
        _context.SaveChanges();
    }

    //Delete School
    public void DeleteSchool(School item)
    {
        _context.Schools.Remove(item);
        _context.SaveChanges();
    }


    //For using a query search
    //altered this to make it so you search ID instead of searching THE ENTIRE NAME
    //added ToUpper() to the database field and the string itself (what the user typed) just to be safe
    public async Task<List<School>> GetSchoolsbyQueryAsync(string schoolSearch)
    {
        return await _context.Schools
             .Where ( s => s.SchoolCode.ToUpper().Contains(schoolSearch.ToUpper())) 
             .ToListAsync();
    }



} 

