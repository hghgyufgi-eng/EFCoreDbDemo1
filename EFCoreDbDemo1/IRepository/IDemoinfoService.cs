using EFCoreDbDemo1.Models;
using EFCoreDbDemo1;
using Microsoft.AspNetCore.Mvc;
using EFCoreDbDemo1.DTO;

namespace EFCoreDbDemo1.IRepository
{
    public interface IDemoinfoService
    {
        //获取所有Demo1记录
        Task<IEnumerable<Demo3Dto>> GetDemo1s();//获取所有Demo1记录

        //根据id获取Demo1记录
        Task<Demo4Dto>GetDemo1ById( int id);//


        //添加Demo1记录
        Task<Demo1>PostDemo1(Demo1Dto demo1);

        //删除Demo1记录
        Task<Demo1>DeleteDemo1(int id);

        //更新Demo1记录
        Task<Demo3Dto> UpdateDemo1(Demo3Dto demo3);


        


    }
}
