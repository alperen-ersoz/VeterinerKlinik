# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

**Öğrenci Numarası:** B211200019 
**Adı Soyadı:** Alperen Ersöz  
**Ders Grubu:** A  
**GitHub Bağlantısı:** https://github.com/alperen-ersoz/VeterinerKlinik

---

## 1. Proje Tanıtımı

Veteriner Kliniği Randevu ve Hasta Takip Sistemi, bir veteriner kliniğinin hizmet, veteriner, evcil hayvan, randevu ve aşı işlemlerinin dijital ortamda yönetilmesini sağlayan bir web uygulamasıdır.

Proje ASP.NET Core MVC mimarisi kullanılarak geliştirilmiş olup tek klinik üzerinden çalışacak şekilde tasarlanmıştır.

Hayvan sahipleri sisteme kayıt olarak evcil hayvanlarını yönetebilmekte, randevu oluşturabilmekte ve hayvanlarının sağlık geçmişini takip edebilmektedir. Veterinerler kendilerine atanmış randevuları ve yetkileri kapsamındaki aşı kayıtlarını yönetebilmektedir. Admin ise klinik yönetim işlemlerini gerçekleştirebilmektedir.

Uygulamada ayrıca REST API ve Model Context Protocol (MCP) entegrasyonu bulunmaktadır.

![Ana Sayfa](docs/screenshots/home.png)

## 2. Kullanılan Teknolojiler

- ASP.NET Core MVC (.NET 10 LTS)
- C#
- SQL Server
- Entity Framework Core (Code First ve Migrations)
- ASP.NET Core Identity
- LINQ
- REST API
- Model Context Protocol (MCP) ve resmî C# SDK
- Bootstrap 5
- HTML5 ve CSS3
- JavaScript ve jQuery
- Git ve GitHub

## 3. Uygulama Mimarisi

Uygulama Model-View-Controller mimarisi temel alınarak geliştirilmiştir.

| Katman | Görevi |
|---|---|
| Models | Veritabanı varlıklarının tanımlanması |
| Views | Razor ve Bootstrap tabanlı kullanıcı arayüzleri |
| Controllers | HTTP isteklerinin karşılanması |
| Services | Ortak iş kurallarının uygulanması |
| DTOs | API veri aktarım nesneleri |
| Data | Veritabanı bağlantısı ve EF Core işlemleri |
| MCP Tools | MCP istemcilerine sunulan uygulama işlevleri |

MVC, REST API ve MCP üzerinden gerçekleştirilen randevu oluşturma işlemleri ortak AppointmentService sınıfını kullanmaktadır.

Aşı kayıtlarının sorgulanmasında VaccinationService, klinik hizmetlerinin ve üyeye ait hayvanların ilgili sorgularında ClinicQueryService kullanılmaktadır.

Bu yapı sayesinde ortak işlemlerde kod tekrarının azaltılması ve iş kurallarının tutarlı biçimde uygulanması amaçlanmıştır.

## 4. Veritabanı Modeli

Veritabanı SQL Server üzerinde Entity Framework Core Code First yaklaşımı ile oluşturulmuştur. Veritabanı şeması migration dosyaları aracılığıyla yönetilmektedir.

### 4.1. ER Diyagramı

![ER Diyagramı](docs/screenshots/ER-diagram.png)

### 4.2. Temel Varlıklar

| Varlık | Açıklama |
|---|---|
| ApplicationUser | Kullanıcı bilgileri |
| Clinic | Klinik bilgileri |
| ClinicWorkingHour | Kliniğin çalışma günleri ve saatleri |
| Service | Klinik hizmetleri, ücretleri ve süreleri |
| Veterinarian | Veteriner bilgileri ve uzmanlık alanları |
| VeterinarianService | Veteriner ve hizmet eşleştirmeleri |
| VeterinarianAvailability | Veteriner çalışma saatleri |
| Pet | Evcil hayvan bilgileri |
| VaccinationRecord | Aşı kayıtları ve sonraki doz tarihleri |
| Appointment | Randevu bilgileri ve muayene notları |

### 4.3. Veritabanı İlişkileri

