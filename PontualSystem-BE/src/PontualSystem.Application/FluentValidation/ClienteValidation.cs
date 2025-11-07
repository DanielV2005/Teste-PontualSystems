using FluentValidation;
using PontualSystem.Application.Requests;

namespace PontualSystem.Application.FluentValidation
{
    public class ClienteValidation : AbstractValidator<ClienteRequest>
    {
        public ClienteValidation()
        {
            RuleFor(c => c.NomeFantasia)
                .NotEmpty().WithMessage("O nome fantasia é obrigatório.")
                .MaximumLength(100).WithMessage("O nome fantasia deve ter no máximo 100 caracteres.");
            RuleFor(c => c.RazaoSocial)
                .NotEmpty().WithMessage("A razão social é obrigatória.")
                .MaximumLength(100).WithMessage("A razão social deve ter no máximo 100 caracteres.");
            RuleFor(c => c.CNPJ)
                .NotEmpty().WithMessage("O CNPJ é obrigatório.")
                .Matches(@"^\d{14}$").WithMessage("O CNPJ deve conter 14 dígitos numéricos.");
            RuleFor(c => c.Email)
                .NotEmpty().WithMessage("O email é obrigatório.")
                .EmailAddress().WithMessage("O email deve ser um endereço válido.");
            RuleFor(c => c.Telefone)
                .NotEmpty().WithMessage("O telefone é obrigatório.")
                .Matches(@"^\d{10,11}$").WithMessage("O telefone deve conter entre 10 e 11 dígitos numéricos.");
        }
    }
}
