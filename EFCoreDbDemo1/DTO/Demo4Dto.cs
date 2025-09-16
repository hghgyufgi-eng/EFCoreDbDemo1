using System.ComponentModel.DataAnnotations;

namespace EFCoreDbDemo1.DTO
{
    public class Demo4Dto
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }
        public int Age { get; set; }
        //添加一个时间戳字段
        public DateTime CreateAt { get; set; } = DateTime.Now;

    }
}
