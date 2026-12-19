using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PdfSharp.Fonts;
using PdfSharp.Snippets.Font;
using Serilog;
using Unity;
using Unity.Lifetime;
using Unity.Microsoft.Logging;
using WinFormsApp1.Reports;
using WinFormsApp1.Repositories;
using WinFormsApp1.Repositories.Implementations;

namespace WinFormsApp1;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        // Лицензия для PDFsharp/MigraDoc (обязательно для версии 6.5+)
        PdfSharp.PdfSharpLicense.SetAgplLicense();

        // Резолвер шрифтов (решает ошибку с 'Courier New' / 'Arial')
        GlobalFontSettings.FontResolver = new FailsafeFontResolver();

        ApplicationConfiguration.Initialize();
        Application.Run(CreateContainer().Resolve<MainForm>());
    }

    private static IUnityContainer CreateContainer()
    {
        var container = new UnityContainer();
        //подключение к Unity
        container.AddExtension(new LoggingExtension(CreateLoggerFactory()));

        // Регистрируем DataContext
        container.RegisterType<DataContext>(new TransientLifetimeManager());

        // Справочники
        container.RegisterType<IFacultyRepository, FacultyRepository>(new TransientLifetimeManager());
        container.RegisterType<IDepartmentRepository, DepartmentRepository>(new TransientLifetimeManager());
        container.RegisterType<IGroupRepository, GroupRepository>(new TransientLifetimeManager());
        container.RegisterType<IDisciplineRepository, DisciplineRepository>(new TransientLifetimeManager());

        // Операции
        container.RegisterType<IStudentRepository, StudentRepository>(new TransientLifetimeManager());
        container.RegisterType<IExamRepository, ExamRepository>(new TransientLifetimeManager());
        container.RegisterType<ISessionResultRepository, SessionResultRepository>(new TransientLifetimeManager());

        // Отчёты
        container.RegisterType<DocReport>(new TransientLifetimeManager());
        container.RegisterType<TableReport>(new TransientLifetimeManager());
        container.RegisterType<ChartReport>(new TransientLifetimeManager());

        return container;
    }

    private static LoggerFactory CreateLoggerFactory()
    {
        var loggerFactory = new LoggerFactory();
        loggerFactory.AddSerilog(new LoggerConfiguration()
            .ReadFrom.Configuration(new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build())
            .CreateLogger());
        return loggerFactory;
    }
}