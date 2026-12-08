# Neighborhood Census System (C# Windows Forms + SQL Server / LocalDB & Firebase + Excel Export)

A clean, rubric-ready **C# Windows Forms (.NET 8.0)** census management application built for **Visual Studio 2022**, supporting **SQL Server (`.\SQLEXPRESS` / `(localdb)\MSSQLLocalDB`)** (`Microsoft.Data.SqlClient`) and **Firebase Cloud Firestore** (`Google.Cloud.Firestore`) with **Excel (.xlsx)** export (`ClosedXML`).

---

## Features

- **Resident Fields:**
  - **First Name** (required), **Middle Name** (optional), **Last Name** (required)
  - **House Number** (required positive integer) + **House Letter** (optional `A–Z`, e.g., `189-B` or `204`) with live preview
  - **Occupancy Status** dropdown (`Owner`, `Renter`, `Sharer`)
- **Full CRUD Operations:** Add, view/search/filter, update (auto-splits `189-B` back into number & letter), and delete with confirmation.
- **Selectable Database Backend:** Switch between **SQL Server (`.\SQLEXPRESS` / `(localdb)\MSSQLLocalDB`)** with automatic database/table creation and **Firebase Cloud Firestore**, via the in-app **Database Config** dialog.
- **Input Validation:** Digits-only / letter-only key guards + centralized validation with `ErrorProvider` icons.
- **Error Handling:** Friendly plain-English error messages for Firebase/network/file-lock errors plus automatic logging to `logs\error.log`.
- **Export to Excel (`.xlsx`):** Formatted report with live Excel `COUNTA`/`COUNTIF` summary counts, text-preserved house numbers (`189-B`), AutoFilter, and frozen headers.

---

## SQL Server / LocalDB Setup Instructions

1. By default, `appsettings.json` targets `.\SQLEXPRESS` with Windows Authentication (`IntegratedSecurity: true`), database `SimpleCensusDb`, and table `Residents`.
2. When the app connects for the first time, it automatically creates the `SimpleCensusDb` database and `Residents` table if they do not exist yet.
3. To use SQL Server LocalDB instead (e.g., `(localdb)\MSSQLLocalDB`), click **Database Config** in the top-right and pick `(localdb)\MSSQLLocalDB` from the **Server / Instance** dropdown, or edit `SqlServer.Server` in `appsettings.json`.

---

## Firebase Setup Instructions

1. Open the [Firebase Console](https://console.firebase.google.com/) and create (or select) your project.
2. In the left sidebar, go to **Build → Firestore Database → Create database**.
   - Choose a region and start in **Production mode** or **Test mode** (since this desktop app authenticates via a Service Account Admin SDK key, it works securely even with locked-down client rules).
3. Go to **Project Settings (gear icon) → Service accounts → Generate new private key** and download the `.json` file.
4. Keep that `.json` key private (never commit it to Git — `.gitignore` already excludes `firebase-key.json` and `*-firebase-adminsdk-*.json`).

### Recommended Firestore Security Rules

If your project does not have a web/mobile client directly reading `residents`, lock down client SDK access:

```javascript
rules_version = '2';
service cloud.firestore {
  match /databases/{database}/documents {
    match /{document=**} {
      allow read, write: if false;
    }
  }
}
```
*(Admin/Service Account credentials used by `Google.Cloud.Firestore` bypass client rules securely on your desktop app.)*

---

## Running in Visual Studio 2022

1. Open `SimpleCensusSystem.sln` in **Visual Studio 2022**.
2. Press **F5** (or **Start**) to run `SimpleCensusSystem`.
3. Click **Database Config** in the top-right at any time to switch between **SQL Server (.\SQLEXPRESS / LocalDB)** and **Firebase Cloud Firestore**, test the connection, or change settings.
4. Alternatively, edit `appsettings.json` directly:

```json
{
  "DatabaseProvider": "SqlServer",
  "SqlServer": {
    "Server": ".\\SQLEXPRESS",
    "Database": "SimpleCensusDb",
    "TableName": "Residents",
    "IntegratedSecurity": true,
    "TrustServerCertificate": true
  },
  "Firebase": {
    "ProjectId": "your-actual-project-id",
    "DatabaseId": "(default)",
    "CredentialsPath": "firebase-key.json",
    "CollectionName": "residents"
  }
}
```

---

## Build & Run Tests from CLI

```powershell
dotnet build SimpleCensusSystem.sln
dotnet test SimpleCensusSystem.sln
```
