using ABPCourse.Demo1.Categories;
using Xunit;

namespace ABPCourse.Demo1.EntityFrameworkCore.Applications;

[Collection(Demo1TestConsts.CollectionDefinitionName)]
public class EfCoreCategoriesAppServiceTests : CategoriesAppServiceTests<Demo1EntityFrameworkCoreTestModule>
{

}
