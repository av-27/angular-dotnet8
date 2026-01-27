using Microsoft.EntityFrameworkCore;
using Models;

namespace DBConnection
{
    public class EmployeeContext : DbContext
    {
        public EmployeeContext(DbContextOptions option) : base(option) {}

        public DbSet<Employee> Employees { get; set; }
    }
}
