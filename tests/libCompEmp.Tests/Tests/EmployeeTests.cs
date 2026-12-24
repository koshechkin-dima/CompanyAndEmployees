using libCompEmp;

namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    [Fact]
    public void AddEmployee_StringAndCompany_NullFactory_ReturnsNull()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        var company = new Company("Test", 1);

        // Act
        var result = repo.AddEmployee("John Doe", company);

        // Assert
        Assert.Null(result);
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void AddEmployee_StringAndCompanyId_ValidFactory_CreatesEmployee()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Test");
        var companyId = context.Companies.First().Id;

        // Act
        var result = repo.AddEmployee("John Doe", companyId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("John Doe", result.Name);
        Assert.Equal(companyId, result.CompanyId);
    }

    [Fact]
    public void AddEmployees_ListAndCompany_ReplacesEmployees()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = Assert.IsType<Company>(repo.AddCompany("Test"));
        var companyId = context.Companies.First().Id;
        repo.AddEmployee("Old Employee", companyId);
        var employees = new List<Employee>
        {
            new Employee("John", 1, companyId),
            new Employee("Jane", 2, companyId)
        };

        // Act
        var added = repo.AddEmployees(employees, company);

        // Assert
        Assert.Equal(2, added);
        Assert.Equal(2, company.Employees.Count);
        Assert.Equal(new[] { "John", "Jane" }, company.Employees.Select(e => e.Name));
    }

    [Fact]
    public void UpdateEmployee_Exists_ChangesName()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = Assert.IsType<Company>(repo.AddCompany("Test"));
        var companyId = context.Companies.First().Id;
        var original = Assert.IsType<Employee>(repo.AddEmployee("Original Name", companyId));
        var updated = new Employee(original.Name, original.Id, company);
        updated.Name = "Updated Name";

        // Act
        var result = repo.UpdateEmployee(updated, company);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated Name", result.Name);
        Assert.Equal("Updated Name", company.Employees.Single().Name);
    }

    [Fact]
    public void RemoveEmployee_RemoveExisting_EmployeeCountDecreases()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = Assert.IsType<Company>(repo.AddCompany("Test"));
        var companyId = context.Companies.First().Id;
        var employee = Assert.IsType<Employee>(repo.AddEmployee("John Doe", companyId));
        var countBefore = company.Employees.Count;

        // Act
        repo.RemoveEmployee(employee, company);

        // Assert
        Assert.Equal(countBefore - 1, company.Employees.Count);
    }

    [Fact]
    public void GetEmployees_ReturnsAllEmployees()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = Assert.IsType<Company>(repo.AddCompany("Test"));
        var companyId = context.Companies.First().Id;
        repo.AddEmployee("John", companyId);
        repo.AddEmployee("Jane", companyId);

        // Act
        var employees = repo.GetEmployees(company).ToList();

        // Assert
        Assert.Equal(2, employees.Count);
        Assert.Equal(new[] { "John", "Jane" }, employees.Select(e => e.Name));
    }

    [Fact]
    public void GetEmployee_InvalidIds_ReturnsNull()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);

        // Act
        var zero = repo.GetEmployee(0, 1);
        var negative = repo.GetEmployee(-5, -1);

        // Assert
        Assert.Null(zero);
        Assert.Null(negative);
    }

    [Fact]
    public void GetEmployee_ValidIds_ReturnsEmployee()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Test");
        var companyId = context.Companies.First().Id;
        var employee = Assert.IsType<Employee>(repo.AddEmployee("John Doe", companyId));

        // Act
        var result = repo.GetEmployee(employee.Id, companyId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(employee.Id, result.Id);
        Assert.Equal("John Doe", result.Name);
    }
}
