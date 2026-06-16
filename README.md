# 🐍 C# Windows Forms - Klasik Yılan Oyunu (Snake Game)

Bu proje, C# programlama dili ve Windows Forms arayüz kütüphanesi kullanılarak geliştirilmiş, nesne yönelimli programlama (OOP) mantığına dayalı klasik bir Yılan Oyunu simülasyonudur. Oyun; yılanın hareket mekaniği, yem yeme, skor takibi ve çarpışma algoritmalarını dinamik bir yapıda sunar.

---

## 🚀 Projenin Amacı ve Temel Özellikleri

Geliştirilen bu masaüstü uygulaması, temel oyun programlama mantığını ve event-driven (olay güdümlü) programlamayı pekiştirmek amacıyla tasarlanmıştır:
* **Dinamik Yılan Hareketi:** Yılanın her bir gövde parçasının bir önceki parçanın koordinatlarını takip etmesini sağlayan dizi/liste tabanlı algoritma.
* **Akıllı Çarpışma Algılama (Collision Detection):** Yılanın kendi gövdesine veya ekran sınırlarına (30x20 karelik alan) çarpma durumunun anlık kontrolü.
* **Yem ve Büyüme Mekaniği:** Yem yendikçe yılanın kuyruğuna yeni bir parça eklenmesi ve skorun 10'ar puan artması.
* **Oyun Döngüsü (Game Loop):** `System.Windows.Forms.Timer` entegrasyonu ile ekranın saniyede belirli periyotlarla (`Invalidate()`) pürüzsüzce yeniden çizilmesi.

---

## 🛠️ Kullanılan Teknolojiler ve Yapılar

* **Dil:** C# (.NET)
* **Arayüz Tipi:** Windows Forms Application
* **Çizim Motoru:** GDI+ Graphics UI (`PaintEventArgs` ve `Graphics.FillRectangle` / `FillEllipse`)

### 💡 Kod İçerisindeki Önemli Yapılar

1. **`Circle` Sınıfı:** Yılanın başı, gövde parçaları ve yem için `X` ve `Y` koordinatlarını tutan veri modeli.
2. **`Settings` Sınıfı:** Oyunun hız, boyut, skor ve oyun bitti (`GameOver`) durumunu merkezi olarak yöneten statik yapılı ayar sınıfı.
3. **Kuyruk Takip Algoritması:** `MoveSnake` fonksiyonu içerisindeki ters döngü (`for (int i = Snake.Count - 1; i >= 0; i--)`) sayesinde yılanın gövdesi, başın hareketini bozmadan gerçekçi bir şekilde takip eder.

---

## 🕹️ Oyun Kontrolleri

Oyunu yönlendirmek oldukça basittir:
* **Yön Tuşları (← ↑ ↓ →):** Yılanı harita üzerinde hareket ettirir.
* *Not: Yılanın kendi üzerine doğrudan geri dönmesi (örneğin sağa giderken sola basılması) mantıksal kontrolle engellenmiştir.*

---

