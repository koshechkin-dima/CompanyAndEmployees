# Отчёт по контрольному заданию

Выполнил Кошечкин Дмитрий, группа ИПс-21.

## Результат

Проверена библиотека libCompEmp с помощью xUnit и .NET 10. Реализованы 7 тестов CompanyTests, 8 тестов EmployeeTests и 2 интеграционных теста RepositoryIntegrationTests. Все 17 тестов прошли. В проверенных сценариях дефектов не обнаружено. Исходный код библиотеки не изменялся.

## Вывод запуска

Команда, выполненная из корня репозитория

~~~text
dotnet test CompanyAndEmployees.sln --no-restore --logger "console;verbosity=normal"
~~~

Полный вывод ниже. Локальный путь к репозиторию заменён на <repo>.

~~~text
  libCompEmp -> <repo>\src\libCompEmp\bin\Debug\net10.0\libCompEmp.dll
  libCompEmp.Tests -> <repo>\tests\libCompEmp.Tests\bin\Debug\net10.0\libCompEmp.Tests.dll
Test run for <repo>\tests\libCompEmp.Tests\bin\Debug\net10.0\libCompEmp.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
[xUnit.net 00:00:00.00] xUnit.net VSTest Adapter v2.8.2+699d445a1a (64-bit .NET 10.0.16)
[xUnit.net 00:00:00.07]   Discovering: libCompEmp.Tests
[xUnit.net 00:00:00.11]   Discovered:  libCompEmp.Tests
[xUnit.net 00:00:00.12]   Starting:    libCompEmp.Tests
  Passed libCompEmp.Tests.Tests.EmployeeTests.GetEmployee_InvalidIds_ReturnsNull [5 ms]
  Passed libCompEmp.Tests.Tests.CompanyTests.AddCompany_NullFactory_ReturnsNull [7 ms]
  Passed libCompEmp.Tests.Tests.EmployeeTests.GetEmployee_ValidIds_ReturnsEmployee [1 ms]
  Passed libCompEmp.Tests.Tests.CompanyTests.UpdateCompany_Exists_ChangesName [1 ms]
  Passed libCompEmp.Tests.Tests.EmployeeTests.RemoveEmployee_RemoveExisting_EmployeeCountDecreases [< 1 ms]
  Passed libCompEmp.Tests.Tests.EmployeeTests.AddEmployee_StringAndCompany_NullFactory_ReturnsNull [< 1 ms]
  Passed libCompEmp.Tests.Tests.RepositoryIntegrationTests.AddCompanies_ClearAndReplace_CompaniesAreReplaced [17 ms]
  Passed libCompEmp.Tests.Tests.EmployeeTests.AddEmployees_ListAndCompany_ReplacesEmployees [5 ms]
  Passed libCompEmp.Tests.Tests.CompanyTests.AddCompanies_ClearAndReplace_CompaniesAreReplaced [6 ms]
[xUnit.net 00:00:00.21]   Finished:    libCompEmp.Tests
  Passed libCompEmp.Tests.Tests.CompanyTests.GetCompany_InvalidId_ReturnsNull [< 1 ms]
  Passed libCompEmp.Tests.Tests.EmployeeTests.AddEmployee_StringAndCompanyId_ValidFactory_CreatesEmployee [< 1 ms]
  Passed libCompEmp.Tests.Tests.CompanyTests.GetCompany_ValidId_ReturnsCompany [< 1 ms]
  Passed libCompEmp.Tests.Tests.CompanyTests.RemoveCompany_RemoveExisting_CompanyCountDecreases [< 1 ms]
  Passed libCompEmp.Tests.Tests.EmployeeTests.UpdateEmployee_Exists_ChangesName [< 1 ms]
  Passed libCompEmp.Tests.Tests.CompanyTests.GetCompanies_ReturnsAllCompanies [< 1 ms]
  Passed libCompEmp.Tests.Tests.EmployeeTests.GetEmployees_ReturnsAllEmployees [< 1 ms]
  Passed libCompEmp.Tests.Tests.RepositoryIntegrationTests.AddCompany_AddEmployees_GetEmployees_ReturnsThemAll [1 ms]

Test Run Successful.
Total tests: 17
     Passed: 17
 Total time: 0,7241 Seconds

~~~
