using EFCoreDbDemo1.Models;
using EFCoreDbDemo1.IRepository; // 确保引用正确的命名空间
using Microsoft.AspNetCore.Mvc;
using EFCoreDbDemo1.DTO;
using EFCoreDbDemo1.IRepository;

namespace EFCoreDbDemo1.Controllers
{
    [Route("api/[controller]/[action]")]//端点路由，可以通过 [Route("api/[controller]/[action]")] 来定义
    [ApiController]
    public class Demo1Controller : ControllerBase
    {
        private readonly IDemoinfoService _demoService;//定义一个只读字段 _demoService，用于接收 IDemoinfoService 接口实例

        // 构造函数中注入 IDemoinfo 接口
        public Demo1Controller(IDemoinfoService demoService) //注入服务
        {
            _demoService = demoService;//将接口实例赋值给只读字段 _demoService
        }

        
        // 获取所有 Demo1 记录
        [HttpGet]
        public async Task<IEnumerable<Demo3Dto>> GetDemo1()//定义一个异步方法 GetDemo1s，返回类型为 IEnumerable<Demo1>
        {

                return await _demoService.GetDemo1s();//调用服务层的方法获取数据并返回
        }

        // 根据 ID 获取 Demo1 记录
        [HttpGet]
        public async Task<Demo4Dto> GetDemo1ById(int id)//定义一个异步方法 GetDemo1ById，接收一个参数 id，返回类型为 Demo1
        {
            // 调用服务层的方法获取数据
            return await _demoService.GetDemo1ById(id);
        }


            // 添加 Demo1 记录
            [HttpPost]
            public async Task<Demo1> PostDemo1([FromBody] Demo1Dto demo1)
            {
                return await _demoService.PostDemo1(demo1);
            }

        // 删除数据
        [HttpDelete("{id}")]
        public async Task<Demo1> DeleteDemo1(int id)
        {
            // 调用服务层的方法删除数据
            return await _demoService.DeleteDemo1(id);
        }

        // 更新数据
        [HttpPut]
        public async Task<Demo3Dto> UpdateDemo1([FromBody]Demo3Dto demo3)
        {
            // 调用服务层的方法更新数据
            return await _demoService.UpdateDemo1(demo3);
        }


    }
}
