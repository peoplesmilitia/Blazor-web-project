//Aviral's Service Class

using System;
using System.Collections.Generic;
using System.Linq;
using Group_1ProjectSystem;


namespace Group_1ProjectSystem.BLL.aviral
{
    public class EmployeeService
    {
        //This accesses the database context
        private readonly StarTEDContext _context;
        
        // This inserts the context from the database
        public EmployeeService(StarTEDContext context)
        {
            _context = context;
        }

        // List to get employee from the database
        public List<Employee> GetEmployees()
        {
            return _context.Employees.ToList();
        }

        // This adds the employee
        public void AddEmployee(Employee newEmployee)
        {
            if (newEmployee == null)
                throw new ArgumentNullException("Employee data is missing.");

            _context.Employees.Add(newEmployee);
            _context.SaveChanges();
        }
        
        // This updates the employee
        public void UpdateEmployee(Employee employee)
        {
            _context.Employees.Update(employee);
            _context.SaveChanges();
        }


        // This Deletes the employees and also handle "related dependencies"
        public void DeleteEmployee(int employeeID)
        {
            var existing = _context.Employees.Find(employeeID);
            if (existing != null)
            {
                var relatedClubs = _context.Clubs.Where(c => c.EmployeeID == employeeID).ToList();

                if (relatedClubs.Any())
                {
                    _context.Clubs.RemoveRange(relatedClubs); 
                }

                _context.Employees.Remove(existing);

                _context.SaveChanges();
            }
        }

        // This searches for employees by first or last name for the Query page
        public List<Employee> GetEmployeesBySearch(string partialName)
        {
            return _context.Employees
                           .Where(x => x.LastName.Contains(partialName) || x.FirstName.Contains(partialName))
                           .OrderBy(x => x.LastName)
                           .ToList();
        }
    }

}
    