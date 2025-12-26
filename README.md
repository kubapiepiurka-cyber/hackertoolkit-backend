# 🔥 ADMIN PANEL - User Registration Monitor

## 📋 OPIS

Pełny system monitorowania rejestracji użytkowników z panelem admina pokazującym:
- ✅ Wszystkich zarejestrowanych użytkowników
- ✅ Adresy IP z których się rejestrowali
- ✅ Email i username
- ✅ Datę i czas rejestracji
- ✅ Statystyki (total users, dzisiejsze rejestracje, unique IPs)

## 🚀 JAK URUCHOMIĆ

### 1. Uruchom Backend API

```bash
cd AdminPanel
dotnet run
```

Backend będzie działał na: **http://localhost:5000**

### 2. Otwórz Admin Panel

Otwórz w przeglądarce:
```
http://localhost:5000/admin.html
```

### 3. Uruchom aplikację WPF

```bash
cd LoginApp
dotnet run
```

### 4. Zarejestruj użytkownika

- Otwórz aplikację WPF
- Kliknij "Register"
- Wpisz token: **token1**
- Wypełnij formularz
- Dane pojawią się AUTOMATYCZNIE w panelu admina!

## 🎯 FUNKCJE ADMIN PANEL

### 📊 Statystyki na żywo:
- Total Users
- Dzisiejsze rejestracje
- Unique IP addresses

### 🔍 Wyszukiwarka:
- Szukaj po username
- Szukaj po email
- Szukaj po IP

### 💾 Export:
- Eksportuj wszystkie dane do CSV
- Zawiera wszystkie dane + hasła

### 🔄 Auto-refresh:
- Panel odświeża się co 10 sekund automatycznie
- Możesz też kliknąć "REFRESH" ręcznie

## 📁 STRUKTURA PROJEKTU

```
AdminPanel/
├── Program.cs              # Backend API (ASP.NET)
├── AdminPanel.csproj       # Projekt .NET
├── users.json             # Baza danych (auto-generowana)
└── wwwroot/
    └── admin.html         # Frontend panel admina

LoginApp/
├── RegisterWindow.xaml.cs  # Modyfikowany - wysyła dane do API
└── ... (reszta plików)
```

## 🌐 API ENDPOINTS

### POST /api/register
Rejestracja nowego użytkownika
```json
{
  "Username": "test",
  "Email": "test@test.com",
  "Password": "password123",
  "IP": "192.168.1.1"
}
```

### POST /api/login
Logowanie użytkownika
```json
{
  "Username": "test",
  "Password": "password123",
  "IP": "192.168.1.1"
}
```

### GET /api/admin/users
Pobiera listę wszystkich użytkowników (dla panelu admina)

### GET /api/admin/stats
Pobiera statystyki (total users, dzisiejsze rejestracje)

## 💾 BAZA DANYCH

Dane są zapisywane w pliku `users.json`:
```json
[
  {
    "Username": "testuser",
    "Email": "test@test.com",
    "Password": "hashedpassword",
    "IP": "192.168.1.100",
    "RegisteredAt": "2024-01-15T10:30:00"
  }
]
```

## 🎨 WYGLĄD PANELU

- **Matrix Style** - zielony tekst na czarnym tle
- **Glowing Effects** - świecące animacje
- **Responsive** - działa na każdym ekranie
- **Real-time Updates** - automatyczne odświeżanie
- **Modern UI** - gradient backgrounds, hover effects

## 🔒 BEZPIECZEŃSTWO

⚠️ **To jest demo/narzędzie testowe:**
- Hasła są zapisywane w plain text (dla testów)
- Brak autentykacji admin panelu
- Brak HTTPS
- Brak rate limiting

**Dla produkcji:**
- Dodaj hashowanie haseł (bcrypt)
- Dodaj autentykację JWT
- Użyj HTTPS
- Dodaj rate limiting
- Użyj prawdziwej bazy danych (SQL Server / PostgreSQL)

## 🐛 TROUBLESHOOTING

### Backend nie startuje?
```bash
cd AdminPanel
dotnet restore
dotnet run
```

### Panel admina nie ładuje danych?
- Sprawdź czy backend działa na http://localhost:5000
- Otwórz Console (F12) w przeglądarce i sprawdź błędy
- Upewnij się że CORS jest włączony

### Aplikacja WPF nie wysyła danych?
- Backend musi działać PRZED uruchomieniem aplikacji
- Sprawdź czy port 5000 nie jest zajęty
- Dane są też zapisywane lokalnie (SQLite) jako backup

## 📞 TESTOWANIE

1. Uruchom backend: `cd AdminPanel && dotnet run`
2. Otwórz panel: http://localhost:5000/admin.html
3. Uruchom aplikację WPF: `cd LoginApp && dotnet run`
4. Zarejestruj kilku użytkowników (token: **token1**)
5. Zobacz jak dane pojawiają się w panelu admina!

## 🎯 FEATURES

✅ Real-time monitoring
✅ IP tracking
✅ Auto-refresh (10s)
✅ Search/Filter
✅ CSV Export
✅ Statistics
✅ Beautiful Matrix UI
✅ Zero configuration needed
✅ Works offline (local DB backup)

---

**Made with 💀 for educational purposes**
**Token: token1**
