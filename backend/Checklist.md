Clean Architecture, DDD ve CQRS prensiplerine uygun, **Production (Canlı)** ortamına çıkmaya hazır bir .NET Web API için katman bazlı kontrol listesi:

---

## 💎 1. Domain Katmanı (Core)

- [x] **Sıfır Bağımlılık (Zero External Dependencies):** Katmanda EF Core, ASP.NET Core veya 3. parti paket bulunmamalı (sadece saf C#).
- [ ] **Rich Domain Model:** Entity'ler public setter içermemeli, state değişimleri kapsüllenmiş (encapsulated) metotlar ve guard clause'lar üzerinden yapılmalı.
- [ ] **Strongly-Typed IDs / Value Objects:** İlkel tipler (`Guid`, `int`) yerine `ProductId`, `Money` gibi Value Object'ler kullanılmalı.
- [x] **Custom Domain Exceptions:** İş kuralı ihlallerinde jenerik `Exception` yerine `DomainException` tabanlı özel hatalar (`DuplicateProductNameException` vb.) fırlatılmalı.
- [ ] **Domain Events:** Entity durum değişikliklerinde yan etkileri (side-effects) tetiklemek için `IDomainEvent` yapısı hazır olmalı.

---

## 🧠 2. Application Katmanı (CQRS & Business Rules)

- [x] **CQRS Ayrımı:** `Commands` (yazma/değiştirme) ve `Queries` (okuma) net bir şekilde ayrılmalı.
- [x] **DTO İzolasyonu:** Domain entity'leri dışarıya asla doğrudan dönülmemeli; `ProductDto` veya `CreateProductResponse` gibi DTO'lar kullanılmalı.
- [ ] **Validation Pipeline:** `FluentValidation` kuralları MediatR `IPipelineBehavior` ile otomatize edilmeli (Handler içine manuel `if (invalid)` yazılmamalı).
- [ ] **Cross-Cutting Pipeline Behaviors:** MediatR hattına Logging, Performance Monitoring (yavaş çalışan handler'ları tespit) ve Validation behavior'ları eklenmeli.
- [x] **Arayüz Soyutlamaları (Abstractions):** `IProductRepository`, `ICurrentUserService`, `IDateTimeProvider` gibi dış dünya bağımlılıklarının arayüzleri burada tanımlanmalı.
- [x] **CancellationToken Desteği:** Tüm asenkron `IRequestHandler` metotları `CancellationToken` parametresini almalı ve alt katmanlara iletmeli.

---

## 🧱 3. Infrastructure Katmanı (Persistence & External Services)

- [x] **EF Core Configurations:** Entity konfigürasyonları `DbContext.OnModelCreating` yerine `IEntityTypeConfiguration<T>` sınıflarına ayrılmalı.
- [ ] **Performanslı İndeksleme:** Veritabanında sık sorgulanan (`Foreign Key`, `Name`, `CreatedDate` vb.) alanlara SQL index'leri eklenmeli.
- [x] **AsNoTracking Stratejisi:** Read-only (Query) işlemlerinde `.AsNoTracking()` kullanılmalı.
- [ ] **Resiliency (Dayanıklılık):** Veritabanı ve dış servis bağlantılarına retry politikaları (`EnableRetryOnFailure` veya Polly) eklenmeli.
- [ ] **Audit & Soft Delete:** `CreatedAt`, `CreatedBy`, `IsDeleted` gibi alanlar EF Core `ChangeTracker` veya Interceptor seviyesinde otomatik doldurulmalı.
- [x] **Modüler DI Kaydı:** Servisler `AddInfrastructureServices()` gibi bir extension method ile kaydedilmeli.

---

## 🚀 4. API Katmanı (Presentation & Minimal APIs)

- [x] **Global Exception Handling:** `IExceptionHandler` ile RFC 7807 (`ProblemDetails`) formatında merkezi ve güvenli hata yanıtı dönülmeli.
- [x] **Dinamik Sorgulama:** Listeleme endpoint'lerinde gereksiz bellek yükünü önlemek için OData veya `IQueryable` filtreleme kullanılmalı.
- [x] **Rate Limiting:** DDoS ve spam istekleri engellemek için IP/User bazlı rate limit politikası tanımlanmalı.
- [ ] **CORS Politikası:** Sadece izin verilen güvenli origin'lere (`Next.js`, `Expo` vb.) erişim izni verilmeli (`AllowAnyOrigin` canlıya alınmamalı).
- [ ] **Health Checks:** Veritabanı, Redis ve dış bağımlılıkların anlık durumunu izleyen `/health/live` ve `/health/ready` endpoint'leri sunulmalı.
- [ ] **API Versioning:** İleride breaking-change güncellemesi yapabilmek için `/api/v1/products` gibi sürümlendirme eklenmeli.

---

## ⚙️ 5. Prod / Cross-Cutting Concerns (DevOps & Güvenlik)

- [ ] **Structured Logging & Serilog:** Tüm loglar `TraceId` / `CorrelationId` içermeli ve `Seq`, `Elasticsearch` veya `OpenTelemetry` gibi merkezi bir yere akmalı.
- [ ] **Hassas Veri Güvenliği (Secrets Management):** Connection String ve API key'ler kodda tutulmamalı; Environment Variables veya Secret Manager üzerinden okunmalı.
- [ ] **Graceful Shutdown:** Uygulama kapanırken devam eden HTTP isteklerinin ve veritabanı işlemlerinin güvenle sonlanması sağlanmalı.
- [ ] **Containerization (Docker):** `Dockerfile` multi-stage build mimarisine sahip olmalı ve container root olmayan (non-root) bir kullanıcı ile çalıştırılmalı.
