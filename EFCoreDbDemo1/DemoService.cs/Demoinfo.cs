using EFCoreDbDemo1.DTO;
using EFCoreDbDemo1.IRepository;
using EFCoreDbDemo1.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace EFCoreDbDemol.DemoService

{
    public class Demoinfo : IDemoinfoService
    {
        private readonly Demo1Context _context;//定义一个只读字段 _context，用于存储数据库上下文实例
        public Demoinfo(Demo1Context context)//构造函数，接收一个 Demo1Context 类型的参数 context
        {
            _context = context;
        }
        //获取所有demo1记录:Demo3Dto
        public async Task<IEnumerable<Demo3Dto>> GetDemo1s()
        {
            try
            {
                // 使用 LINQ 查询获取所有符合年龄的demo1记录
                return await _context.Demo1s
                    .AsNoTracking()
                    .Select(d => new Demo3Dto
                    {
                        Id = d.Id,
                        Name = d.Name,
                        Age = d.Age,
                        Email = d.Email,
                        CreateAt = d.CreateAt
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return new List<Demo3Dto>();
            }
        }

        //根据id获取Demo1记录:Demo4Dto
        public async Task<Demo4Dto> GetDemo1ById(int id)
        {
            try
            {
                var result = await _context.Demo1s.FindAsync(id);
                if (result == null) throw new ArgumentException("没有找到该条记录");


                else return new Demo4Dto //映射Demo4Dto
                        {
                            Id = result.Id,
                            Name = result.Name,
                            Age = result.Age,
                            CreateAt = result.CreateAt
                        };
            }
            catch (ArgumentException)//捕获异常
            {
                throw;//直接抛出原始异常
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("查询失败",ex);//抛出系统异常
            }
        }


        //新增记录方法:Demo1Dto
        public async Task<Demo1> PostDemo1(Demo1Dto demo1Dto)
        {
            // 1. 基本输入验证
            if (demo1Dto == null)
                throw new ArgumentNullException(nameof(demo1Dto), "请求数据不能为空");

            else if (string.IsNullOrWhiteSpace(demo1Dto.Name))
                throw new ArgumentException("名称不能为空", nameof(demo1Dto.Name));

            else
            {                // 2. 防重复提交检查（基于业务规则，例如：5秒内不允许相同数据重复提交）
                bool isDuplicate = await _context.Demo1s// 查询数据库
                    .AsNoTracking()
                    .AnyAsync(d =>
                        d.Name == demo1Dto.Name && d.Age == demo1Dto.Age && d.Pasword == demo1Dto.Pasword && d.CreateAt >= DateTime.UtcNow.AddSeconds(-5)); // 5秒内提交的视为重复

                if (isDuplicate)
                    throw new InvalidOperationException("请勿重复提交，系统正在处理您的请求");

                // 3. 创建并保存新记录
                var newDemo1 = new Demo1
                {
                    Name = demo1Dto.Name,
                    Pasword = demo1Dto.Pasword,
                    Age = demo1Dto.Age,
                    Email=demo1Dto.Email,
                };
                try
                {
                    _context.Demo1s.Add(newDemo1);//
                    await _context.SaveChangesAsync();
                    return newDemo1;// 返回新增的 Demo1 记录
                }
                catch (DbUpdateException ex)
                {
                    // 捕获其他可能的数据库错误
                    throw new InvalidOperationException("保存数据失败，请稍后重试", ex);
                }
            }
        }

        //删除方法
        public async Task<Demo1> DeleteDemo1(int id)
        { 
            var demo1 = await _context.Demo1s.FindAsync(id);
            if (demo1 == null)
            {
                throw new KeyNotFoundException($"要删除的记录（ID={id}）不存在");
            }
            else
            {
                try
                {
                    //删除
                    _context.Demo1s.Remove(demo1);
                    await _context.SaveChangesAsync();
                    Console.WriteLine($"删除成功！\n,删除的记录的Id为{demo1.Id}");
                }
                catch (DbUpdateException ex)
                {
                    // 捕获数据库操作异常
                    throw new InvalidOperationException("删除操作失败，请稍后重试", ex);
                }
            return demo1;
            }
        }

        // 更新方法:Demo3Dto
        public async Task<Demo3Dto> UpdateDemo1(Demo3Dto demo3)
        {
                // 检查实体是否存在
                var demos3 = await _context.Demo1s.FindAsync(demo3.Id);
                if (demos3 == null)
                {
                    throw new KeyNotFoundException($"ID为 {demo3.Id} 的记录不存在");
                }
                else
                {
                // 更新实体数据
                demos3.Name = demo3.Name;
                demos3.Age = demo3.Age;


                try
                {
                        _context.Demo1s.Update(demos3);
                        await _context.SaveChangesAsync();
                    
                        //  返回更新后的DTO
                        return new Demo3Dto
                        {
                            Id = demos3.Id,
                            Name = demos3.Name,
                            Age = demos3.Age
                        };
                    }
                    catch (Exception ex)
                    {
                        // 记录日志
                        var logger = new LoggerFactory().CreateLogger<Demoinfo>();
                        logger.LogError(ex, "更新失败，ID: {Id}", demo3.Id);

                        // 根据异常类型抛出更具体的错误
                        throw new InvalidOperationException("更新失败，请稍候重试", ex);
                    }
                }
            }
        }
}
