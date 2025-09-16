using EFCoreDbDemo1.DTO;
using FluentValidation;
namespace EFCoreDbDemo1.Demo1DtoValidator
{
    public class Demo3DtoValidator:AbstractValidator<Demo3Dto>
    {
        public Demo3DtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("姓名是必填项项!")
                .MinimumLength(3).WithMessage("姓名长度必须大于等于3!");
            RuleFor(x => x.Age)
                .InclusiveBetween(0, 100).WithMessage("年龄必须在0-100之间!");
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("邮箱是必填项项!")
                .Must(email => email.EndsWith("@mentechs.com", StringComparison.OrdinalIgnoreCase))
                .WithMessage("邮箱必须以 @mentechs.com 结尾");
        }
    }
}
