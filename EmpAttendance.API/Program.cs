using EmpAttendance.Domain.Entities;
using EmpAttendance.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));



builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
// Заполнение данными

var departments = new List<Department>
{
    new Department
    {
        Title = "Администрация",
        CreateBy = "Seeder",
        CreateAt = DateTime.Now,
        Notes = "Main department"
    },
    new Department
    {
        Title = "HR",
        CreateBy = "Seeder",
        CreateAt = DateTime.Now,
        Notes = "Human Resources"
    },
    new Department
    {
        Title = "IT",
        CreateBy = "Seeder",
        CreateAt = DateTime.Now,
        Notes = "Tech team"
    },
    new Department
    {
        Title = "Финансовый отдел",
        CreateBy = "Seeder",
        CreateAt = DateTime.Now,
        Notes = "Accounting and budgeting"
    },
    new Department
    {
        Title = "Поддержка",
        CreateBy = "Seeder",
        CreateAt = DateTime.Now,
        Notes = "Sub-department of IT"
    }
};

// Иерархическая связь (IT Support подчиняется IT)
var links = new List<DepartmentLink>
{
    new DepartmentLink
    {
        Department = departments[4],       // IT Support
        SuperiorDepartment = departments[2] // IT
    }
};

var positions = new List<Position>
{
    new Position { Title = "Менеджер", RateHour = 25.0m, CreateBy = "Seeder", CreateAt = DateTime.Now, Notes = "" },
    new Position { Title = "HR специалист", RateHour = 18.5m, CreateBy = "Seeder", CreateAt = DateTime.Now, Notes = "" },
    new Position { Title = "IT инженер", RateHour = 22.0m, CreateBy = "Seeder", CreateAt = DateTime.Now, Notes = "" },
    new Position { Title = "Бухгалтер", RateHour = 20.0m, CreateBy = "Seeder", CreateAt = DateTime.Now, Notes = "" },
    new Position { Title = "Сотрудник поддержки", RateHour = 16.0m, CreateBy = "Seeder", CreateAt = DateTime.Now, Notes = "" },
    new Position { Title = "Ресепшен", RateHour = 15.0m, CreateBy = "Seeder", CreateAt = DateTime.Now, Notes = "" },
    new Position { Title = "Дата аналитик", RateHour = 23.0m, CreateBy = "Seeder", CreateAt = DateTime.Now, Notes = "" },
};

var types = new List<TypeAttendance>
{
    new TypeAttendance { Title = "Рабочий день", Code = "Р", Flag = true, CreateBy = "Seeder", CreateAt = DateTime.Now, Notes = "" },
    new TypeAttendance { Title = "Выходной", Code = "В", Flag = false, CreateBy = "Seeder", CreateAt = DateTime.Now, Notes = "" },
    new TypeAttendance { Title = "Болезнь", Code = "Б", Flag = true, CreateBy = "Seeder", CreateAt = DateTime.Now, Notes = "" },
    new TypeAttendance { Title = "Отпуск", Code = "О", Flag = true, CreateBy = "Seeder", CreateAt = DateTime.Now, Notes = "" },
    new TypeAttendance { Title = "Прогул", Code = "П", Flag = false, CreateBy = "Seeder", CreateAt = DateTime.Now, Notes = "" },
    new TypeAttendance { Title = "Праздник", Code = "ПР", Flag = true, CreateBy = "Seeder", CreateAt = DateTime.Now, Notes = "" },
};




