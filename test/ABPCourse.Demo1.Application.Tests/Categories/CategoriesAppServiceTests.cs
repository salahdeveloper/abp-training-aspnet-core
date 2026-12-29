using System.Threading.Tasks;
using Shouldly;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Modularity;
using Xunit;

namespace ABPCourse.Demo1.Categories;

public abstract class CategoriesAppServiceTests<TStartupModule> : Demo1ApplicationTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly ICategoriesAppService _categoriesAppService;

    protected CategoriesAppServiceTests()
    {
        _categoriesAppService = GetRequiredService<ICategoriesAppService>();
    }

    [Fact]
    public async Task Should_Get_Seeded_Categories()
    {
        var result = await _categoriesAppService.GetListAsync(new PagedAndSortedResultRequestDto());

        result.TotalCount.ShouldBeGreaterThanOrEqualTo(4);
        result.Items.ShouldContain(c => c.Id == 1 && c.NameEn == "Foods & Drinks");
    }

    [Fact]
    public async Task Should_Create_Category()
    {
        await _categoriesAppService.CreateAsync(NewInput(100, "Created"));

        var category = await _categoriesAppService.GetAsync(100);
        category.NameAr.ShouldBe("Created ar");
        category.NameEn.ShouldBe("Created en");
        category.DescriptionAr.ShouldBe("Created desc ar");
        category.DescriptionEn.ShouldBe("Created desc en");
    }

    [Fact]
    public async Task Should_Update_Category()
    {
        await _categoriesAppService.CreateAsync(NewInput(101, "Original"));
        await _categoriesAppService.UpdateAsync(101, NewInput(101, "Updated"));

        var category = await _categoriesAppService.GetAsync(101);
        category.Id.ShouldBe(101);
        category.NameAr.ShouldBe("Updated ar");
        category.NameEn.ShouldBe("Updated en");
        category.DescriptionAr.ShouldBe("Updated desc ar");
        category.DescriptionEn.ShouldBe("Updated desc en");
    }

    private static CreateUpdateCategoryDto NewInput(int id, string text)
    {
        return new CreateUpdateCategoryDto
        {
            Id = id,
            NameAr = $"{text} ar",
            NameEn = $"{text} en",
            DescriptionAr = $"{text} desc ar",
            DescriptionEn = $"{text} desc en"
        };
    }
}
