using AccountingLab.Business.Interfaces;
using AccountingLab.Business.Services;
using AccountingLab.Data;
using AccountingLab.Data.Seeders;
using AccountingLab.Desktop.Screens;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AccountingLab.Desktop;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("سلسلة الاتصال DefaultConnection غير موجودة في appsettings.json");

            var services = new ServiceCollection();

            services.AddDbContextFactory<AccountingDbContext>(options => options.UseSqlServer(connectionString));

            services.AddTransient<IAccountService, AccountService>();
            services.AddTransient<IJournalEntryService, JournalEntryService>();
            services.AddTransient<ITrialBalanceService, TrialBalanceService>();
            services.AddTransient<IGeneralLedgerService, GeneralLedgerService>();

            services.AddTransient<frmMain>();
            services.AddTransient<frmAccounts>();
            services.AddTransient<frmJournalEntries>();
            services.AddTransient<frmTrialBalance>();
            services.AddTransient<frmGeneralLedger>();

            var provider = services.BuildServiceProvider();

            // تجهيز قاعدة البيانات قبل تشغيل الواجهة: ترحيل ثم بذر أول مرة.
            var dbFactory = provider.GetRequiredService<IDbContextFactory<AccountingDbContext>>();
            using (var db = dbFactory.CreateDbContext())
            {
                db.Database.Migrate();
                DbSeeder.SeedAsync(db).GetAwaiter().GetResult();
            }

            Application.Run(provider.GetRequiredService<frmMain>());
        }
        catch (Exception)
        {
            MessageBox.Show("تعذر تشغيل البرنامج — تحقق من إعدادات الاتصال في appsettings.json", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
