using Microsoft.EntityFrameworkCore;

namespace EFCoreDbDemo1.Models
{
    public class Demo1Context:DbContext
    {
        public Demo1Context(DbContextOptions<Demo1Context> options) : base(options)// 构造函数，接收 DbContextOptions 参数
        {
        }
     
        // This method would typically be used to retrieve Demo1 records from the database.
        public DbSet<Demo1> Demo1s { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Demo1>(entity =>
            {
                entity.HasKey(e => e.Id); // 设置主键
                entity.Property(e => e.Name).IsRequired().HasMaxLength(10); // 设置 Name 属性为必需，并限制最大长度为 10
                entity.Property(e => e.Age).HasMaxLength(10); // 设置 Description 属性的最大长度为 10
                //设置年龄大于10的验证
                 entity.Property(e => e.Pasword).HasMaxLength(20); // 设置 pasword 属性的最大长度为 20
                //添加验证逻辑
                entity.HasData(
                    new Demo1 { Age = 18, Id = 1, Name = "张三",Pasword="123456",Email="111@mentechs.com" },
                    new Demo1 { Age = 20, Id = 2, Name = "李四",Pasword="121212" ,Email="222@mentechs.com" },
                    new Demo1 { Age = 22, Id = 3, Name = "王五",Pasword="654321",Email="333@mentechs.com"}
                    );
            });

        }
      
    }
    
}
