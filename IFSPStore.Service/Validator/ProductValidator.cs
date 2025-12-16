using FluentValidation;
using IFSPStore.Domain.Entities;

namespace IFSPStore.Service.Validator
{
    public class ProductValidator : AbstractValidator<Product>
    {
        public ProductValidator() 
        {
            RuleFor(p => p.Name)
                .NotEmpty().NotNull()
                .WithMessage("Nome do produto obrigatório!");
            RuleFor(p => p.Manufacturer)
                .NotEmpty().NotNull()
                .WithMessage("Fabricante obrigatória!");
            RuleFor(p => p.Quantity)
                .NotEmpty().NotNull()
                .WithMessage("Quantidade Obrigatória!");
        }
    }
}
