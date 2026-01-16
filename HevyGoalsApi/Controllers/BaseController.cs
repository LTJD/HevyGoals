using HevyGoalsApi.Data;
using Microsoft.EntityFrameworkCore;

namespace HevyGoalsApi.Controllers;

public abstract class BaseController<T> where T : class
{
    protected readonly HevyGoalsDbContext _dbContext;
    protected readonly DbSet<T> _dbSet;

    protected BaseController(HevyGoalsDbContext dbContext)
    {
        _dbContext = dbContext;
        _dbSet = dbContext.Set<T>();
    }
}
