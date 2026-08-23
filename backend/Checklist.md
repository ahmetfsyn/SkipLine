## 💎 1. Domain Katmanı (Core / DDD)

- [x] **Sıfır Bağımlılık (Zero External Dependencies):** Katmanda EF Core, ASP.NET Core veya 3. parti paket bulunmamalı (sadece saf C#).
- [x] **Custom Domain Exceptions:** İş kuralı ihlallerinde jenerik `Exception` yerine `DomainException` tabanlı özel hatalar (`DuplicateProductNameException` vb.) fırlatılmalı.
- [x] **Rich Domain Model:** Entity'ler public setter içermemeli, state değişimleri kapsüllenmiş (encapsulated) metotlar ve guard clause'lar üzerinden yapılmalı.
- [ ] **Strongly-Typed IDs / Value Objects:** İlkel tipler (`Guid`, `int`) yerine `ProductId`, `Money`, `Barcode` gibi Value Object'ler kullanılmalı.
- [ ] **Domain Events:** Entity durum değişikliklerinde yan etkileri (side-effects) tetiklemek için `IDomainEvent` yapısı ve event toplama mekanizması hazır olmalı.

---

## 🧠 2. Application Katmanı (CQRS & Application Rules)

- [x] **CQRS Ayrımı:** `Commands` (yazma/değiştirme) ve `Queries` (okuma) net bir şekilde ayrılmalı.
- [x] **DTO İzolasyonu:** Domain entity'leri dışarıya asla doğrudan dönülmemeli; `ProductDto` veya `CreateProductResponse` gibi DTO'lar kullanılmalı.
- [x] **Arayüz Soyutlamaları (Abstractions):** `IProductRepository`, `ICurrentUserService`, `IDateTimeProvider` gibi dış dünya bağımlılıklarının arayüzleri burada tanımlanmalı.
- [x] **CancellationToken Desteği:** Tüm asenkron `IRequestHandler` metotları `CancellationToken` parametresini almalı ve alt katmanlara iletmeli.
- [ ] **Validation Pipeline:** `FluentValidation` kuralları MediatR `IPipelineBehavior` ile otomatize edilmeli (Handler içine manuel `if (invalid)` yazılmamalı).
- [ ] **Cross-Cutting Pipeline Behaviors:** MediatR hattına Logging, Performance Monitoring (yavaş çalışan handler'ları tespit) ve Transaction behavior'ları eklenmeli.
- [ ] **Integration Event Contracts:** Diğer mikroservislerin (Cart, Payment vb.) dinleyebileceği event sözleşmeleri (Contracts) izolasyonu sağlanmalı.

---

## 🧱 3. Infrastructure Katmanı (Persistence & Messaging)

- [x] **EF Core Configurations:** Entity konfigürasyonları `DbContext.OnModelCreating` yerine `IEntityTypeConfiguration<T>` sınıflarına ayrılmalı.
- [x] **AsNoTracking Stratejisi:** Read-only (Query) işlemlerinde `.AsNoTracking()` kullanılmalı.
- [x] **Modüler DI Kaydı:** Servisler `AddInfrastructureServices()` gibi bir extension method ile kaydedilmeli.
- [ ] **Performanslı İndeksleme:** Veritabanında sık sorgulanan (`Barcode`, `Name`, `CreatedDate` vb.) alanlara SQL index'leri eklenmeli.
- [ ] **Transactional Outbox Pattern:** Domain Event'lerin mesaj kuyruğuna (RabbitMQ/Kafka) veri kaybı olmadan aktarılması için Outbox tablosu ve arkaplan işlemcisi (`BackgroundService`) kurulmalı.
- [ ] **Resiliency (Dayanıklılık):** Veritabanı ve dış servis bağlantılarına retry politikaları (`EnableRetryOnFailure` veya Polly) eklenmeli.
- [ ] **Audit & Soft Delete:** `CreatedAt`, `CreatedBy`, `IsDeleted` gibi alanlar EF Core Interceptor seviyesinde otomatik doldurulmalı.

---

## 🚀 4. API Katmanı (Presentation & Gateway Readiness)

- [x] **Global Exception Handling:** `IExceptionHandler` ile RFC 7807 (`ProblemDetails`) formatında merkezi ve güvenli hata yanıtı dönülmeli.
- [x] **Dinamik Sorgulama:** Listeleme endpoint'lerinde gereksiz bellek yükünü önlemek için sayfalama (pagination) ve filtreleme kullanılmalı.
- [x] **Rate Limiting:** DDoS ve spam istekleri engellemek için IP/User bazlı rate limit politikası tanımlanmalı.
- [ ] **CORS Politikası:** Sadece izin verilen güvenli origin'lere (`Next.js`, `Expo` vb.) erişim izni verilmeli (`AllowAnyOrigin` canlıda kullanılmamalı).
- [ ] **Health Checks:** Veritabanı, Redis ve mesaj kuyruğunun anlık durumunu izleyen `/health/live` ve `/health/ready` endpoint'leri sunulmalı.
- [ ] **API Versioning:** İleride breaking-change güncellemesi yapabilmek için `/api/v1/products` gibi sürümlendirme eklenmeli.
- [ ] **Yetkilendirme & Idempotency:** Scope/Permission bazlı yetkilendirme (OAuth2/JWT) ve yinelenen istekleri engellemek için `Idempotency-Key` başlık kontrolü eklenmeli.
- [ ] **OpenAPI / Scalar Dokümantasyonu:** Diğer ekipler ve servis entegrasyonları için canlı API şeması sunulmalı.

---

## ⚙️ 5. Distributed Systems, DevOps & Testing

- [ ] **Distributed Caching (Redis):** Barkod sorguları gibi yüksek frekanslı okumalarda Redis cache ve veri değiştiğinde invalidate eden mekanizma (`HybridCache`) kurgulanmalı.
- [ ] **Structured Logging & OpenTelemetry:** Tüm loglar `TraceId` / `CorrelationId` içermeli ve `Seq` veya `OpenTelemetry` gibi merkezi bir yere akmalı.
- [ ] **Hassas Veri Güvenliği (Secrets Management):** Connection String ve API key'ler kodda tutulmamalı; Environment Variables veya Secret Manager üzerinden okunmalı.
- [ ] **Otomatize Testler:** Domain iş kuralları için Unit Test'ler (%100 kapsama) ve `Testcontainers` ile entegrasyon testleri yazılmalı.
- [ ] **Güvenli Migration & Seeding:** Canlıda `Database.Migrate()` çalıştırmak yerine CI/CD üzerinde SQL scripti üreten yapı ve varsayılan veri (seed) stratejisi kurulmalı.
- [ ] **Graceful Shutdown & Dockerization:** Uygulama kapanırken işlemlerin güvenle sonlanması sağlanmalı ve multi-stage, non-root kullanıcıya sahip `Dockerfile` hazırlanmalı.
