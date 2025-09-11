# Timetable System v1.4
### :desktop_computer: Timetable System written in Visual Basic .NET 8 Core

<br>

## 📌 Updates & Changelog

### [v1.5.1] - 2025-09-12
#### 🔥 New Features
- Added **7-day trial system** stored in registry with encrypted `InstallDate`.
- Implemented **tamper detection** using SHA256 hash on trial data.

#### 🛠 Improvements
- Registry values (license, department, HWID, user session) are now encrypted using `ProtectedData`.
- Trial validation is **skipped if a license key is applied**.
- Improved error handling when registry keys are missing or corrupted.

#### 🐛 Fixes
- Fixed issue where trial data was not being saved on first run.
- Fixed false tamper detection when registry trial values were absent.


> [!NOTE]
> THIS PROJECT IS PRIVATE, ANY INTEREST WILL BE DISREGARDED.

<br>

:question: WHAT FEATURES INCLUDED WITH THE SYSTEM\
:arrow_right: Auto Generated Calendar\
:arrow_right: Adding Job/Project\
:arrow_right: Deletion of Job/Project\
:arrow_right: Managing(or editing) of Job/Project\
:arrow_right: Summary or History of all Job/Project created within the system.

<br>

## Programming Languages used
:arrow_right: Visual Basic .NET (8.0 Core base)\
:arrow_right: MySQL