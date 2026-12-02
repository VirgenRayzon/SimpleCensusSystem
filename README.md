# Simple Census System (C# Windows Forms + Firebase Cloud Firestore + Excel Export)

A clean, rubric-ready **C# Windows Forms (.NET 8.0)** census management application built for **Visual Studio 2022**, backed by **Firebase Cloud Firestore** (`Google.Cloud.Firestore`) with **Excel (.xlsx)** export (`ClosedXML`).

---

## Features

- **Resident Fields:**
  - **First Name** (required), **Middle Name** (optional), **Last Name** (required)
  - **House Number** (required positive integer) + **House Letter** (optional `A–Z`, e.g., `189-B` or `204`) with live preview
  - **Occupancy Status** dropdown (`Owner`, `Renter`, `Sharer`)
- **Full CRUD Operations:** Add, view/search/filter, update (auto-splits `189-B` back into number & letter), and delete with confirmation.
- **Firebase Cloud Firestore Connectivity:** Async non-blocking queries, connection status indicator, and an in-app **Firebase Config** dialog.
- **Input Validation:** Digits-only / letter-only key guards + centralized validation with `ErrorProvider` icons.
- **Error Handling:** Friendly plain-English error messages for Firebase/network/file-lock errors plus automatic logging to `logs\error.log`.
- **Export to Excel (`.xlsx`):** Formatted report with live Excel `COUNTA`/`COUNTIF` summary counts, text-preserved house numbers (`189-B`), AutoFilter, and frozen headers.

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
3. When prompted (or by clicking **Firebase Config** in the top-right):
   - Click **Browse...** and select your downloaded Firebase Service Account `.json` key.
   - **Firebase Project ID** will auto-fill from the JSON file.
   - Click **Save & Connect**.
4. Alternatively, copy your key file next to `SimpleCensusSystem.exe` (or project folder) as `firebase-key.json` and edit `appsettings.json`:

```json
{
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
