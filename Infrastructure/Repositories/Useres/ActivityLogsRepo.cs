namespace CommerceShop.Infrastructure.Repositories.Useres
{
    public class ActivityLogsRepo : GenaricRepository<ActivityLog> , IActivityLogsRepo
    {
        public ActivityLogsRepo(AppDbContext dbContext) : base(dbContext) { }
    }
}
