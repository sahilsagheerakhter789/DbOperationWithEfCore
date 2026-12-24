using Microsoft.EntityFrameworkCore;

namespace DbOperationWithEfCore.Data
{
    public class AppDBContext:DbContext
    {

        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
                
        }
    }
}