- Bir kullanıcı birden fazla evcil hayvana sahip olabilir.
- Bir kullanıcı en fazla bir veteriner profiline sahip olabilir.
- Bir klinik birden fazla hizmet sunabilir.
- Bir klinik farklı günler için çalışma saatlerine sahip olabilir.
- Bir veteriner birden fazla hizmet verebilir.
- Bir hizmet birden fazla veteriner tarafından verilebilir.
- Bir veteriner birden fazla çalışma saati kaydına sahip olabilir.
- Bir evcil hayvan birden fazla aşı ve randevu kaydına sahip olabilir.
- Her randevu bir hayvan, bir veteriner ve bir hizmet ile ilişkilidir.

Veteriner ve hizmet arasındaki çoktan çoğa ilişki VeterinarianService ara tablosu kullanılarak oluşturulmuştur.

ApplicationUser sınıfı, ASP.NET Core Identity altyapısındaki AspNetUsers tablosunu temsil etmektedir. Kullanıcı ve rol ilişkileri Identity tarafından yönetilmektedir.

## 5. Kullanıcı Rolleri ve Uygulama Ekranları

Sistemde Admin, Member ve Veterinarian olmak üzere üç kullanıcı rolü bulunmaktadır.

### 5.1. Kayıt ve Giriş İşlemleri

ASP.NET Core Identity kullanılarak kullanıcı kayıt, giriş, çıkış ve rol tabanlı yetkilendirme işlemleri gerçekleştirilmektedir.

**Kayıt Ekranı**

![Kayıt Ekranı](docs/screenshots/register.png)

**Giriş Ekranı**

![Giriş Ekranı](docs/screenshots/login.png)

### 5.2. Admin İşlemleri

Admin kullanıcısı aşağıdaki işlemleri gerçekleştirebilir:

- Klinik hizmetlerini yönetme.
- Veteriner hesaplarını oluşturma ve düzenleme.
- Veterinerlere hizmet atama.
- Klinik ve veteriner çalışma saatlerini yönetme.
- Randevu taleplerini inceleme, onaylama ve reddetme.
- Uygun durumdaki randevuları iptal etme.
- Aşı kayıtlarını yönetme.

**Yönetim Paneli**

![Yönetim Paneli](docs/screenshots/admin-dashboard.png)

**Klinik Hizmetleri**

![Klinik Hizmetleri](docs/screenshots/admin-services.png)

**Veteriner Yönetimi**

![Veteriner Yönetimi](docs/screenshots/admin-veterinarians.png)

**Veteriner Çalışma Saatleri**

![Veteriner Çalışma Saatleri](docs/screenshots/admin-vet-hours.png)

**Klinik Çalışma Saatleri**

![Klinik Çalışma Saatleri](docs/screenshots/admin-clinic-hours.png)

**Randevu Yönetimi**

![Randevu Yönetimi](docs/screenshots/admin-appointments.png)

**Aşı Kayıtları**

![Aşı Kayıtları](docs/screenshots/admin-vaccinations-records.png)

### 5.3. Member (Hayvan Sahibi) İşlemleri

Member kullanıcısı aşağıdaki işlemleri gerçekleştirebilir:

- Birden fazla evcil hayvan kaydetme.
- Hayvan bilgilerini düzenleme ve fotoğraf yükleme.
- Hizmet, veteriner, tarih ve saat seçerek randevu oluşturma.
- Uygun durumdaki randevuları düzenleme ve iptal etme.
- Kendi hayvanlarının muayene ve aşı geçmişini görüntüleme.

**Evcil Hayvan Yönetimi**

![Hayvanlarım](docs/screenshots/member-pets.png)

**Randevu Oluşturma**

![Randevu Oluşturma](docs/screenshots/member-booking-create.png)

**Randevu İşlemleri**

![Randevu İşlemleri](docs/screenshots/member-booking.png)

**Sağlık ve Aşı Geçmişi**

![Sağlık Geçmişi](docs/screenshots/member-health-history.png)

### 5.4. Veterinarian (Veteriner) İşlemleri

Veteriner kullanıcısı aşağıdaki işlemleri gerçekleştirebilir:

