using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.ValueObjects;
using EmployeeManagement.Infrastructure.Data;
using EmployeeManagement.Infrastructure.Repositories;
using EmployeeManagement.Services.Implementations;
using EmployeeManagement.Services.Practice;

var employeeRepository = new InMemoryEmployeeRepository();
var departmentRepository = new InMemoryDepartmentRepository();
await DataSeeder.SeedAsync(departmentRepository, employeeRepository);

var employeeService = new EmployeeService(employeeRepository);
var departmentService = new DepartmentService(departmentRepository, employeeRepository);

if (args.Contains("--demo", StringComparer.OrdinalIgnoreCase))
{
    await RunDemoAsync();
    return;
}

await RunMenuAsync();

async Task RunDemoAsync()
{
    Console.WriteLine("Week 1 C# console app: employees, collections, LINQ, and async work");
    await PrintEmployeesAsync();
    await SearchEmployeesAsync("Smith");
    await PrintDepartmentCountsAsync();
    await PrintLinqExamplesAsync();

    using var cancellation = new CancellationTokenSource(TimeSpan.FromMilliseconds(35));
    try
    {
        Console.WriteLine("Async processing (cancellation example):");
        await employeeService.ProcessEmployeesAsync(new Progress<string>(Console.WriteLine), cancellation.Token);
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("Processing cancelled.");
    }

    PrintLeetCodeExamples();
}

async Task RunMenuAsync()
{
    while (true)
    {
        Console.WriteLine("\nEmployee practice app");
        Console.WriteLine("1. List employees");
        Console.WriteLine("2. Search employees by name");
        Console.WriteLine("3. Count employees by department");
        Console.WriteLine("4. Process employees asynchronously");
        Console.WriteLine("5. Show LINQ exercises");
        Console.WriteLine("6. Show Week 1 coding exercises");
        Console.WriteLine("0. Exit");
        Console.Write("Select an option: ");

        switch (Console.ReadLine()?.Trim())
        {
            case "1": await PrintEmployeesAsync(); break;
            case "2":
                Console.Write("Name to search: ");
                await SearchEmployeesAsync(Console.ReadLine() ?? string.Empty);
                break;
            case "3": await PrintDepartmentCountsAsync(); break;
            case "4":
                var progress = new Progress<string>(message => Console.WriteLine($"  {message}"));
                var count = await employeeService.ProcessEmployeesAsync(progress);
                Console.WriteLine($"Processed {count} employees.");
                break;
            case "5": await PrintLinqExamplesAsync(); break;
            case "6": PrintLeetCodeExamples(); break;
            case "0": return;
            default: Console.WriteLine("Choose one of the listed options."); break;
        }
    }
}

async Task PrintEmployeesAsync()
{
    Console.WriteLine("\nEmployees sorted by name:");
    foreach (var employee in await employeeService.GetEmployeesAsync())
        Console.WriteLine($"- {employee.GetDisplayLabel()}, {employee.Email}, salary {employee.Compensation.BaseSalary:C0}");
}

async Task SearchEmployeesAsync(string searchText)
{
    if (string.IsNullOrWhiteSpace(searchText))
    {
        Console.WriteLine("Enter a name to search.");
        return;
    }

    var matches = await employeeService.SearchEmployeesAsync(searchText);
    Console.WriteLine($"\nSearch results for '{searchText}':");
    foreach (var employee in matches) Console.WriteLine($"- {employee.GetDisplayLabel()}");
    if (matches.Count == 0) Console.WriteLine("No matching employees.");
}

async Task PrintDepartmentCountsAsync()
{
    Console.WriteLine("\nEmployees per department:");
    foreach (var (name, count) in await departmentService.GetEmployeeCountsAsync())
        Console.WriteLine($"- {name}: {count}");
}

async Task PrintLinqExamplesAsync()
{
    var employees = await employeeService.GetEmployeesAsync();
    var departmentId = employees[0].DepartmentId;

    Console.WriteLine("\nEight LINQ exercises:");
    Console.WriteLine($"1. Filter by department: {LinqExercises.FilterByDepartment(employees, departmentId).Count} employees");
    Console.WriteLine($"2. Project labels: {string.Join("; ", LinqExercises.ProjectDisplayLabels(employees))}");
    Console.WriteLine($"3. Sort by name: {string.Join(", ", LinqExercises.SortByName(employees).Select(employee => employee.FullName))}");
    Console.WriteLine($"4. Group/count by department: {string.Join(", ", LinqExercises.CountByDepartment(employees).Select(group => $"{group.Key}: {group.Value}"))}");
    Console.WriteLine($"5. Search 'smith': {LinqExercises.SearchByName(employees, "smith").Count} match(es)");
    Console.WriteLine($"6. Distinct departments: {LinqExercises.GetDistinctDepartmentIds(employees).Count}");
    Console.WriteLine($"7. Any in selected department: {LinqExercises.HasEmployeesInDepartment(employees, departmentId)}");
    Console.WriteLine($"8. All emails use example.com: {LinqExercises.AllHaveEmailDomain(employees, "example.com")}");
}

static void PrintLeetCodeExamples()
{
    Console.WriteLine("\nWeek 1 coding exercises:");
    Console.WriteLine($"Concatenation of Array: [{string.Join(", ", LeetCodeWeek1.GetConcatenation([1, 2, 1]))}]");
    Console.WriteLine($"Number of Steps: {LeetCodeWeek1.NumberOfSteps(14)}");
    Console.WriteLine($"Contains Duplicate: {LeetCodeWeek1.ContainsDuplicate([1, 2, 3, 1])}");
    Console.WriteLine($"Maximum Stock Profit: {LeetCodeWeek1.MaxProfit([7, 1, 5, 3, 6, 4])}");
    Console.WriteLine($"Valid Anagram: {LeetCodeWeek1.IsAnagram("anagram", "nagaram")}");
}
