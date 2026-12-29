using ABPCourse.Demo1.Categories;
using ABPCourse.Demo1.Products;
using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace ABPCourse.Demo1;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class CategoryToCategoryDtoMapper : MapperBase<Category, CategoryDto>
{
    public override partial CategoryDto Map(Category source);

    public override partial void Map(Category source, CategoryDto destination);
}

/* Source strategy: the audit properties of Category have no counterpart in the DTO,
 * they are set by ABP. */
[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Source)]
public partial class CreateUpdateCategoryDtoToCategoryMapper : MapperBase<CreateUpdateCategoryDto, Category>
{
    public override partial Category Map(CreateUpdateCategoryDto source);

    // The key of an existing entity never changes.
    [MapperIgnoreSource(nameof(CreateUpdateCategoryDto.Id))]
    public override partial void Map(CreateUpdateCategoryDto source, Category destination);
}

// The Category* properties of the DTO are flattened from Product.Category.
[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class ProductToProductDtoMapper : MapperBase<Product, ProductDto>
{
    public override partial ProductDto Map(Product source);

    public override partial void Map(Product source, ProductDto destination);
}

// The id is never mapped: the database generates it on create, and it does not change on update.
[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Source)]
public partial class CreateUpdateProductDtoToProductMapper : MapperBase<CreateUpdateProductDto, Product>
{
    [MapperIgnoreSource(nameof(CreateUpdateProductDto.Id))]
    public override partial Product Map(CreateUpdateProductDto source);

    [MapperIgnoreSource(nameof(CreateUpdateProductDto.Id))]
    public override partial void Map(CreateUpdateProductDto source, Product destination);
}