static void SeedJuneAttendances(AppDbContext db)
{
    var rnd = new Random();

    /* --- справочники --- */
    var typeWork = db.TypeAttendances.First(t => t.Code == "Р");
    var typeWeekend = db.TypeAttendances.First(t => t.Code == "В");
    var typeHoliday = db.TypeAttendances.First(t => t.Code == "ПР");
    var typeAbsent = db.TypeAttendances.First(t => t.Code == "П");
    var typeVacation = db.TypeAttendances.First(t => t.Code == "О");
    var typeDisease = db.TypeAttendances.First(t => t.Code == "Б");

    var workers = db.Workers.ToList();
    var month = new DateTime(2025, 6, 1);
    var daysInMonth = DateTime.DaysInMonth(month.Year, month.Month);   // =30

    /* --- выбираем 2 работников для отпуска (из разных департаментов) --- */
    var workerVacation1 = workers[rnd.Next(workers.Count)];
    var workerVacation2 = workers.First(w => w.DepartmentId != workerVacation1.DepartmentId);

    // отпуск с 10-го по 23-е июня (14 дней)
    var vacationRange = Enumerable.Range(10, 14).Select(d => new DateTime(2025, 6, d)).ToHashSet();

    // каждому работнику сгенерируем 4–5 случайных прогулов
    var absentDict = workers.ToDictionary(w => w.Id, w =>
    {
        var absentDays = new HashSet<int>();
        while (absentDays.Count < rnd.Next(4, 6))
        {
            int day = rnd.Next(1, daysInMonth + 1);
            var date = new DateTime(2025, 6, day);
            if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || vacationRange.Contains(date))
                continue;
            absentDays.Add(day);
        }
        return absentDays;
    });

    // пары сотрудников с болезнью 1-3 дня подряд, начиная не в выходной
    var sicknessDict = new Dictionary<int, HashSet<int>>();
    foreach (var sickWorker in workers.OrderBy(_ => rnd.Next()).Take(3))
    {
        int start = rnd.Next(2, 25);
        var set = new HashSet<int> { start, start + 1, start + 2 };
        sicknessDict[sickWorker.Id] = set;
    }

    /* --- формируем записи --- */
    var attendances = new List<Attendance>();

    foreach (var worker in workers)
    {
        for (int d = 1; d <= daysInMonth; d++)
        {
            var date = new DateTime(2025, 6, d);

            TypeAttendance type;
            double hours = 0;

            if (vacationRange.Contains(date) && (worker.Id == workerVacation1.Id || worker.Id == workerVacation2.Id))
            {
                type = typeVacation;
            }
            else if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            {
                type = typeWeekend;
            }
            else if (d == 1)   // праздник 1 июня
            {
                type = typeHoliday;
            }
            else if (absentDict[worker.Id].Contains(d))
            {
                type = typeAbsent;
            }
            else if (sicknessDict.TryGetValue(worker.Id, out var sickSet) && sickSet.Contains(d))
            {
                type = typeDisease;
            }
            else
            {
                type = typeWork;
                hours = 8; // обычный рабочий день
            }

            attendances.Add(new Attendance
            {
                WorkerId = worker.Id,
                DateWork = date,
                HourWork = hours,
                TypeAttendanceId = type.Id,
                CreateBy = "Seeder",
                CreateAt = DateTime.Now,
                Notes = type.Title
            });
        }
    }

    db.Attendances.AddRange(attendances);
    db.SaveChanges();
}

