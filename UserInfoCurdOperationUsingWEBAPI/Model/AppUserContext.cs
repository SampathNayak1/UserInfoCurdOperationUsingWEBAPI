using Microsoft.EntityFrameworkCore;


namespace UserInfoCurdOperationUsingWEBAPI.Model
{
    public class AppUserContext:DbContext
    {
     
        public AppUserContext(DbContextOptions<AppUserContext>options):base(options) { } 
        public DbSet<UserInfo> users {  get; set; } //Property
    }
}
