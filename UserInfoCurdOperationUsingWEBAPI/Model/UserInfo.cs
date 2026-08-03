using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserInfoCurdOperationUsingWEBAPI.Model
{
    [Table("UserInfo")]  
    public class UserInfo
    {
        [Key]
        public int userId { get; set; }
        [Required]
        public string firstName { get; set; }
        [Required]
        public string lastName { get; set; }
        [Required]
        [EmailAddress]
        public string email { get; set; }
        [Required]
        public long phone { get; set; }
        [Required]    
        public string address {  get; set; } 

    }
}
