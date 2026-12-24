using libCompEmp;

namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void AddCompany_AddEmployees_GetEmployees_ReturnsThemAll()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var techCorp = Assert.IsType<Company>(repo.AddCompany("TechCorp"));
        var softTech = Assert.IsType<Company>(repo.AddCompany("SoftTech"));
        var techCorpId = context.Companies.Single(c => c.Name == "TechCorp").Id;
        var softTechId = context.Companies.Single(c => c.Name == "SoftTech").Id;
        var alice = Assert.IsType<Employee>(repo.AddEmployee("Alice", techCorpId));
        repo.AddEmployee("Bob", techCorpId);
        var charlie = Assert.IsType<Employee>(repo.AddEmployee("Charlie", softTechId));

        // Act
        var companies = repo.GetCompanies().ToList();
        var techEmployees = repo.GetEmployees(techCorp).ToList();
        var softEmployees = repo.GetEmployees(softTech).ToList();
        var foundAlice = repo.GetEmployee(alice.Id, techCorpId);
        var foundCharlie = repo.GetEmployee(charlie.Id, softTechId);

        // Assert
        Assert.Equal(2, companies.Count);
        Assert.Equal(2, techEmployees.Count);
        Assert.Single(softEmployees);
        Assert.NotNull(foundAlice);
        Assert.NotNull(foundCharlie);
        Assert.Equal("Alice", foundAlice.Name);
        Assert.Equal("Charlie", foundCharlie.Name);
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
            new Company("New Company 2", 2),
            new Company("New Company 3", 3)
        };

        // Act
        var added = repo.AddCompanies(replacements);

        // Assert
        Assert.Equal(3, added);
        Assert.Equal(3, context.Companies.Count);
        Assert.Equal(new[] { "New Company 1", "New Company 2", "New Company 3" }, context.Companies.Select(c => c.Name));
    }
}