- Kendisine atanmış randevuları görüntüleme.
- Randevu taleplerini onaylama ve reddetme.
- Muayene notu girme ve uygun randevuları tamamlama.
- Yetkisi kapsamındaki hayvanların aşı kayıtlarını yönetme.

**Veteriner Randevu Yönetimi**

![Veteriner Randevu Yönetimi](docs/screenshots/vet-appointments.png)

**Veteriner Aşı Yönetimi**

![Veteriner Aşı Yönetimi](docs/screenshots/vet-vaccinations.png)

## 6. Temel İş Kuralları ve Güvenlik

Randevu oluşturulurken aşağıdaki kontroller yapılmaktadır:

- Hayvanın işlem yapan üyeye ait olması.
- Hayvanın, hizmetin ve veterinerin aktif olması.
- Veterinerin seçilen hizmeti verebilmesi.
- Randevu tarihinin geçmişte olmaması.
- Randevunun klinik ve veteriner çalışma saatlerine uygun olması.
- Hizmet süresinin çalışma saatlerini aşmaması.
- Veteriner veya hayvan açısından randevu çakışmasının bulunmaması.

Randevu oluşturulduğu andaki hizmet süresi ve ücreti randevu kaydında ayrıca saklanmaktadır.

### Randevu Durumları

| Durum | Açıklama |
|---|---|
| Pending | Onay bekliyor |
| Approved | Onaylandı |
| Rejected | Reddedildi |
| Completed | Tamamlandı |
| Cancelled | İptal edildi |

Yeni randevular Pending durumunda oluşturulmaktadır. Durum değişiklikleri kullanıcının rolüne, randevu tarihine ve mevcut randevu durumuna göre kontrol edilmektedir.

### Güvenlik Önlemleri

- ASP.NET Core Identity ile kimlik doğrulama.
- Rol tabanlı yetkilendirme.
- Hayvan ve randevu kayıtlarında kullanıcı sahipliği kontrolü.
- Antiforgery token kullanımı.
- İstemci ve sunucu tarafında veri doğrulama.
- Overposting işlemlerine karşı sınırlı model binding.
- Randevu oluşturma ve düzenleme işlemlerinde Serializable transaction kullanımı.
- Parolaların hash olarak saklanması.
- Hassas yapılandırma bilgilerinin User Secrets üzerinden yönetilmesi.
- Fotoğraf yüklemelerinde dosya boyutu, uzantısı ve dosya imzası kontrolü.

## 7. REST API

Uygulamada LINQ sorguları ve DTO sınıfları kullanılarak REST API uçları oluşturulmuştur. API yanıtları JSON formatında sunulmaktadır.

### 7.1. REST API Uçları

| HTTP Metodu | Endpoint | Açıklama |
|---|---|---|
| GET | /api/services | Aktif klinik hizmetlerini listeler |
| GET | /api/services/{id} | Belirli bir hizmeti getirir |
| GET | /api/services/{id}/veterinarians | Hizmeti verebilen aktif veterinerleri listeler |
| GET | /api/appointments | Üyenin kendi randevularını listeler |
| GET | /api/appointments/{id} | Üyenin belirli bir randevusunu getirir |
| POST | /api/appointments | Yeni randevu oluşturur |

Randevu API uçlarına erişim Member rolü ile sınırlandırılmıştır.

### 7.2. Örnek GET İsteği ve Cevabı

**İstek:**

    GET /api/services

**HTTP Durum Kodu:**

    200 OK

**Örnek JSON Cevabı (kısaltılmış):**

    [
      {
        "id": 1,
        "name": "Genel Muayene",
        "durationMinutes": 30,
        "price": 500
      },
      {
        "id": 2,
        "name": "Aşı Uygulaması",
        "durationMinutes": 15,
        "price": 750
      }
    ]

![REST API GET İsteği](docs/screenshots/api-get-services.png)

### 7.3. Örnek POST İsteği

**İstek:**

    POST /api/appointments
    Content-Type: application/json

**Örnek JSON İstek Gövdesi:**

    {
      "petId": 1,
      "serviceId": 1,
      "veterinarianId": 1,
      "startDateTime": "2026-12-14T10:00:00"
    }

