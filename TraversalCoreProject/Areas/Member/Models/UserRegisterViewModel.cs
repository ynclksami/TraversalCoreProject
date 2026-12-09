using System.ComponentModel.DataAnnotations;

namespace TraversalCoreProject.Areas.Member.Models
{
    public class UserRegisterViewModel
    {
        [Required(ErrorMessage = "Lütfen adınızı boş geçmeyiniz...")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Lütfen soyadınızı boş geçmeyiniz...")]
        public string? SurName { get; set; }
        [Required(ErrorMessage = "Lütfen kullanıcı adınızı boş geçmeyiniz...")]
        public string? UserName { get; set; }
        [Required(ErrorMessage = "Lütfen mail adresinizi boş geçmeyiniz...")]
        public string? Mail { get; set; }
        [Required(ErrorMessage = "Lütfen şifrenizi boş geçmeyiniz...")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Lütfen şifrenizi tekrar giriniz...")]
        [Compare("Password", ErrorMessage = "Şifreler uyumlu değil...")]       //karşılaştırma
        public string ConfirmPassword { get; set; }
    }
}
