using Microsoft.AspNetCore.Identity;

namespace Entity.Concrete
{
    /// <summary>
    /// Microsoft Identity altyapısını kullanan özelleştirilmiş kullanıcı sınıfıdır.
    /// IdentityUser'dan miras alınarak hazır tablodaki Email, UserName gibi alanlar korunmuş;
    /// projeye özel Name ve Surname alanları eklenmiştir.
    /// </summary>
    public class AppUser : IdentityUser<int>
    {
        // '?' işareti bu alanların boş geçilebileceğini belirtir. 
        // Eğer ad/soyad zorunlu olsun istersen '?' işaretini kaldırabilirsin.
        public string? Name { get; set; }
        public string? Surname { get; set; }

        // Gelecekte buraya ekleyebileceğin örnek alanlar:
        // public string? ProfileImageUrl { get; set; }
        // public DateTime RegistrationDate { get; set; }
    }
}