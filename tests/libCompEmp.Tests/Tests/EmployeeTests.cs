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
        Assert.Equal("John Doe", Assert.Single(context.Companies.Single(c => c.Id == companyId).Employees).Name);
    }

    [Fact]
    public void AddEmployees_ListAndCompany_ReplacesEmployees()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Test");
        var company = context.Companies.Single(c => c.Name == "Test");
        var companyId = company.Id;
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
        repo.AddCompany("Test");
        repo.AddCompany("Other Company");
        var company = context.Companies.Single(c => c.Name == "Test");
        var otherCompany = context.Companies.Single(c => c.Name == "Other Company");
        repo.AddEmployee("First", company.Id);
        repo.AddEmployee("Original Name", company.Id);
        repo.AddEmployee("Last", company.Id);
        repo.AddEmployee("Other Employee", otherCompany.Id);
        var firstId = company.Employees.Single(e => e.Name == "First").Id;
        var targetId = company.Employees.Single(e => e.Name == "Original Name").Id;
        var lastId = company.Employees.Single(e => e.Name == "Last").Id;
        var updated = new Employee("Updated Name", targetId, company);

        // Act
        var result = repo.UpdateEmployee(updated, company);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated Name", result.Name);
        Assert.Equal(targetId, result.Id);
        Assert.Equal(new[] { (firstId, "First"), (targetId, "Updated Name"), (lastId, "Last") },
            company.Employees.Select(e => (e.Id, e.Name)));
        Assert.Equal("Other Employee", Assert.Single(otherCompany.Employees).Name);
    }

    [Fact]
    public void RemoveEmployee_RemoveExisting_EmployeeCountDecreases()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Test");
        repo.AddCompany("Other Company");
        var company = context.Companies.Single(c => c.Name == "Test");
        var otherCompany = context.Companies.Single(c => c.Name == "Other Company");
        repo.AddEmployee("First", company.Id);
        repo.AddEmployee("Target", company.Id);
        repo.AddEmployee("Last", company.Id);
        repo.AddEmployee("Other Employee", otherCompany.Id);
        var firstId = company.Employees.Single(e => e.Name == "First").Id;
        var employee = company.Employees.Single(e => e.Name == "Target");
        var lastId = company.Employees.Single(e => e.Name == "Last").Id;
        var countBefore = company.Employees.Count;

        // Act
        repo.RemoveEmployee(employee, company);

        // Assert
        Assert.Equal(countBefore - 1, company.Employees.Count);
        Assert.Equal(new[] { (firstId, "First"), (lastId, "Last") },
            company.Employees.Select(e => (e.Id, e.Name)));
        Assert.Equal("Other Employee", Assert.Single(otherCompany.Employees).Name);
    }

    [Fact]
    public void GetEmployees_ReturnsAllEmployees()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Test");
        var company = context.Companies.Single(c => c.Name == "Test");
        var companyId = company.Id;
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
        var company = context.Companies.Single(c => c.Name == "Test");
        var companyId = company.Id;
        repo.AddEmployee("First", companyId);
        repo.AddEmployee("John Doe", companyId);
        repo.AddEmployee("Last", companyId);
        var employeeId = company.Employees.Single(e => e.Name == "John Doe").Id;

        // Act
        var result = repo.GetEmployee(employeeId, companyId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(employeeId, result.Id);
        Assert.Equal(companyId, result.CompanyId);
        Assert.Equal("John Doe", result.Name);
    }
}
