using PFMCA_PCVersion.Servis;
using ConsoleApplication;
using PersonalFinanceManagementConsoleApplication.Data;

class Program
{
    public static ApplicationContext DbContext() => new ApplicationContextFactory().CreateDbContext();

    static void Initialize()
    {
        new DbInit().Init(DbContext());
    }

    public static PFMCA_Service PFMCAService { get; set; } = new PFMCA_Service();


    static void Main(string[] args)
    {
        //using (ApplicationContext db = DbContext())
        //{
        //    db.Database.EnsureDeleted();
        //    db.Database.EnsureCreated();
        //}
        Initialize();
        while (true)
        {
            PFMCAService.Run();
            if (PFMCAService.IsEnd) break;
        }
    }

}