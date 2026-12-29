using FluentValidation;

namespace ABPCourse.Demo1.Products
{
    internal class CreateUpdateProductValidator : AbstractValidator<CreateUpdateProductDto>
    {
        public CreateUpdateProductValidator()
        {
            RuleFor(x => x.NameAr)
                .NotEmpty()
                .MaximumLength(Demo1Consts.GeneralTextMaxLength)
                .WithErrorCode(Demo1DomainErrorCodes.INVALID_PRODUCT_DATA_NAME_AR)
                .WithMessage("Product Name in arabic is invalid");

            RuleFor(x => x.NameEn)
                .NotEmpty()
                .MaximumLength(Demo1Consts.GeneralTextMaxLength)
                .WithErrorCode(Demo1DomainErrorCodes.INVALID_PRODUCT_DATA_NAME_EN)
                .WithMessage("Product name in english is invalid");

            RuleFor(x => x.DescriptionAr)
                .NotEmpty()
                .MaximumLength(Demo1Consts.DescriptionTextMaxLength)
                .WithErrorCode(Demo1DomainErrorCodes.INVALID_PRODUCT_DATA_DESC_AR)
                .WithMessage("Product description in arabic is invalid");

            RuleFor(x => x.DescriptionEn)
                .NotEmpty()
                .MaximumLength(Demo1Consts.DescriptionTextMaxLength)
                .WithErrorCode(Demo1DomainErrorCodes.INVALID_PRODUCT_DATA_DESC_EN)
                .WithMessage("Product description in english is invalid");


            RuleFor(x => x.CategoryId)
                .NotEmpty()
                .WithErrorCode(Demo1DomainErrorCodes.INVALID_PRODUCT_CATEGORY)
                .WithMessage("Product Category is invalid");

        }
    }
}
