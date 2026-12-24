using libCompEmp;

namespace libCompEmp.Tests.Tests;

public class CompanyTests
{
    [Fact]
    public void AddCompany_NullFactory_ReturnsNull()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);

        // Act
        var result = repo.AddCompany("Test");

        // Assert
        Assert.Null(result);
        Assert.Empty(context.Companies);
    }

    [Fact]
    public void UpdateCompany_Exists_ChangesName()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("First Company");
        repo.AddCompany("Original Name");
        repo.AddCompany("Last Company");
        var firstId = context.Companies.Single(c => c.Name == "First Company").Id;
        var targetId = context.Companies.Single(c => c.Name == "Original Name").Id;
        var lastId = context.Companies.Single(c => c.Name == "Last Company").Id;
        var updated = new Company("Updated Name", targetId);

        // Act
        var result = repo.UpdateCompany(updated);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated Name", result.Name);
        Assert.Equal(targetId, result.Id);
        Assert.Equal(new[]
        {
            (firstId, "First Company"),
            (targetId, "Updated Name"),
            (lastId, "Last Company")
        }, context.Companies.Select(c => (c.Id, c.Name)));
    }

    [Fact]
    public void RemoveCompany_RemoveExisting_CompanyCountDecreases()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("First Company");
        repo.AddCompany("Target Company");
        repo.AddCompany("Last Company");
        var firstId = context.Companies.Single(c => c.Name == "First Company").Id;
        var company = context.Companies.Single(c => c.Name == "Target Company");
        var lastId = context.Companies.Single(c => c.Name == "Last Company").Id;
        var countBefore = context.Companies.Count;

        // Act
        repo.RemoveCompany(company);

        // Assert
        Assert.Equal(countBefore - 1, context.Companies.Count);
        Assert.Equal(new[] { (firstId, "First Company"), (lastId, "Last Company") },
            context.Companies.Select(c => (c.Id, c.Name)));
    }

    [Fact]
    public void GetCompanies_ReturnsAllCompanies()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Company 1");
        repo.AddCompany("Company 2");

        // Act
        var companies = repo.GetCompanies().ToList();

        // Assert
        Assert.Equal(2, companies.Count);
        Assert.Equal(new[] { "Company 1", "Company 2" }, companies.Select(c => c.Name));
    }

    [Fact]
    public void GetCompany_InvalidId_ReturnsNull()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);

        // Act
        var zero = repo.GetCompany(0);
        var negative = repo.GetCompany(-5);

        // Assert
        Assert.Null(zero);
        Assert.Null(negative);
    }

    [Fact]
    public void GetCompany_ValidId_ReturnsCompany()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Other Company");
        repo.AddCompany("Test");
        var id = context.Companies.Single(c => c.Name == "Test").Id;

        // Act
        var result = repo.GetCompany(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
        Assert.Equal("Test", result.Name);
    }

    [Fact]
    public void AddCompanies_ClearAndReplace_CompaniesAreReplaced()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Old Company 1");
        repo.AddCompany("Old Company 2");
        var replacements = new List<Company>
        {
            new Company("New Company 1", 1),
            new Company("New Company 2", 2)
        };

        // Act
        var added = repo.AddCompanies(replacements);

        // Assert
        Assert.Equal(2, added);
        Assert.Equal(2, context.Companies.Count);
        Assert.Equal(new[] { "New Company 1", "New Company 2" }, context.Companies.Select(c => c.Name));
    }
}
