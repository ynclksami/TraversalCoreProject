using System.ComponentModel.DataAnnotations;

namespace TraversalCoreProject.Areas.Member.Models
{
    public class UserSignInViewModel
    {
        [Required(ErrorMessage = "Lütfen kullanıcı adınızı boş geçmeyiniz...")]
        public string username { get; set; }
        [Required(ErrorMessage = "Lütfen şifrenizi boş geçmeyiniz...")]
        public string password { get; set; }
    }
}