İstek içerisindeki ID ve tarih değerleri mevcut veritabanı kayıtlarına ve veteriner müsaitliğine göre belirlenmelidir.

Başarılı randevu oluşturma işlemi sonucunda HTTP 201 Created durum kodu ve oluşturulan randevuya ilişkin bilgiler döndürülmektedir.

POST işlemi için geçerli Member oturumu ve antiforgery token gerekmektedir.

![REST API POST İsteği ve Cevabı](docs/screenshots/api-post-appointment.png)

### 7.4. Geçersiz İstek Örneği

Mevcut bir randevuyla çakışan yeni bir randevu isteği sistem tarafından reddedilmektedir. Bu durumda HTTP 400 Bad Request durum kodu ve ilgili hata mesajı döndürülmektedir.

![REST API Hatalı İstek](docs/screenshots/api-validation.png)

### 7.5. Kullanılan HTTP Durum Kodları

| Durum Kodu | Açıklama |
|---|---|
| 200 OK | Başarılı sorgulama |
| 201 Created | Başarılı kayıt oluşturma |
| 400 Bad Request | Geçersiz istek |
| 404 Not Found | Kaydın bulunamaması veya kullanıcıya ait olmaması |

REST API ayrıca MVC randevu oluşturma ekranında seçilen hizmete göre veteriner listesinin dinamik olarak güncellenmesi amacıyla kullanılmaktadır. Bu işlem JavaScript, jQuery ve AJAX aracılığıyla gerçekleştirilmektedir.

## 8. Model Context Protocol (MCP)

Projede resmî MCP C# SDK kullanılarak Streamable HTTP transport destekli bir MCP sunucusu geliştirilmiştir.

MCP sunucusu, yetkilendirilmiş istemcilerin uygulamanın belirli işlevlerine erişebilmesini sağlamaktadır.

**MCP Endpoint:**

    /mcp

**Yerel geliştirme adresi:**

    https://localhost:7087/mcp

### 8.1. MCP Araçları

| Araç Adı | Parametreler | Görevi |
|---|---|---|
| get_my_pets | Yok | Üyeye ait aktif hayvanları listeler |
| get_clinic_services | Yok | Aktif klinik hizmetlerini listeler |
| get_vaccination_schedule | petName | Hayvanın aşı geçmişini ve sonraki doz tarihlerini getirir |
| get_available_slots | petId, serviceId, date | Uygun randevu saatlerini sorgular |
| create_appointment | petId, serviceId, veterinarianId, startDateTime | Yeni randevu oluşturur |

MCP araçları MCP Inspector istemcisi kullanılarak test edilmiştir.

**MCP Araç Listesi**

![MCP Araçları](docs/screenshots/mcp-tools-list.png)

### 8.2. get_my_pets

Kimliği doğrulanmış üyeye ait aktif evcil hayvanları listeler.

![MCP Hayvan Listesi](docs/screenshots/mcp-get-my-pets.png)

### 8.3. get_clinic_services

Aktif klinik hizmetlerini, hizmet sürelerini ve ücretlerini listeler.

![MCP Klinik Hizmetleri](docs/screenshots/mcp-get-clinic-services.png)

### 8.4. get_vaccination_schedule

Belirtilen hayvanın aşı geçmişini ve sonraki doz tarihlerini getirir. Kullanıcının yalnızca kendisine ait aktif hayvanların kayıtlarına erişmesine izin verilir.

Örnek parametre:

    {
      "petName": "Boncuk"
    }

![MCP Aşı Takvimi](docs/screenshots/mcp-get-vaccination-schedule.png)

### 8.5. get_available_slots

Belirtilen hayvan, hizmet ve tarih için uygun veteriner ve randevu saatlerini sorgular.

Klinik çalışma saatleri, veteriner müsaitliği, hizmet süresi ve mevcut randevu kayıtları dikkate alınmaktadır.

Örnek parametreler:

    {
      "petId": 1,
      "serviceId": 1,
      "date": "2026-12-14"
    }

![MCP Müsaitlik Sorgulama](docs/screenshots/mcp-get-available-slots.png)

### 8.6. create_appointment

