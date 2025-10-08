🧩 ASP.NET Core Empty – MVC Yapılandırma Pratiği
🎯 Proje Amacı

Bu projede, ASP.NET Core Empty şablonu kullanılarak oluşturulan bir uygulama üzerinde MVC (Model-View-Controller) mimarisine uygun yapı kurulmuştur.
Amaç, temel ASP.NET Core bileşenlerini tanımak ve uygulamanın nasıl yapılandırıldığını öğrenmektir.

📁 Proje Yapısı
MyMvcApp/
│
├── Controllers/
│   └── HomeController.cs
│
├── Models/
│   └── Message.cs
│
├── Views/
│   └── Home/
│       └── Index.cshtml
│
├── wwwroot/
│   └── css/
│       └── style.css
│
├── Program.cs
└── MyMvcApp.csproj

⚙️ Yapılandırmalar
1. MVC Servislerinin Eklenmesi

Program.cs içinde:

builder.Services.AddControllersWithViews();


➡️ Uygulamaya Controller ve View desteği eklenir.

2. Statik Dosyaların Kullanımı
app.UseStaticFiles();


➡️ wwwroot klasöründeki CSS, JS, görseller gibi statik içeriklerin erişilebilir olmasını sağlar.

3. Routing (Yönlendirme) Ayarları
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);


➡️ Tarayıcıdan gelen isteklerin ilgili Controller ve Action’a yönlendirilmesini sağlar.
➡️ Varsayılan olarak / isteği HomeController → Index() metoduna gider.

🧱 MVC Katmanları
Katman	Görevi	Dosya Örneği
Model	Verileri temsil eder ve View’a taşır	Models/Message.cs
View	Kullanıcıya gösterilen arayüzdür	Views/Home/Index.cshtml
Controller	İstekleri karşılar, Model ve View arasında köprü kurar	Controllers/HomeController.cs
💡 Temel Kavramlar
Kavram	Açıklama
Controller	İstekleri karşılayan sınıflardır (örneğin HomeController).
Action	Controller içindeki metotlardır. İsteklere yanıt döner.
Model	Veriyi temsil eder. Controller ile View arasında veri taşır.
View	Kullanıcıya sunulan HTML sayfasıdır.
Razor	C# kodlarını HTML içerisine gömmemizi sağlayan şablon motorudur.
RazorView	Razor motoru tarafından derlenen View nesnesidir.
wwwroot	Statik dosyaların (CSS, JS, resim) tutulduğu klasördür.
builder.Build()	Uygulama bileşenlerini oluşturur, konfigürasyonu tamamlar.
app.Run()	Uygulamayı başlatır ve gelen istekleri dinler.
🚀 Projeyi Çalıştırma
1️⃣ Terminalden (VS Code veya PowerShell)
dotnet run

2️⃣ Tarayıcıdan

Aşağıdaki adreslerden birini aç:

http://localhost:5000


veya

https://localhost:5001


➡️ Ekranda şu yazıyı görmelisin:

ASP.NET Core MVC Uygulamasına Hoş Geldiniz!

🧩 Ek Bilgi

Bu proje, ASP.NET Core Empty Template ile başlanmış olup tamamen manuel olarak MVC yapısına dönüştürülmüştür.
Tüm yapılandırmalar Program.cs dosyası içinde gerçekleştirilmiştir.
