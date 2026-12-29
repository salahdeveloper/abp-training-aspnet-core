using ABPCourse.Demo1.Categories;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;

namespace ABPCourse.Demo1.Data.Categories
{
    public class CategoriesDataSeeder : IDataSeedContributor, ITransientDependency
    {
        private readonly IRepository<Category, int> categoriesRepository;
        public CategoriesDataSeeder(IRepository<Category,int> categoriesRepository)
        {
            this.categoriesRepository = categoriesRepository;
        }
        public async Task SeedAsync(DataSeedContext context)
        {
            if (!await categoriesRepository.AnyAsync())
            {
                var categories = new List<Category>
            {
                new Category(id:1,
                             nameAr:"أطعمة ومشروبات",
                             nameEn:"Foods & Drinks",
                             descriptionAr: "جميع أنواع أطعمة ومشروبات",
                             descriptionEn: "All foods and drinks"),
                new Category(id:2,
                             nameAr:"مواد تنظيف",
                             nameEn:"Detergents",
                             descriptionAr: "جميع أنواع تنظيف",
                             descriptionEn: "All Detergents"),
                new Category(id:3,
                             nameAr:"عطور",
                             nameEn:"Fragrances",
                             descriptionAr: "جميع أنواع عطور",
                             descriptionEn: "All Fragrances"),
                new Category(id:4,
                             nameAr:"بلاستيك",
                             nameEn:"Plastic",
                             descriptionAr: "جميع أنواع بلاستيك",
                             descriptionEn: "All Plastic")
            };

                await categoriesRepository.InsertManyAsync(categories);
            }
        }
    }
}
