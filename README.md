# C# Eğitim Kampı 301 - N-Katmanlı Mimari Projesi

Bu proje, C# programlama dilinde **N-Katmanlı Mimari (N-Tier Architecture)** yaklaşımını ve **Entity Framework** ORM aracını öğrenmek ve pratik yapmak amacıyla geliştirilmiştir. Proje içerisinde hem "Code First" yaklaşımıyla oluşturulmuş katmanlı bir yapı hem de "Database First/Model First" yaklaşımının incelendiği örnek bir rehber/lokasyon uygulaması bulunmaktadır.

## 🚀 Projenin Amacı

Yazılım geliştirme süreçlerinde kodun daha yönetilebilir, test edilebilir ve tekrar kullanılabilir olmasını sağlayan katmanlı mimari yapısını anlamak. Ayrıca Entity Framework kullanarak veritabanı işlemlerini (CRUD) nesne yönelimli bir şekilde gerçekleştirmek.

## 🛠️ Kullanılan Teknolojiler

* **Dil:** C#
* **Framework:** .NET Framework 4.7.2
* **ORM:** Entity Framework 6.5.1
* **Arayüz:** Windows Forms (WinForms)
* **Veritabanı:** MS SQL Server

## 🏗️ Proje Mimarisi (Katmanlar)

Proje, birbirine bağımlılıkları minimize edilmiş 4 temel katmandan ve 1 ekstra uygulama projesinden oluşmaktadır:

1. **EntityLayer (Varlık Katmanı):** Veritabanı tablolarımıza karşılık gelen sınıfların (`Admin`, `Category`, `Customer`, `Order`, `Product`) tutulduğu katmandır. Başka hiçbir katmanı referans almaz.
2. **DataAccessLayer (Veri Erişim Katmanı):** Veritabanı ile iletişimin kurulduğu, CRUD (Create, Read, Update, Delete) işlemlerinin Repository Tasarım Deseni (Generic Repository) kullanılarak arayüzlerle (`IGenericDal`, `ICustomerDal` vb.) soyutlandığı katmandır.
3. **BusinessLayer (İş Katmanı):** Sunum katmanından gelen verilerin iş kurallarına (validation vb.) tabi tutulduğu ve Veri Erişim katmanına iletildiği katmandır.
4. **PresentationLayer (Sunum Katmanı):** Kullanıcının etkileşime girdiği Windows Forms projesidir. İş katmanı ile haberleşerek verileri ekrana basar veya kullanıcıdan veri alır.
5. **EFProject:** Katmanlı mimariden bağımsız olarak Entity Framework yeteneklerinin (.edmx modeli, Context kullanımı) test edildiği "Rehber ve Lokasyon" temalı ayrı bir WinForms öğrenme projesidir.

## 💡 Öğrenilen Kavramlar ve Tasarım Desenleri

* N-Katmanlı Mimari Kurulumu ve Referans Yönetimi
* Entity Framework Code First Yaklaşımı (Migration işlemleri)
* Repository Tasarım Deseni (Repository Design Pattern)
* Nesne Yönelimli Programlama (OOP) Prensipleri
* Windows Forms ile DataGridView Veri Bağlama (Data Binding) ve Form İşlemleri

## ⚙️ Kurulum ve Çalıştırma

Projeyi kendi bilgisayarınızda çalıştırmak için aşağıdaki adımları izleyebilirsiniz:

1. Projeyi bilgisayarınıza klonlayın veya indirin.
2. Visual Studio üzerinden `CSharpEgitimKampi301.slnx` dosyasını açın.
3. Eksik NuGet paketlerini yüklemek için Solution'a sağ tıklayıp **"Restore NuGet Packages"** seçeneğine tıklayın.
4. Veritabanı bağlantılarını kendi lokal SQL Server'ınıza göre güncelleyin:
   * `PresentationLayer` projesindeki `App.config` dosyasına giderek connection string'i güncelleyin. *(Şu anki sunucu: `DESKTOP-EMRAFQ8\SQLEXPRESS` olarak ayarlıdır).*
   * Gerekirse `EFProject` içerisindeki `App.config` dosyasındaki sunucu adını da güncelleyin.
5. Package Manager Console üzerinden `DataAccessLayer` projesini seçerek `Update-Database` komutunu çalıştırın ve veritabanının oluşmasını sağlayın.
6. `PresentationLayer` veya `EFProject` projelerinden birini *Startup Project* olarak ayarlayıp (Sağ tık -> Set as Startup Project) çalıştırın.

---
*Bu proje, C# Eğitim Kampı kapsamında öğrenme amaçlı geliştirilmiştir.*
