using System.Windows;
using JimManagement.Data;
using Microsoft.EntityFrameworkCore;

namespace JimManagement;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var context = new AppDbContext();
        context.Database.EnsureCreated();
    }
}

