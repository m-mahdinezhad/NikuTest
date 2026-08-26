

# Employee Management System

این پروژه یک سیستم توزیع‌شده و مقیاس‌پذیر برای مدیریت کارکنان است که بر پایه معماری **میکروسرویس**، اصول **طراحی دامنه-محور (DDD)** و **معماری پاک (Clean Architecture)** با استفاده از دات‌نت ۸ و پایگاه داده PostgreSQL پیاده‌سازی شده است.

---

## معماری پروژه

پروژه به ۳ میکروسرویس مستقل و کاملاً ایزوله تفکیک شده است که هر کدام از پایگاه داده مجزای خود استفاده می‌کنند:

1. **Identity Service:** مسئول مدیریت هویت و اطلاعات کاربران سیستم. این سرویس به عنوان یک سرور gRPC عمل می‌کند.
2. **Employee Service:** قلب تپنده بیزینس سیستم که اطلاعات استخدامی کارمندان را مدیریت می‌کند. این سرویس مجهز به کلاینت gRPC برای استعلام همگام از سرویس هویت و کلاینت gRPC برای ارسال اعلان به Notification Service است.
3. **Notification Service:** مسئول ثبت و لاگ اعلان‌ها. پس از ایجاد کارمند، Employee Service از طریق gRPC اعلان ارسال می‌کند. در صورت قطعی Notification Service، عملیات ثبت کارمند rollback نمی‌شود.

### لایه‌بندی Clean Architecture

هر میکروسرویس از معماری پاک پیروی می‌کند:

```
API (Presentation)  →  Application  →  Domain
       ↕
Infrastructure (implements Application interfaces)
```

| لایه | مسئولیت |
|------|---------|
| **Domain** | مدل‌های غنی، کپسوله‌سازی منطق بیزینس، بدون وابستگی خارجی |
| **Application** | سرویس‌های کاربردی، DTOها، FluentValidation، رابط‌های (Interfaces) Repository |
| **Infrastructure** | پیاده‌سازی Repository، EF Core DbContext، Migrations، کلاینت gRPC |
| **API** | Controllerها، Middleware، Swagger، ثبت gRPC Server |

### ارتباط بین سرویس‌ها

- **Employee → Identity:** gRPC برای بررسی وجود کاربر قبل از ایجاد کارمند
- **Employee → Notification:** gRPC برای ارسال اعلان پس از ایجاد کارمند (Fire-and-Forget با لاگ خطا)

---

## مستندات Swagger

پس از اجرای کانتینرها، مستندات آنلاین Swagger هر سه سرویس از طریق آدرس‌های زیر در مرورگر قابل دسترسی و تست هستند:

| سرویس | آدرس Swagger |
|-------|-------------|
| **Identity API** | [http://localhost:5001/swagger/index.html](http://localhost:5001/swagger/index.html) |
| **Employee API** | [http://localhost:5002/swagger/index.html](http://localhost:5002/swagger/index.html) |
| **Notification API** | [http://localhost:5003/swagger/index.html](http://localhost:5003/swagger/index.html) |

---

## API های سرویس‌ها

### Identity Service
| متد | مسیر | توضیحات |
|-----|------|---------|
| `POST` | `/api/Users` | ایجاد کاربر جدید |
| `GET` | `/api/Users/{id}` | دریافت اطلاعات کاربر |
| `GET` | `/api/Users?page=1&pageSize=10&search=` | لیست کاربران با صفحه‌بندی و جستجو |

### Employee Service
| متد | مسیر | توضیحات |
|-----|------|---------|
| `POST` | `/api/Employees` | ایجاد کارمند (با gRPC validation) |
| `GET` | `/api/Employees/{id}` | دریافت اطلاعات کارمند |
| `GET` | `/api/Employees?page=1&pageSize=10&department=&search=` | لیست کارکنان با صفحه‌بندی و فیلتر |
| `PUT` | `/api/Employees/{id}` | ویرایش اطلاعات کارمند |
| `PATCH` | `/api/Employees/{id}/preferences` | بروزرسانی Preferences (jsonb) |

### Notification Service
| متد | مسیر | توضیحات |
|-----|------|---------|
| `POST` | `/api/Notification` | ایجاد اعلان |
| `GET` | `/api/Notification/{id}` | دریافت اطلاعات اعلان |
| `GET` | `/api/Notification?page=1&pageSize=10&userId=` | لیست اعلان‌ها با صفحه‌بندی و فیلتر |

---

## نمونه پاسخ‌ها

### ایجاد کاربر (Response)
```json
{
  "success": true,
  "message": "کاربر با موفقیت ایجاد شد.",
  "data": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "fullName": "محمد مهدی‌نژاد",
    "mobile": "09123456789",
    "isActive": true
  }
}
```

### ایجاد کارمند (Response)
```json
{
  "id": "8f87a32d-3db9-4679-b13c-c9d2c676451a",
  "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "department": "توسعه نرم‌افزار",
  "position": "برنامه‌نویس ارشد دات‌نت",
  "employmentDate": "2026-08-23T10:45:00Z",
  "preferences": {
    "language": "fa",
    "theme": "dark",
    "receiveEmail": true,
    "receiveSms": false
  }
}
```

### خطای Validation
```json
[
  {
    "Property": "Mobile",
    "Error": "فرمت شماره موبایل نامعتبر است (باید ۱۱ رقم بوده و با ۰۹ شروع شود)."
  }
]
```

### لیست صفحه‌بندی شده (Pagination)
```json
{
  "data": [...],
  "totalCount": 25,
  "page": 1,
  "pageSize": 10
}
```

---

## اجرا

طبق صورت مسئله، پروژه کاملاً Dockerized است و بدون نیاز به نصب هیچ ابزار جانبی یا پایگاه داده محلی، تنها با دستور زیر قابل اجراست:

```bash
docker compose up --build
```

این دستور:
- ۳ پایگاه داده PostgreSQL مستقل ایجاد می‌کند
- اسکریپت مایگریشن‌ها را به طور خودکار اعمال می‌کند
- وب‌سرویس‌ها را روی پورت‌های ۵۰۰۱، ۵۰۰۲ و ۵۰۰۳ آماده کار می‌سازد

---

## تکنولوژی‌ها

| تکنولوژی | کاربرد |
|-----------|--------|
| ASP.NET Core 8 | وب‌سرویس‌ها |
| Entity Framework Core 8 | ORM و Migrations |
| PostgreSQL | پایگاه داده |
| gRPC | ارتباط بین سرویس‌ها |
| Docker / Docker Compose | Containerization |
| Swagger / Swashbuckle | مستندات API |
| FluentValidation | اعتبارسنجی ورودی‌ها |

---

## متغیرهای محیطی

| متغیر | توضیحات | نمونه |
|--------|---------|-------|
| `DB_CONNECTION_STRING` | رشته اتصال PostgreSQL | `Host=identity-db;Database=identity_service_db;Username=admin;Password=SecretPassword123` |
| `PORT` | پورت شنود سرویس | `5001` |
| `IDENTITY_GRPC_ADDRESS` | آدرس gRPC سرویس هویت | `http://identity-api:5001` |
| `NOTIFICATION_GRPC_ADDRESS` | آدرس gRPC سرویس اعلان | `http://notification-api:5003` |
