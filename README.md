# CSharp-Library-CRUD

C# ile geliştirilmiş, Windows Forms tabanlı bir kütüphane yönetim sistemidir.  
Uygulama, SQL Server veritabanı kullanarak kitap ekleme, listeleme, güncelleme ve silme işlemlerini gerçekleştirir.

##  Kullanılan Teknolojiler

- C#
- .NET Framework (WinForms)
- SQL Server
- ADO.NET

##  Proje Özellikleri

- Kitap listeleme (Read)
- Yeni kitap ekleme (Create)
- Kitap bilgilerini güncelleme (Update)
- Kitap silme (Delete)
- DataGridView ile veri görüntüleme
- SQL Server bağlantısı ile veri yönetimi

##  Veritabanı Bilgisi

Uygulama SQL Server üzerinde aşağıdaki tabloyu kullanır:

```sql
CREATE TABLE Kutuphane (
    KitapID INT IDENTITY(1,1) PRIMARY KEY,
    KitapAdi NVARCHAR(100),
    Yazar NVARCHAR(100),
    KitapTuru NVARCHAR(50),
    SayfaSayisi INT
);
```

##  Kurulum

```bash
1. Repoyu klonlayın:
   git clone https://github.com/github_irmakalty/CSharp-Library-CRUD.git

2. SQL Server'da veritabanı oluşturun

3. Kutuphane tablosunu yukarıdaki SQL ile oluşturun

4. Visual Studio ile projeyi açın

5. App.config veya bağlantı stringini kontrol edin

6. Projeyi çalıştırın (F5)
```

## Kullanım

1. Uygulama açıldığında kitap listesi ekranda görüntülenir.
2. "Kitap Ekle" butonu ile yeni kayıt eklenir.
3. Grid üzerinden:
   -  Güncelleme işlemi yapılabilir
   -  Silme işlemi yapılabilir
4. Yapılan işlemler anlık olarak listeye yansır.

##  Notlar

- SQL Server bağlantısının aktif olması gerekir
- Kitap ID otomatik olarak artar
- Veri girişlerinde alanlar boş bırakılmamalıdır

## Geliştirici

- **Irmak Altay**  
  Yazılım Mühendisliği Öğrencisi  
  GitHub: https://github.com/github_irmakalty
