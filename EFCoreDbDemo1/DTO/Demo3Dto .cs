using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace EFCoreDbDemo1.DTO
{
    public class Demo3Dto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }

        public DateTime CreateAt { get; set; }//创建时间



        //给出一个默认时间
        public Demo3Dto()
        {
            CreateAt = DateTime.Now;  //给出一个默认时间
        }
    }
}
