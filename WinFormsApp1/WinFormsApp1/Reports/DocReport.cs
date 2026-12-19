using Microsoft.Extensions.Logging;
using WinFormsApp1.Reports.Builders;
using WinFormsApp1.Repositories;

namespace WinFormsApp1.Reports;

public class DocReport
{
    private readonly IFacultyRepository _facultyRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IGroupRepository _groupRepository;
    private readonly IDisciplineRepository _disciplineRepository;
    private readonly ILogger<DocReport> _logger;

    public DocReport(
        IFacultyRepository facultyRepository,
        IDepartmentRepository departmentRepository,
        IGroupRepository groupRepository,
        IDisciplineRepository disciplineRepository,
        ILogger<DocReport> logger)
    {
        _facultyRepository = facultyRepository ?? throw new ArgumentNullException(nameof(facultyRepository));
        _departmentRepository = departmentRepository ?? throw new ArgumentNullException(nameof(departmentRepository));
        _groupRepository = groupRepository ?? throw new ArgumentNullException(nameof(groupRepository));
        _disciplineRepository = disciplineRepository ?? throw new ArgumentNullException(nameof(disciplineRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }
    //создание файла
    public bool CreateDoc(string filePath, bool includeFaculties, bool includeDepartments, bool includeGroups, bool includeDisciplines)
    {
        _logger.LogInformation(
            "Формирование Word-отчета. Файл: {FilePath}, Факультеты: {Fac}, Кафедры: {Dep}, Группы: {Grp}, Дисциплины: {Dis}",
            filePath, includeFaculties, includeDepartments, includeGroups, includeDisciplines);
        try
        {
            var builder = new WordBuilder(filePath)
                .AddHeader("Документ со справочниками");

            if (includeFaculties)
                builder.AddHeader("Факультеты").AddTable([4600, 2400], GetFaculties());

            if (includeDepartments)
                builder.AddHeader("Кафедры").AddTable([2600, 2200, 2200], GetDepartments());

            if (includeGroups)
                builder.AddHeader("Группы").AddTable([2600, 2200, 2200], GetGroups());

            if (includeDisciplines)
                builder.AddHeader("Дисциплины").AddTable([2600, 2200, 2200], GetDisciplines());

            builder.Build();
            _logger.LogInformation("Word-отчет успешно сформирован: {FilePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании Word-документа");
            return false;
        }
    }
    //данные,которые попадают в таблицу
    private List<string[]> GetFaculties() =>
    [
        ["Id", "Название"],
        //select факультет превращается  в массив строк
        .. _facultyRepository.ReadFaculties().Select(x => new[] { x.Id.ToString(), x.Name })
    ];

    private List<string[]> GetDepartments() =>
    [
        ["Id", "Название", "Факультет"],
        .. _departmentRepository.ReadDepartments().Select(x => new[]
        {
            x.Id.ToString(),
            x.Name,
            x.Faculty?.Name ?? x.FacultyId.ToString()
        })
    ];

    private List<string[]> GetGroups() =>
    [
        ["Id", "Номер", "Кафедра"],
        .. _groupRepository.ReadGroups().Select(x => new[]
        {
            x.Id.ToString(),
            x.Number,
            x.Department?.Name ?? x.DepartmentId.ToString()
        })
    ];

    private List<string[]> GetDisciplines() =>
    [
        ["Id", "Наименование", "Преподаватель"],
        .. _disciplineRepository.ReadDisciplines().Select(x => new[]
        {
            x.Id.ToString(),
            x.Name,
            x.Teacher
        })
    ];
}