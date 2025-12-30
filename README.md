# MedMapTR Frontend

MedMapTR Frontend, MedMapTR arka ucu ile haberlesen bir ASP.NET Core MVC arayuzudur. Ana sayfada bolumler ve alt bolumler listelenir; veriler HTTP uzerinden arka uctan cekilir.

## Ozellikler

- Bolum ve alt bolum listesini backend API'den getirir
- MVC tabanli sunucu tarafli sayfalar
- Backend temel adresi ortam degiskeni veya `appsettings.json` ile ayarlanir

## Gereksinimler

- .NET SDK (proje ile uyumlu surum)
- Calisan MedMapTR backend servisi

## Kurulum

```bash
dotnet restore
```

## Calistirma

```bash
dotnet run
```

Tarayicidan `https://localhost:5001` veya konsolda gorunen adres ile erisebilirsiniz.

## Yapilandirma

Backend API adresi iki sekilde belirlenebilir:

1) `appsettings.json`
```json
"Backend": {
  "BaseUrl": "http://localhost:5066"
}
```

2) Ortam degiskeni
```bash
BACKEND_BASE_URL=http://localhost:5066
```

Ortam degiskeni ayarlandiginda `appsettings.json` degerinin uzerine yazar.

## Proje Yapisi (kisa)

- `Controllers/`: MVC controller'lari
- `Views/`: Razor gorunumleri
- `Services/`: Backend API istemcisi
- `Models/`: Veri modelleri