// Добавление данных с помощью генератора
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!db.Departments.Any())
    {
        db.Departments.AddRange(departments);
        db.SaveChanges();
        db.DepartmentLinks.AddRange(links);
        db.SaveChanges();

    }
    else
    {
        departments = db.Departments.ToList();
    }

    if (!db.Positions.Any())
    {
        db.Positions.AddRange(positions);
        db.SaveChanges();
    }
    else
    {
        positions = db.Positions.ToList();
    }
    if (!db.TypeAttendances.Any())
    {
        db.TypeAttendances.AddRange(types);
        db.SaveChanges();
    }
    else {
        types = db.TypeAttendances.ToList();
    }

    var workers = new List<Worker>
{
    new Worker
    {
        Name = "Иван Петров",
        Address = "ул. Центральная, 1",
        PositionId = positions[0].Id,
        DepartmentId = departments[0].Id, // Администрация
        EmploymentDate = new DateTime(2021, 5, 10),
        CreateBy = "Seeder",
        CreateAt = DateTime.Now,
        Notes = ""
    },
    new Worker
    {
        Name = "Елена Смирнова",
        Address = "ул. Заречная, 7",
        PositionId = positions[1].Id,
        DepartmentId = departments[1].Id, // Отдел кадров
        EmploymentDate = new DateTime(2022, 3, 15),
        CreateBy = "Seeder",
        CreateAt = DateTime.Now,
        Notes = ""
    },
    new Worker
    {
        Name = "Дмитрий Иванов",
        Address = "ул. Ленина, 23",
        PositionId = positions[2].Id,
        DepartmentId = departments[2].Id, // ИТ-отдел
        EmploymentDate = new DateTime(2020, 11, 3),
        CreateBy = "Seeder",
        CreateAt = DateTime.Now,
        Notes = ""
    },
    new Worker
    {
        Name = "Мария Кузнецова",
        Address = "ул. Молодежная, 5",
        PositionId = positions[3].Id,
        DepartmentId = departments[2].Id, // ИТ-отдел
        EmploymentDate = new DateTime(2019, 8, 18),
        CreateBy = "Seeder",
        CreateAt = DateTime.Now,
        Notes = ""
    },
    new Worker
    {
        Name = "Сергей Васильев",
        Address = "ул. Гагарина, 12",
        PositionId = positions[4].Id,
        DepartmentId = departments[4].Id, // Подотдел ИТ-поддержки
        EmploymentDate = new DateTime(2023, 1, 9),
        CreateBy = "Seeder",
        CreateAt = DateTime.Now,
        Notes = ""
    },
    new Worker
    {
        Name = "Анна Николаева",
        Address = "ул. Трудовая, 3",
        PositionId = positions[5].Id,
        DepartmentId = departments[3].Id, // Финансовый отдел
        EmploymentDate = new DateTime(2020, 2, 22),
        CreateBy = "Seeder",
        CreateAt = DateTime.Now,
        Notes = ""
    },
    new Worker
    {
        Name = "Павел Соколов",
        Address = "ул. Пролетарская, 15",
        PositionId = positions[6].Id,
        DepartmentId = departments[3].Id, // Финансовый отдел
        EmploymentDate = new DateTime(2021, 9, 30),
        CreateBy = "Seeder",
        CreateAt = DateTime.Now,
        Notes = ""
    }
};

    workers.AddRange(new[]
    {
    new Worker
    {
        Name = "Алексей Ковалёв",
        Address = "ул. Солнечная, 2",
        PositionId = positions[2].Id,      // IT Engineer
        DepartmentId = departments[2].Id,  // IT отдел
        EmploymentDate = new DateTime(2023, 4, 12),
        CreateBy = "Seeder",
        CreateAt = DateTime.Now,
        Notes = ""
    },
    new Worker
    {
        Name = "Ирина Фёдорова",
        Address = "ул. Парковая, 14",
        PositionId = positions[4].Id,      // Support Technician
        DepartmentId = departments[2].Id,
        EmploymentDate = new DateTime(2022, 6, 1),
        CreateBy = "Seeder",
        CreateAt = DateTime.Now,
        Notes = ""
    },
    new Worker
    {
        Name = "Николай Орлов",
        Address = "ул. Октябрьская, 9",
        PositionId = positions[2].Id,
        DepartmentId = departments[2].Id,
        EmploymentDate = new DateTime(2021, 12, 20),
        CreateBy = "Seeder",
        CreateAt = DateTime.Now,
        Notes = ""
    },
    new Worker
    {
        Name = "Ольга Васильева",
        Address = "ул. Берёзовая, 6",
        PositionId = positions[6].Id,      // Data Analyst
        DepartmentId = departments[2].Id,
        EmploymentDate = new DateTime(2020, 9, 5),
        CreateBy = "Seeder",
        CreateAt = DateTime.Now,
        Notes = ""
    },
    new Worker
    {
        Name = "Кирилл Смирнов",
        Address = "ул. Горького, 27",
        PositionId = positions[4].Id,
        DepartmentId = departments[2].Id,
        EmploymentDate = new DateTime(2023, 2, 17),
        CreateBy = "Seeder",
        CreateAt = DateTime.Now,
        Notes = ""
    },
    new Worker
    {
        Name = "Татьяна Чернова",
        Address = "ул. Цветочная, 11",
        PositionId = positions[2].Id,
        DepartmentId = departments[2].Id,
        EmploymentDate = new DateTime(2022, 11, 8),
        CreateBy = "Seeder",
        CreateAt = DateTime.Now,
        Notes = ""
    }
});



    if (!db.Workers.Any())
    {
        db.Workers.AddRange(workers);
        db.SaveChanges();
    }
    if (!db.Attendances.Any())
        SeedJuneAttendances(db);
}




// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();




app.Run();


