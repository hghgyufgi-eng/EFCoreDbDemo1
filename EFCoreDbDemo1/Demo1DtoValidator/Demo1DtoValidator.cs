using EFCoreDbDemo1.DTO;
using FluentValidation;


public class Demo1DtoValidator : AbstractValidator<Demo1Dto>
{
    public Demo1DtoValidator()
    {
        // 字段验证规则
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name是必填字段！");

        // 修正密码字段名为Pasword（与DTO保持一致）
        RuleFor(x => x.Pasword)
            .NotEmpty().WithMessage("密码是必填字段！")
            .MinimumLength(6).WithMessage("密码至少需要6个字符！")
            .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$")
            .WithMessage("密码必须包含：1个大写字母、1个小写字母和1个数字");

        RuleFor(x => x.Age)
            .InclusiveBetween(0, 120).WithMessage("年龄必须在0到120岁之间！");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email是必填字段！")
            .Must(email => email.EndsWith("@mentechs.com", StringComparison.OrdinalIgnoreCase))
            .WithMessage("邮箱必须以@mentechs.com结尾");

        RuleFor(x => x.CreateAt)
            .LessThanOrEqualTo(DateTime.Now).WithMessage("创建时间不能晚于当前时间！");
    }

  
}