# Akademik Otomasyon Sistemi

ASP.NET Core MVC kullanılarak geliştirilen Akademik Otomasyon Sistemi, üniversitelerdeki öğrenci, öğretmen, ders ve not işlemlerinin yönetilmesini amaçlayan web tabanlı bir uygulamadır.

## Proje Hakkında

Bu proje, Web Tabanlı Programlama dersi kapsamında geliştirilmiştir. Kullanıcıların rollerine göre farklı yetkilere sahip olduğu bir akademik yönetim sistemi sunar.

## Özellikler

- **Kullanıcı Yönetimi:** Kullanıcı hesabı oluşturma ve yönetme.
- **Rol Bazlı Yetkilendirme:** Admin, Memur, Öğretmen ve Öğrenci rolleri.
- **Öğrenci Yönetimi:** Öğrenci kayıt, listeleme ve düzenleme işlemleri.
- **Öğretmen Yönetimi:** Öğretmen bilgilerinin yönetilmesi.
- **Ders Yönetimi:** Ders kayıt ve düzenleme işlemleri.
- **Not Yönetimi:** Öğrenci notlarının eklenmesi, görüntülenmesi ve güncellenmesi.
- **Bölüm Yönetimi:** Akademik bölümlerin yönetilmesi.
- **Güvenli Giriş:** Cookie Authentication ve rol bazlı erişim kontrolü.

## Kullanılan Teknolojiler

- C#
- ASP.NET Core MVC
- Entity Framework Core
- SQLite
- HTML
- CSS
- Bootstrap
- JavaScript

## Kullanıcı Rolleri

| Rol | Yetkiler |
|---|---|
| Admin | Tüm yönetim işlemleri |
| Memur | Öğrenci ve ders yönetimi |
| Öğretmen | Kendi dersleri ve not işlemleri |
| Öğrenci | Kendi profil ve not bilgilerini görüntüleme |

## Kurulum

Projeyi bilgisayarınıza indirin:

```bash
git clone https://github.com/nisanurdrms/AkademikOtomasyon.git
```

Proje klasörüne girin:

```bash
cd AkademikOtomasyon
```

Bağımlılıkları yükleyin:

```bash
dotnet restore
```

Veritabanı migration işlemlerini uygulayın:

```bash
dotnet ef database update
```

Uygulamayı çalıştırın:

```bash
dotnet watch run
```

## Geliştirici

**Nisanur Durmuş**

Management Information Systems Student

GitHub: [@nisanurdrms](https://github.com/nisanurdrms)

---

*Bu proje eğitim amacıyla geliştirilmiştir.*
