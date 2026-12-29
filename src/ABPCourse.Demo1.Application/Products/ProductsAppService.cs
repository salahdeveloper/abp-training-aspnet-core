using ABPCourse.Demo1.Bases;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;

namespace ABPCourse.Demo1.Products
{
    public class ProductsAppService : BaseApplicationService, IProductsAppService
    {
        #region fields
        private readonly IRepository<Product, int> productRepository;
        #endregion

        #region ctor
        public ProductsAppService(IRepository<Product, int> productsRepository)
        {
            productRepository = productsRepository;
        }

        #endregion

        #region IProductAppService
        public async Task<ProductDto> CreateProductAsync(CreateUpdateProductDto input)
        {
            // Validation
            var validationResult = new CreateUpdateProductValidator().Validate(input);

            if(!validationResult.IsValid)
            {
                var exception = GetValidationException(validationResult);
                throw exception;
            }


            var product = ObjectMapper.Map<CreateUpdateProductDto, Product>(input);

            // AutoSave: the database generates the id, which the returned Dto needs.
            product = await productRepository.InsertAsync(product, autoSave:true);
            return ObjectMapper.Map<Product, ProductDto>(product);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var existingProduct = await productRepository.GetAsync(id);
            if (existingProduct == null)
                return false;

            await productRepository.DeleteAsync(id);
            return true;
        }

        public async Task<PagedResultDto<ProductDto>> GetListAsync(GetProductListDto input)
        {
            if(input.Sorting.IsNullOrWhiteSpace())
            {
                input.Sorting = nameof(Product.Id);
            }

            var products = await productRepository
                                    .WithDetailsAsync(product => product.Category)
                                    .Result
                                    .AsQueryable()
                                    .WhereIf(!input.Filter.IsNullOrWhiteSpace(),
                                        product => product.NameAr.Contains(input.Filter) ||
                                                    product.NameEn.Contains(input.Filter))
                                    .Skip(input.SkipCount)
                                    .Take(input.MaxResultCount)
                                    .OrderBy(input.Sorting)
                                    .ToListAsync();

            var totalCount = input.Filter == null
                        ? await productRepository.CountAsync()
                        : await productRepository.CountAsync(product => product.NameAr.Contains(input.Filter)
                                                                        || product.NameEn.Contains(input.Filter));

            return new PagedResultDto<ProductDto>(
                totalCount,
                ObjectMapper.Map<List<Product>, List<ProductDto>>(products)
                );
                        
        }

        public async Task<ProductDto> GetProductAsync(int id)
        {
            var product = await productRepository
                .WithDetailsAsync(product => product.Category)
                .Result
                .FirstOrDefaultAsync(x => x.Id == id);

            if(product == null)
            {
                throw new ProductNotFoundException(id);
            }

            return ObjectMapper.Map<Product, ProductDto>(product);
        }

        public async Task<ProductDto> UpdateProductAsync(CreateUpdateProductDto input)
        {
            //Validation
            var validationResult = new CreateUpdateProductValidator().Validate(input);

            if (!validationResult.IsValid)
            {
                var exception = GetValidationException(validationResult);
                throw exception;
            }

            var existing = await productRepository.GetAsync(input.Id);
            if (existing == null)
                throw new ProductNotFoundException(input.Id);

            var mapped = ObjectMapper.Map<CreateUpdateProductDto, Product>(input, existing);
            var updated = await productRepository.UpdateAsync(mapped, autoSave: true);

            return ObjectMapper.Map<Product, ProductDto>(updated);
        } 
        #endregion
    }
}
