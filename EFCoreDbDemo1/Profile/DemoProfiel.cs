using EFCoreDbDemo1.DTO;
using EFCoreDbDemo1.Models;

namespace EFCoreDbDemo1.Profile
{
    public class DemoProfiel : AutoMapper.Profile
    {
        public DemoProfiel()
        {
            CreateMap<Demo3Dto,Demo1>()
            .ForMember(dest => dest.Pasword, opt => opt.Ignore());
            //添加其他映射规则
        }
    }
}
