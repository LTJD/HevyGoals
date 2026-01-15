using HevyGoalsApi.Data;
using HevyGoalsApi.Models;

namespace HevyGoalsApi.Controllers;

public class GoalsController : BaseController<Goal>
{
    public GoalsController(HevyGoalsDbContext dbContext) : base(dbContext)
    {
    }

    public IEnumerable<Goal> GetGoals()
    {
        return _dbContext.Goals.ToList();
    }

    public Goal? GetGoalById(GoalId id)
    {
        return _dbContext.Goals.Find(id);
    }

    public void AddGoal(Goal goal)
    {
        _dbContext.Goals.Add(goal);
        _dbContext.SaveChanges();
    }
    
    public void UpdateGoal(Goal goal)
    {
        _dbContext.Goals.Update(goal);
        _dbContext.SaveChanges();
    }
    
    public void DeleteGoal(GoalId id)
    {
        var goal = _dbContext.Goals.Find(id);
        if (goal != null)
        {
            _dbContext.Goals.Remove(goal);
            _dbContext.SaveChanges();
        }
    }
}