Ortak AppointmentService sınıfındaki iş kurallarını kullanarak yeni bir randevu oluşturur. Başarılı işlem sonucunda randevu Pending durumunda kaydedilir.

Örnek parametreler:

    {
      "petId": 1,
      "serviceId": 1,
      "veterinarianId": 1,
      "startDateTime": "2026-12-14 10:00"
    }

![MCP Randevu Oluşturma](docs/screenshots/mcp-create-appointment.png)

Örnek MCP parametreleri mevcut kayıt ve müsaitlik durumuna göre değiştirilmelidir.

### 8.7. MCP Yetkilendirmesi

MCP araçlarının kullanılması için kimlik doğrulaması ve Member rolü gerekmektedir.

Yerel geliştirme ortamında, giriş yapmış üyeler için antiforgery korumalı bir endpoint üzerinden 30 dakika geçerli bearer token oluşturulmaktadır.

MCP işlemlerinde hayvan sahipliği ve ortak randevu iş kuralları kontrol edilmektedir.

Bu yetkilendirme yöntemi eğitim ve yerel gösterim amacıyla hazırlanmış olup üretim ortamına yönelik tam bir OAuth altyapısı değildir.

## 9. Projenin Kurulumu

### Gereksinimler

- .NET 10 SDK
- Visual Studio
- SQL Server
- Git
- MCP Inspector için Node.js ve npm

### 9.1. Projeyi Klonlama

    git clone https://github.com/alperen-ersoz/VeterinerKlinik.git

    cd VeterinerKlinik/VeterinerKlinik

### 9.2. Veritabanı Bağlantısı

appsettings.json dosyasındaki DefaultConnection bağlantı bilgisi kullanılacak SQL Server sunucusuna göre düzenlenmelidir.

### 9.3. Admin Hesabı

Admin hesap bilgileri güvenlik amacıyla kaynak koduna doğrudan yazılmamıştır. Yerel geliştirme ortamında User Secrets üzerinden tanımlanmaktadır.

    dotnet user-secrets set "AdminSettings:Email" "OGRENCI_NUMARASI@sakarya.edu.tr"

    dotnet user-secrets set "AdminSettings:Password" "DEMO_PAROLASI"

Hesap bilgileri ders kapsamında belirtilen Admin hesabı gereksinimlerine uygun şekilde girilmelidir.

### 9.4. Migration İşlemleri

Visual Studio Package Manager Console üzerinden aşağıdaki komut çalıştırılır:

    Update-Database

İlk çalıştırmada gerekli kullanıcı rolleri, yapılandırılmış Admin hesabı, varsayılan klinik, klinik hizmetleri ve çalışma saatleri oluşturulur.

### 9.5. Uygulamanın Başlatılması

Visual Studio üzerinden F5 ile uygulama Development ortamında başlatılabilir.

### 9.6. MCP Inspector Kurulumu ve Kullanımı

    npx @modelcontextprotocol/inspector@latest

Inspector üzerinden Streamable HTTP bağlantı türü seçilir. MCP sunucusunun adresi ve geçerli Member bearer token bilgisi girilerek araçlar kullanılabilir.

Yerel HTTPS sertifikasıyla ilgili bağlantı sorunu yaşanması durumunda geliştirme sertifikasının güvenilir olması sağlanmalıdır.

## 10. Test ve Sonuç

Geliştirme sürecinde kullanıcı kayıt ve giriş işlemleri, rol tabanlı erişim, CRUD işlemleri, randevu oluşturma, randevu çakışmaları, REST API istekleri ve MCP araçları test edilmiştir.

Ayrı bir test veritabanı kullanılarak migration işlemlerinin ve başlangıç verilerinin sıfırdan oluşturulabildiği kontrol edilmiştir.

Sonuç olarak ASP.NET Core MVC tabanlı bir veteriner kliniği yönetim uygulaması geliştirilmiş, uygulamaya REST API ve MCP desteği eklenmiştir. Ortak servis katmanı kullanılarak farklı erişim yöntemlerinde temel iş kurallarının tutarlı biçimde uygulanması amaçlanmıştır.

Proje Web Programlama dersi kapsamında eğitim amacıyla geliştirilmiştir.