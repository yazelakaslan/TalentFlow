using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace Entity.Concrete
{
    /// <summary>
    /// Uygulama içindeki rolleri (Admin, Candidate vb.) yönetmek için 
    /// IdentityRole sınıfından türetilmiştir. 
    /// ID tipi olarak 'int' (tam sayı) kullanılmıştır.
    /// </summary>
    public class AppRole : IdentityRole<int>
    {
        // İleride rollere özel bir açıklama veya tarih eklemek istersen buraya property ekleyebilirsin.
        // Şu anlık temel kimlik yönetimi için boş kalması yeterlidir.
    }
}