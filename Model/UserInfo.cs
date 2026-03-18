using System.ComponentModel.DataAnnotations;

namespace WebAppCoreDemo.Model
{
    public class UserInfo
    {
        [Required]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
