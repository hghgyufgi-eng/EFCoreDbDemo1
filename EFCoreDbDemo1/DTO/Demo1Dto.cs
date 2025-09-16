using EFCoreDbDemo1.Models;
using System.ComponentModel.DataAnnotations;

namespace EFCoreDbDemo1.DTO
{
    public class Demo1Dto
    {
        public string Name { get; set; }
        public string Pasword { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public DateTime CreateAt { get; set; } = DateTime.Now;//创建时间
        //给出一个默认时间
        public Demo1Dto()
        {
            CreateAt = DateTime.Now;
        }  
    }
}
