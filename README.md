Във следния проект се реализира програма за добавяне на апаратура(в случая хладилници, печки, перални), 
като се въвежда модел (или производител на апаратура), година и базова цена на апаратура; Допълнително
се въвежда и клиент със име, email и отстъпка на клиент. След въвеждане има функции за добавяне, проверка 
на GUID на апаратура, всички GUID на апаратура и отстраняване на апаратура по GUID; за клиент има добавяне
на клиент и проверка на всички клиенти, записани в база данни; Business функция за крайна цена при въведени GUID
за дадена апаратура и клиент(ВАЖНО:За правилно стартиране при отваряне от GitHub чрез visual studio е необходимо да
се избере Startup Item ApplianceStore.Host, тъй като по подразбиране избира ApplianceStore.BL)

Изпълнени условия:
-N-Tier архитектура(едно под друго)
-Internal Класове
-Serilog имплементация(Logger или опция за Login)
-MongoDB имплементация(за Data storage)
-Dependency injection
-Референция
-опция за Request функция
-Поне 2 модела(Примерно Books, CustomerDetails)
-Поне 2 репозиторита и 2 service-а
-Поне 1 бизнес service със 2 injected interfaces
-Един контролер за CRUD и един за business service-Добре е всеки endpoint да има request-и response-и
-Да има BsonSerializer
-Поне 1 configuration(IConfiguration->IOptionsMonitor)
-Swagger
-Поне 1 HealthCheck
-Някакъв Mapper(Примерно Mapster или AutoMapper)
-FluentValidator-Поне 1 valiadator
-Unit tests-xUnit и Moq-поне 1 позитивен и 1 негативен сценарий на метод от business service-а
