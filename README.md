# 🏦 MyFinance - Personal Finance Management Application

Eine WPF-Desktop-Anwendung zur Verwaltung persönlicher Finanzen mit Fokus auf Sparziele und Transaktionsverwaltung.

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-blue)
![WPF](https://img.shields.io/badge/WPF-Windows%20Presentation%20Foundation-purple)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Database-336791)
![Material Design](https://img.shields.io/badge/Material%20Design-UI-00BCD4)

---

## 📋 Über das Projekt

MyFinance wurde im Rahmen meiner Ausbildung entwickelt, um praktische Kenntnisse in der Entwicklung von Desktop-Anwendungen zu demonstrieren. 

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

**Benutzerverwaltung**
- ✅ Sichere Registrierung und Login
- ✅ Passwort-Hashing mit SHA-256
- ✅ Session-Management
- ✅ Login-Historie

**Transaktionsverwaltung**
- ✅ Einnahmen und Ausgaben erfassen
- ✅ Transaktionshistorie mit Suchfunktion
- ✅ Filterung nach Datum
- ✅ Kategorisierung

</td>
<td width="50%">

**Sparplan-Modul**
- ✅ Sparziele erstellen und verwalten
- ✅ Fortschrittsanzeige mit ProgressBar
- ✅ Ein- und Auszahlungen auf Sparziele
- ✅ Detailansicht mit Transaktionshistorie

**Dashboard**
- ✅ Kontostand-Übersicht
- ✅ Aktuelle Transaktionen
- ✅ Top-5-Sparziele
- ✅ Finanzstatistiken

</td>
</tr>
</table>

### 🎨 Benutzeroberfläche
- Material Design UI-Komponenten
- Responsive Layout
- Radialer Farbverlauf für moderne Optik
- Intuitive Navigation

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

### 📁 Architektur
```
MyFinance/
├── 📂 Models/              # Datenmodelle
│   ├── User.cs
│   ├── Transaction.cs
│   ├── Sparziel.cs
│   └── BuchungSparziel.cs
├── 📂 Pages/               # XAML-Seiten
│   ├── MainWindowPage.xaml
│   ├── FinancesPage.xaml
│   └── SparPlaner.xaml
├── 📂 Repositories/        # Datenbankzugriff
│   ├── UserRepository.cs
│   ├── TransactionRepository.cs
│   └── SparzielRepository.cs
├── 📂 Properties/          # Projektkonfiguration
└── 📂 Resources/           # Ressourcen
```

---

## 🚀 Installation & Setup

### Voraussetzungen
```
✅ Windows 10/11
✅ .NET Framework 4.7.2 oder höher
✅ PostgreSQL-Datenbank (oder Supabase-Account)
```

### Installation

#### 1️⃣ Repository klonen
```bash
git clone https://github.com/IhrUsername/MyFinance.git
cd MyFinance
```

#### 2️⃣ Datenbankverbindung konfigurieren

Öffnen Sie `Repositories/DatabaseHelper.cs` und passen Sie die Connection-String an:
```csharp
private static readonly string ConnectionString = 
    "Host=YOUR_HOST;Database=YOUR_DB;Username=YOUR_USER;Password=YOUR_PASSWORD;SSL Mode=Require;Trust Server Certificate=true;Timeout=30;";
```

#### 3️⃣ Datenbank-Schema erstellen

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

#### 4️⃣ Projekt kompilieren und starten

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

## 📊 Projektstruktur

### Models
Enthält alle Datenmodelle der Anwendung:

| Datei | Beschreibung |
|-------|-------------|
| `User.cs` | Benutzermodell mit Registration- und Login-Daten |
| `Transaction.cs` | Transaktionsmodell mit INotifyPropertyChanged |
| `Sparziel.cs` | Sparzielmodell mit Fortschrittsberechnung |
| `BuchungSparziel.cs` | Buchungen für Sparziele |
| `UserSession.cs` | Session-Management für angemeldete Benutzer |

### Repositories
Implementiert das Repository-Pattern für Datenbankzugriff:

| Repository | Verantwortlichkeit |
|------------|-------------------|
| `UserRepository.cs` | Benutzerverwaltung (CRUD, Login, Passwort) |
| `TransactionRepository.cs` | Transaktionsverwaltung und Statistiken |
| `SparzielRepository.cs` | Sparziel-CRUD-Operationen |
| `BuchungSparzielRepository.cs` | Sparziel-Buchungen |
| `DatabaseHelper.cs` | Zentrale Datenbankverbindung |

### Pages
Alle UI-Seiten der Anwendung:

- `MainWindowPage.xaml` - 📊 Dashboard
- `FinancesPage.xaml` - 💰 Transaktionsübersicht
- `SparPlaner.xaml` - 🎯 Sparziel-Verwaltung
- `ProfilePage.xaml` - 👤 Benutzerprofil
- Weitere Detailseiten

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

## 🎓 Lernziele & Erkenntnisse

Durch dieses Projekt konnte ich folgende Fähigkeiten entwickeln:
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

> *Screenshots werden nach Fertigstellung hinzugefügt*

---

## 🤝 Mitwirken

Da dies ein Lernprojekt ist, sind Feedback und Verbesserungsvorschläge willkommen! 

### Wie kann ich beitragen?

1. 🍴 Forken Sie das Repository
2. 🔧 Erstellen Sie einen Feature-Branch (`git checkout -b feature/AmazingFeature`)
3. 💾 Committen Sie Ihre Änderungen (`git commit -m 'Add some AmazingFeature'`)
4. 📤 Pushen Sie den Branch (`git push origin feature/AmazingFeature`)
5. 🔍 Öffnen Sie einen Pull Request

---

## 📝 Lizenz

Dieses Projekt wurde zu Ausbildungszwecken erstellt und ist nicht für den produktiven Einsatz bestimmt.

---

## 👤 Kontakt

**Ihr Name**

📧 ihre.email@example.com  
🔗 [LinkedIn](https://linkedin.com/in/ihr-profil)  
🐙 [GitHub](https://github.com/IhrUsername)

---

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
