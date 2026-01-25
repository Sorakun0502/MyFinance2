# 🏦 MyFinance - Personal Finance Management Application

Eine WPF-Desktop-Anwendung zur Verwaltung persönlicher Finanzen mit Fokus auf Sparziele und Transaktionsverwaltung.

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-blue)
![WPF](https://img.shields.io/badge/WPF-Windows%20Presentation%20Foundation-purple)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Database-336791)
![Material Design](https://img.shields.io/badge/Material%20Design-UI-00BCD4)

---

## 📋 Über das Projekt

MyFinance wurde im Rahmen unserer Ausbildung entwickelt, um praktische Kenntnisse in der Entwicklung von Desktop-Anwendungen zu demonstrieren. 

**Projektziel:** Eine vollständig funktionsfähige Finanzmanagement-Anwendung zu schaffen, die alle wichtigen Finanzdaten auf einen Blick griffbereit macht. Die Anwendung ermöglicht es Nutzern:

- 📊 **Vollständige Finanzübersicht** - Alle Finanzen auf einen Blick: Hauptkonto, Sparkonten und Transaktionen
- 💰 **Fixkostenverwaltung** - Monatliche wiederkehrende Kosten erfassen und verwalten
- 🎯 **Sparziele setzen und verfolgen** - Fortschrittsverfolgung mit visuellen Indikatoren
- 💸 **Intelligente Buchungen** - Transaktionen erfassen mit automatischer Kontenverwaltung
- 🔄 **Interne Transfers** - Gelder zwischen Hauptkonto und Sparzielen transferieren
- 📄 **Monatliche PDF-Reports** - Automatische Generierung von Finanzberichten mit Diagrammen und Transaktionsübersichten

Das Herzstück der Anwendung ist die nahtlose Integration von Hauptkonto und Sparzielen: Bei einer Einzahlung in ein Sparziel wird der Betrag automatisch vom Hauptkonto abgebucht und dem entsprechenden Sparkonto gutgeschrieben, wodurch eine realitätsnahe Finanzverwaltung gewährleistet wird.

> **⚠️ Hinweis:** Dieses Projekt entstand während meiner Lernphase. Es wurde bewusst mit **Code-Behind** entwickelt, da das MVVM-Pattern zum Zeitpunkt der Entwicklung noch nicht im Unterricht behandelt wurde. Als Lernender habe ich mich für eine Architektur entschieden, die ich vollständig verstehe und umsetzen kann, anstatt ein Pattern anzuwenden, mit dem ich noch nicht vertraut bin.
---

## ✨ Features

### 🎯 Kernfunktionen

<table>
<tr>
<td width="50%">

**💰 Finanzübersicht & Dashboard**
- ✅ Zentrales Dashboard mit Kontostand
- ✅ Übersicht aller Transaktionen
- ✅ Top-5-Sparziele auf einen Blick
- ✅ Echtzeit-Finanzstatistiken
- ✅ Einnahmen vs. Ausgaben Tracking

**📊 Intelligente Buchungsverwaltung**
- ✅ Einnahmen und Ausgaben erfassen
- ✅ Detaillierte Transaktionshistorie
- ✅ Suchfunktion nach Sender/Empfänger
- ✅ Filterung nach Datum
- ✅ Notizen für jede Transaktion
- ✅ Monatliche Statistiken

</td>
<td width="50%">

**🎯 Sparziel-Management**
- ✅ Unbegrenzt Sparziele erstellen
- ✅ Visuelle Fortschrittsanzeige mit ProgressBar
- ✅ Automatische Prozentberechnung
- ✅ Detailansicht mit vollständiger Historie
- ✅ Sparziele bearbeiten und löschen
- ✅ Transaktionsverlauf pro Sparziel

**🔄 Intelligente Kontoverwaltung**
- ✅ Automatischer Transfer: Hauptkonto ↔ Sparkonto
- ✅ Ein- und Auszahlungen auf Sparziele
- ✅ Validierung bei Auszahlungen (Guthabenprüfung)
- ✅ Warnungen bei großen Auszahlungen
- ✅ Automatische Bestandsaktualisierung

</td>
</tr>
</table>

### 📋 Erweiterte Funktionen

**💳 Fixkosten-Management** *(Geplant)*
- 📅 Monatliche wiederkehrende Kosten verwalten
- 🔔 Erinnerungen für fällige Zahlungen
- 📊 Fixkosten-Übersicht und Analyse

**📄 PDF-Report-System** *(Geplant)*
- 📈 Monatliche Finanzberichte generieren
- 📊 Diagramme und Charts (Einnahmen/Ausgaben)
- 📝 Vollständige Transaktionsliste
- 💾 Exportfunktion für Archivierung

**👤 Benutzerverwaltung**
- ✅ Sichere Registrierung und Login
- ✅ SHA-256 Passwort-Hashing
- ✅ Session-Management
- ✅ Login-Historie mit Zeitstempel
- ✅ Profilbild-Upload (Supabase Storage)
- ✅ Passwort ändern

### 🎨 Benutzeroberfläche
- ✨ Material Design UI-Komponenten
- 📱 Responsive Layout
- 🌈 Radialer Farbverlauf für moderne Optik
- 🔍 Intuitive Navigation
- ⚡ Schnelle Suchfunktionen
- 🎭 Hover-Effekte und Animationen
- 📊 Echtzeit-Datenaktualisierung

---

## 🛠️ Technologie-Stack

<table>
<tr>
<td width="33%">

### Frontend
- **WPF** (Windows Presentation Foundation)
- **XAML** für UI-Design
- **MaterialDesignThemes** für moderne UI-Komponenten

</td>
<td width="33%">

### Backend
- **C#** (.NET Framework 4.7.2)
- **Repository Pattern** für Datenzugriff
- **Code-Behind** für UI-Logik

</td>
<td width="33%">

### Datenbank
- **PostgreSQL** (via Supabase)
- **Npgsql** als ADO.NET Provider

</td>
</tr>
</table>

### 📁 Architektur und 📊 Projektstruktur
```
MyFinance/
├── 📂 Models/                    # Datenmodelle
│   ├── User.cs                   # Benutzermodell
│   ├── UserSession.cs            # Session-Management
│   ├── Transaction.cs            # Transaktionsmodell
│   ├── TransactionListItem.cs    # UI-Modell für Transaktionsliste
│   ├── Sparziel.cs              # Sparzielmodell
│   ├── BuchungSparziel.cs       # Buchungen für Sparziele
│   └── LoginHistoryItem.cs      # Login-Historie
│
├── 📂 Pages/                     # XAML-Seiten & Code-Behind
│   ├── MainWindowPage.xaml      # Dashboard
│   ├── FinancesPage.xaml        # Transaktionsübersicht
│   ├── SparPlaner.xaml          # Sparziel-Verwaltung
│   ├── SparzielDetailsPage.xaml # Sparziel-Details
│   ├── SparzielBearbeiten.xaml  # Sparziel bearbeiten
│   ├── NeuesSparzielPage.xaml   # Neues Sparziel erstellen
│   ├── BuchungSparzielEinzahlen.xaml # Ein-/Auszahlung auf Sparziel
│   ├── NeueBuchung.xaml         # Neue Transaktion
│   ├── ProfilePage.xaml         # Benutzerprofil
│   └── NullToVisibilityConverter.cs # UI-Converter
│
├── 📂 Repositories/              # Datenbankzugriff (Repository Pattern)
│   ├── DatabaseHelper.cs         # Zentrale Datenbankverbindung
│   ├── SupaBaseHelper.cs         # Supabase-Client-Helper
│   ├── UserRepository.cs         # Benutzerverwaltung
│   ├── TransactionRespitory.cs   # Transaktionsverwaltung
│   ├── SparzielRepository.cs     # Sparziel-CRUD
│   ├── BuchungSparzielRepository.cs # Sparziel-Buchungen
│   └── ProfilePicturesRepository.cs # Profilbild-Verwaltung
│
├── 📂 Services/                  # Business Logic Services
│   └── TransactionService.cs     # Transaktions-Service (Singleton)
│
├── 📂 Properties/                # Projektkonfiguration
│   ├── AssemblyInfo.cs
│   ├── Resources.resx
│   ├── Resources.Designer.cs
│   ├── Settings.settings
│   └── Settings.Designer.cs
│
├── 📄 MainWindow.xaml           # Hauptfenster
├── 📄 LoginScreen.xaml          # Login-/Registrierungsbildschirm
├── 📄 App.xaml                  # Application Entry Point
├── 📄 App.config                # Konfigurationsdatei
└── 📄 MyFinance.csproj          # Projektdatei
```
### 📐 Klassendiagramm
```mermaid
classDiagram
    %% ============================================
    %% MODELS LAYER
    %% ============================================
    namespace Models {
        class User {
            +int UserID
            +string UserName
            +DateTime RegisteredSince
            +DateTime LastLogin
            +decimal Balance
            +string ProfilePictureUrl
        }

        class UserSession {
            -User CurrentUser
            +int UserId
            +string UserName
            +DateTime RegisteredSince
            +DateTime LoginTime
            +string Os
            +Login(User user)
            +Logout()
            +GetSessionDuration() TimeSpan
        }

        class Transaction {
            +int TransactionId
            +int UserId
            +string ReceiverSender
            +decimal Amount
            +string Notes
            +DateTime Date
            +bool IsIncome
            +string Currency
            +string ColorCode
        }

        class Sparziel {
            +long SZ_ID
            +string Bezeichnung
            +decimal Betrag
            +decimal Aktuell
            +long User_ID
            +double Prozent
            +string FortschrittText
            +OnPropertyChanged(string propertyName)
        }

        class BuchungSparziel {
            +long B_ID
            +DateTime Datum
            +string Sparziel
            +decimal Betrag
            +string Typ
            +string Notiz
        }
    }

    %% ============================================
    %% DATA ACCESS LAYER
    %% ============================================
    namespace Repositories {
        class DatabaseHelper {
            -string ConnectionString
            +GetConnection() NpgsqlConnection
            +TestConnection() bool
        }

        class UserRepository {
            +ValidateLogin(username, password) bool
            +CreateUser(username, password) bool
            +GetUserByName(username) User
            +ChangePassword(userid, oldPwd, newPwd) bool
            +DeleteUser(userid) bool
            +GetAllLoginsByUserId(userId) List~DateTime~
            -HashPassword(password) string
        }

        class TransactionRespitory {
            +AddTransaction(...) bool
            +GetTransactionByUser(userid) List~Transaction~
            +SearchTransactionsByName(...) List~Transaction~
            +GetBalance(userid) decimal
            +GetExpanses(userid) decimal
            +GetIncome(userid) decimal
            +GetTransactionsByDate(...) List~Transaction~
        }

        class SparzielRepository {
            +AddSparziel(...) long
            +GetSparzielByUser(userid) List~Sparziel~
            +UpdateSparziel(...) bool
            +DeleteSparziel(sparzielId) bool
            +GetErstellungsdatum(sparzielId) DateTime?
            +GetLetzteEinzahlung(sparzielId) DateTime?
        }

        class BuchungSparzielRepository {
            +AddBuchung(...) long
            +GetBuchungenByUser(userId) List~BuchungSparziel~
            +GetBuchungenBySparziel(sparzielId) List~BuchungSparziel~
            +DeleteBuchung(buchungId) bool
        }

        class ProfilePicturesRepository {
            +UploadProfilePicture(...) Task~string~
            +GetProfilePictureUrl(userId) Task~string~
            +DeleteProfilePicture(userId) Task
        }
    }

    %% ============================================
    %% BUSINESS LOGIC LAYER
    %% ============================================
    namespace Services {
        class TransactionService {
            -TransactionRespitory _repository
            +ObservableCollection~Transaction~ Transactions
            +decimal Balance
            +decimal Income
            +decimal Expanse
            +LoadTransactions(userId)
            +AddTransaction(...) bool
            +FilterByDate(userId, date)
            +SearchByName(userId, searchText)
            +ResetFilters(userId)
            -CalculateStatistics()
        }
    }

    %% ============================================
    %% PRESENTATION LAYER
    %% ============================================
    namespace Pages {
        class MainWindowPage {
            -TransactionService transactionService
            +ObservableCollection~Transaction~ RecentTransactions
            +ObservableCollection~Sparziel~ TopFiveSparziel
            -LoadData()
            -NewBookingSave_Click()
        }

        class FinancesPage {
            -TransactionService _transactionService
            -LoadTransactions()
            -TransaktionenKalender_SelectedDatesChanged()
            -SuchTextBox_TextChanged()
        }

        class SparPlaner {
            +ObservableCollection~Sparziel~ SparzieleListe
            +ObservableCollection~BuchungSparziel~ BuchungsListe
            -SparzielRepository _sparzielRepository
            -BuchungSparzielRepository _buchungRepository
            -LadeSparziele()
            -LadeBuchungen()
        }

        class ProfilePage {
            -UserRepository _userRepo
            -ProfilePicturesRepository _profilePicturesRepo
            +ObservableCollection~LoginHistoryItem~ LoginHistory
            -LoadProfileData()
            -LoadLoginHistory()
        }
    }

    %% ============================================
    %% RELATIONSHIPS - Models
    %% ============================================
    UserSession --> User
    Transaction --> User
    Sparziel --> User
    BuchungSparziel --> Sparziel

    %% ============================================
    %% RELATIONSHIPS - Repositories use DatabaseHelper
    %% ============================================
    UserRepository ..> DatabaseHelper
    TransactionRespitory ..> DatabaseHelper
    SparzielRepository ..> DatabaseHelper
    BuchungSparzielRepository ..> DatabaseHelper
    ProfilePicturesRepository ..> DatabaseHelper

    %% ============================================
    %% RELATIONSHIPS - Services use Repositories
    %% ============================================
    TransactionService --> TransactionRespitory

    %% ============================================
    %% RELATIONSHIPS - Pages use Services/Repositories
    %% ============================================
    MainWindowPage --> TransactionService
    MainWindowPage --> SparzielRepository
    
    FinancesPage --> TransactionService
    
    SparPlaner --> SparzielRepository
    SparPlaner --> BuchungSparzielRepository
    
    ProfilePage --> UserRepository
    ProfilePage --> ProfilePicturesRepository
```
### 🗄️ Datenbank-Schema (ER-Diagramm)
```mermaid
erDiagram
    USERTABLE ||--o{ BUCHUNG : "hat"
    USERTABLE ||--o{ SPARZIELE : "besitzt"
    USERTABLE ||--o{ LOGIN_HISTORY : "protokolliert"
    SPARZIELE ||--o{ BUCHUNG : "zugeordnet"

    USERTABLE {
        bigint user_id PK "GENERATED ALWAYS AS IDENTITY"
        varchar username UK "NOT NULL, UNIQUE"
        varchar password "NOT NULL"
        timestamptz registered_since
        text profile_picture_url
        text profile_picture_path
    }

    BUCHUNG {
        bigint b_id PK "GENERATED ALWAYS AS IDENTITY"
        timestamp datum "NOT NULL"
        numeric betrag "NOT NULL"
        bigint user_id FK "NOT NULL"
        text sender_reciever "NOT NULL"
        text notiz "NULLABLE"
        bigint sz_id FK "NULLABLE"
    }

    SPARZIELE {
        bigint SZ_ID PK "GENERATED ALWAYS AS IDENTITY"
        varchar Bezeichnung "NOT NULL"
        numeric Betrag "NOT NULL"
        bigint user_id FK "NOT NULL"
        timestamp erstellt_am
    }

    LOGIN_HISTORY {
        bigint login_history_id PK "GENERATED ALWAYS AS IDENTITY"
        timestamptz login_timestamp "NOT NULL"
        bigint userid FK "NOT NULL"
    }
```
## 📊 Sequenzdiagramm

[Ordner Sequenzdiagramme](https://github.com/Sorakun0502/MyFinance/tree/master/Docs_MyFinance/Sequenzdiagramm)

## 📊 Datenbankstruktur-Übersicht

**Tabellen:**

| Tabelle | Beschreibung | Hauptbeziehungen |
|---------|--------------|------------------|
| `usertable` | Benutzerstammdaten mit Login-Informationen | Zentrale Tabelle, referenziert von allen anderen |
| `buchung` | Alle Transaktionen (Normal & Sparziel) | Gehört zu `user` und optional zu `sparziele` |
| `sparziele` | Sparziele der Benutzer | Gehört zu `user` |
| `login_history` | Protokollierung aller Login-Vorgänge | Gehört zu `user` |

**Beziehungen:**
- 🔗 **1:N** - Ein User kann viele Buchungen, Sparziele und Login-Einträge haben
- 🔗 **1:N** - Ein Sparziel kann viele Buchungen haben
- 📝 **Optional** - Eine Buchung kann (muss aber nicht) einem Sparziel zugeordnet sein

**Besonderheiten:**
- ✅ Alle Primary Keys sind `GENERATED ALWAYS AS IDENTITY` (Auto-Increment)
- ✅ `buchung.sz_id` ist nullable → Unterscheidung zwischen normalen Transaktionen und Sparziel-Buchungen
- ✅ Foreign Key Constraints sichern referentielle Integrität
- ✅ `username` hat UNIQUE Constraint
### 🏗️ Architektur-Übersicht

Die Anwendung folgt einer **3-Schicht-Architektur** mit klarer Trennung der Verantwortlichkeiten:

#### 📊 Layer-Struktur
```
┌─────────────────────────────────────────┐
│     PRESENTATION LAYER (Pages)          │
│  ┌──────────┐  ┌──────────┐            │
│  │MainWindow│  │ Finances │  etc...    │
│  └──────────┘  └──────────┘            │
└────────────────┬────────────────────────┘
                 │
┌────────────────▼────────────────────────┐
│   BUSINESS LOGIC LAYER (Services)       │
│  ┌─────────────────────────────┐        │
│  │   TransactionService        │        │
│  └─────────────────────────────┘        │
└────────────────┬────────────────────────┘
                 │
┌────────────────▼────────────────────────┐
│   DATA ACCESS LAYER (Repositories)      │
│  ┌──────────┐  ┌──────────┐            │
│  │   User   │  │Transaction│  etc...   │
│  │Repository│  │Repository │            │
│  └──────────┘  └──────────┘            │
└────────────────┬────────────────────────┘
                 │
┌────────────────▼────────────────────────┐
│        DATA LAYER (Database)            │
│         PostgreSQL (Supabase)           │
└─────────────────────────────────────────┘
```

**Design Patterns:**
- 🔄 **Repository Pattern** - Trennung von Geschäftslogik und Datenzugriff
- 🎯 **Singleton Pattern** - TransactionService für zentrale Transaktionsverwaltung
- 📊 **Observer Pattern** - INotifyPropertyChanged für UI-Updates
- 💾 **Session Management** - UserSession als statische Klasse für Benutzerverwaltung

**Datenfluss:**
1. **UI-Interaktion** → Page (Code-Behind)
2. **Page** → Service/Repository
3. **Repository** → DatabaseHelper → PostgreSQL
4. **Rückgabe** → Models → ObservableCollection → UI-Update

**Geplante Verbesserungen:**
- 🔨 **Service Layer Expansion** - Einführung von `SparzielService` und `UserService` zur weiteren Trennung von UI und Datenzugriff
- 📦 **Zentrale Business-Logik** - Migration von Geschäftslogik aus Pages in dedizierte Service-Klassen
---
## 🔒 Sicherheit

| Feature | Implementierung |
|---------|----------------|
| **Passwort-Hashing** | SHA-256 für sichere Passwortspeicherung |
| **SQL-Injection-Schutz** | Parametrisierte Queries |
| **Session-Management** | Sichere Benutzersessions |
| **Datenbankverbindung** | SSL-verschlüsselte Verbindung |

> **⚠️ Produktionshinweis:** Für produktive Umgebungen sollten zusätzliche Sicherheitsmaßnahmen wie Salting, Key-Stretching (z.B. PBKDF2, bcrypt) und verschlüsselte Konfigurationsdateien implementiert werden.

---
## 🚀 Installation & Setup

### Voraussetzungen
```
✅ Windows 10/11
✅ .NET Framework 4.7.2 oder höher
```

### Installation

#### 📦 Option 1: Fertige Anwendung (Empfohlen)

1. **Download der Release-Version**
   - Besuchen Sie die [Releases-Seite](https://github.com/Sorakun0502/MyFinance/releases)
   - Laden Sie die neueste Version herunter (z.B. `MyFinance-v1.0.0.zip`)

2. **Entpacken und Starten**
```
   📁 MyFinance-v1.0.0.zip entpacken
   📂 In den entpackten Ordner navigieren
   ▶️ MyFinance.exe starten
```

3. **Fertig!**
   - Die Datenbankverbindung ist bereits konfiguriert
   - Keine weitere Einrichtung erforderlich
   - Einfach registrieren und loslegen

---

#### 🔧 Option 2: Aus Quellcode kompilieren (Für Entwickler)

##### 1️⃣ Repository klonen
```bash
git clone https://github.com/Sorakun0502/MyFinance.git
cd MyFinance
```

##### 2️⃣ Datenbankverbindung konfigurieren

Öffnen Sie `Repositories/DatabaseHelper.cs` und passen Sie die Connection-String an:
```csharp
private static readonly string ConnectionString = 
    "Host=YOUR_HOST;Database=YOUR_DB;Username=YOUR_USER;Password=YOUR_PASSWORD;SSL Mode=Require;Trust Server Certificate=true;Timeout=30;";
```

##### 3️⃣ Datenbank-Schema erstellen

> **💡 Hinweis:** Wenn Sie die vorkonfigurierte Datenbank verwenden möchten, überspringen Sie diesen Schritt.

Führen Sie das folgende SQL-Schema aus:
```sql
-- Benutzertabelle
CREATE TABLE usertable (
    user_id SERIAL PRIMARY KEY,
    username VARCHAR(50) UNIQUE NOT NULL,
    password VARCHAR(255) NOT NULL,
    registered_since TIMESTAMP DEFAULT NOW()
);

-- Sparziele
CREATE TABLE sparziele (
    "SZ_ID" SERIAL PRIMARY KEY,
    "Bezeichnung" VARCHAR(100) NOT NULL,
    "Betrag" DECIMAL(10, 2) NOT NULL,
    user_id INTEGER REFERENCES usertable(user_id) ON DELETE CASCADE,
    erstellt_am TIMESTAMP DEFAULT NOW()
);

-- Buchungen
CREATE TABLE buchung (
    b_id SERIAL PRIMARY KEY,
    datum TIMESTAMP DEFAULT NOW(),
    betrag DECIMAL(10, 2) NOT NULL,
    user_id INTEGER REFERENCES usertable(user_id) ON DELETE CASCADE,
    sz_id INTEGER REFERENCES sparziele("SZ_ID") ON DELETE CASCADE,
    sender_reciever VARCHAR(100),
    notiz TEXT
);

-- Login-Historie
CREATE TABLE login_history (
    login_id SERIAL PRIMARY KEY,
    userid INTEGER REFERENCES usertable(user_id) ON DELETE CASCADE,
    login_timestamp TIMESTAMP DEFAULT NOW()
);
```

##### 4️⃣ Projekt kompilieren und starten

Öffnen Sie die Solution in Visual Studio und drücken Sie `F5` oder klicken Sie auf "Start".

---

## 💡 Verwendung

### Erste Schritte

#### 1. Registrierung
- Starten Sie die Anwendung
- Klicken Sie auf **"Registrieren"**
- Erstellen Sie einen Account

#### 2. Dashboard
- Nach dem Login sehen Sie Ihren **Kontostand**
- Letzte **Transaktionen** werden angezeigt
- **Top-Sparziele** sind auf der rechten Seite sichtbar

#### 3. Transaktion erstellen
```
📝 Sender/Empfänger eingeben
💰 Betrag eingeben
✅ "Einnahmen" oder "Ausgaben" wählen
📋 Optional: Notiz hinzufügen
💾 Auf "Speichern" klicken
```

#### 4. Sparziel erstellen
```
🎯 Navigieren Sie zu "Sparplan"
➕ Klicken Sie auf "Neues Sparziel"
✏️ Geben Sie Bezeichnung und Zielbetrag ein
✅ Bestätigen Sie mit "Hinzufügen"
```

#### 5. Auf Sparziel einzahlen
```
🔍 Öffnen Sie die Sparziel-Details
💵 Klicken Sie auf "Einzahlen"
💰 Geben Sie den Betrag ein
📊 Wählen Sie "Einzahlung" oder "Auszahlung"
```
---

## 🎓 Lernziele & Erkenntnisse

Durch dieses Projekt konnten wir folgende Fähigkeiten entwickeln:
```diff
+ WPF & XAML: Erstellung moderner Desktop-UIs
+ Datenbankanbindung: PostgreSQL mit ADO.NET
+ Repository Pattern: Strukturierte Datenzugriffsschicht
+ Material Design: Moderne UI/UX-Gestaltung
+ Git & GitHub: Versionskontrolle
+ Dokumentation: Erstellung technischer Dokumentation
```

### 💭 Warum Code-Behind?

Dieses Projekt nutzt das **Code-Behind-Pattern** anstelle von MVVM (Model-View-ViewModel). Der Grund dafür ist:

> **MVVM wurde zum Zeitpunkt der Entwicklung noch nicht im Unterricht behandelt.** Als Auszubildender ist es mir wichtig, Patterns und Architekturen zu verwenden, die ich vollständig verstehe und korrekt implementieren kann. Code-Behind bietet einen direkten und verständlichen Ansatz für die UI-Logik, der ideal für das Lernen der WPF-Grundlagen ist.
> 
> In zukünftigen Projekten plane ich die Implementierung von MVVM, sobald ich dieses Pattern im Rahmen meiner Ausbildung gelernt und vertieft habe.

---

## 🔮 Geplante Features

### Kurzfristig
- [ ] MVVM-Refactoring nach Erlernen des Patterns
- [ ] Export-Funktionen (PDF, Excel)
- [ ] Diagramme und Charts für Finanzanalysen

### Mittelfristig
- [ ] Budgetplanung
- [ ] Kategorien für Transaktionen
- [ ] Wiederkehrende Transaktionen

### Langfristig
- [ ] Multi-Currency-Support
- [ ] Backup & Restore
- [ ] Cloud-Synchronisation

---

## 📸 Screenshots
<div class="stackpanel">
    <img src="Images/Login.png">
    <img src="Images/MainScreenPage.png">
</div>
---

## 📝 Lizenz

Dieses Projekt wurde zu Ausbildungszwecken erstellt und ist nicht für den produktiven Einsatz bestimmt.

---

## 👤 Kontakt
<table>
<tr>
<td >
    Max Meier<br/>
    📧 meier.max.leipzig@outlook.de<br/>
    🐙 [GitHub](https://github.com/Sorakun0502)
</td>
<td >
    Steve Seide<br/>
    📧 Steve.Hier.Kommt.deine.Mail.Hin.lol<br/>
    🐙 [GitHub](https://github.com/seiko97x)
</td>
</tr>
</table>

## 🙏 Danksagungen

- **MaterialDesignThemes** für die exzellenten UI-Komponenten
- **Npgsql-Team** für den PostgreSQL-Provider
- **bfw Unternehmen für Bildung** für die Ausbildung
- **Alle Ausbilder und Mentoren** für die Unterstützung

---

<div align="center">

### ⭐ Wenn Ihnen dieses Projekt gefällt, geben Sie ihm bitte einen Stern! ⭐

**Entwickelt mit ❤️ während meiner Ausbildung**

*Dieses Projekt zeigt meinen aktuellen Lernstand und wird kontinuierlich erweitert.*

---

[![Made with Love](https://img.shields.io/badge/Made%20with-Love-red.svg)](https://github.com/IhrUsername)
[![Built with WPF](https://img.shields.io/badge/Built%20with-WPF-blue.svg)](https://docs.microsoft.com/dotnet/desktop/wpf/)

</div>
