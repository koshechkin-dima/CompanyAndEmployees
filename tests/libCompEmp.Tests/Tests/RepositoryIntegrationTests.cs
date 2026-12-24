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
        repo.AddCompany("TechCorp");
        repo.AddCompany("SoftTech");
        var techCorp = context.Companies.Single(c => c.Name == "TechCorp");
        var softTech = context.Companies.Single(c => c.Name == "SoftTech");
        var techCorpId = techCorp.Id;
        var softTechId = softTech.Id;
        repo.AddEmployee("Alice", techCorpId);
        repo.AddEmployee("Bob", techCorpId);
        repo.AddEmployee("Charlie", softTechId);
        var aliceId = techCorp.Employees.Single(e => e.Name == "Alice").Id;
        var charlieId = softTech.Employees.Single(e => e.Name == "Charlie").Id;

        // Act
        var companies = repo.GetCompanies().ToList();
        var techEmployees = repo.GetEmployees(techCorp).ToList();
        var softEmployees = repo.GetEmployees(softTech).ToList();
        var foundAlice = repo.GetEmployee(aliceId, techCorpId);
        var foundCharlie = repo.GetEmployee(charlieId, softTechId);

        // Assert
        Assert.Equal(2, companies.Count);
        Assert.Equal(new[] { "TechCorp", "SoftTech" }, companies.Select(c => c.Name));
        Assert.Equal(2, techEmployees.Count);
        Assert.Equal(new[] { "Alice", "Bob" }, techEmployees.Select(e => e.Name));
        Assert.Single(softEmployees);
        Assert.Equal("Charlie", softEmployees[0].Name);
        Assert.NotNull(foundAlice);
        Assert.NotNull(foundCharlie);
        Assert.Equal("Alice", foundAlice.Name);
        Assert.Equal(aliceId, foundAlice.Id);
        Assert.Equal(techCorpId, foundAlice.CompanyId);
        Assert.Equal("Charlie", foundCharlie.Name);
        Assert.Equal(charlieId, foundCharlie.Id);
        Assert.Equal(softTechId, foundCharlie.CompanyId);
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
        Assert.Equal(new[] { 1, 2, 3 }, context.Companies.Select(c => c.Id));
    }
}
