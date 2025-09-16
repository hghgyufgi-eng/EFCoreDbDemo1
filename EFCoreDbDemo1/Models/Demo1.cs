using System.ComponentModel.DataAnnotations;


namespace EFCoreDbDemo1.Models
{
    public class Demo1
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public string Pasword { get; set; }//添加一个密码字段

        public int Age { get; set; }
        public string Email { get; set; }
        //public string Address { get; set; }="中国";
         //添加一个时间戳字段
        public DateTime CreateAt { get; set; }=DateTime.Now ;
    }
}
