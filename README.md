# Timetable System v1.5 rev1
### :desktop_computer: Timetable Management System built with Visual Basic .NET 8 Core

---

## 📌 Updates & Changelog

### [v1.5.1] - 2025-09-12
#### 🔥 New Features
- **7-Day Trial System**  
  A secure trial mode has been introduced, allowing first-time users to evaluate the system for 7 days.  
  The installation date is stored in the registry with encryption for better integrity and reliability.  

- **Tamper Detection**  
  A SHA256 hashing mechanism now validates stored trial data. Any unauthorized modification to registry values will invalidate the trial and block system usage.

#### 🛠 Improvements
- **Registry Data Protection**  
  All sensitive registry values, including license information, department settings, hardware IDs, and user sessions, are now encrypted using `ProtectedData` for enhanced security.  

- **License Key Priority**  
  Trial validation is automatically bypassed once a valid license key is registered, ensuring seamless transitions from trial to full version.  

- **Resilient Error Handling**  
  Improved handling of missing, corrupted, or incomplete registry values to reduce startup failures and false tampering alerts.  

#### 🐛 Fixes
- **First-Run Trial Creation**  
  Resolved an issue where trial data was not properly initialized in the registry on the first execution of the system.  

- **False Tamper Alerts**  
  Fixed a bug where missing registry trial entries incorrectly triggered tampering warnings.  

---

> [!NOTE]  
> This project is **private**. Any external requests, contributions, or inquiries regarding source access will not be considered.  

---

## :question: Features Overview
The Timetable System provides an efficient way to organize, manage, and track projects or jobs through a user-friendly calendar-based interface.

- :arrow_right: **Auto-Generated Calendar** – Automatically creates monthly and daily schedules.  
- :arrow_right: **Job/Project Management** – Add, edit, or delete jobs with ease.  
- :arrow_right: **History & Summary** – Keep track of all created jobs for monitoring and reporting.  

---

## 🛠️ Tech Stack
- :arrow_right: **Visual Basic .NET 8.0 Core** – Primary application logic and UI.  
- :arrow_right: **MySQL** – Database for storing job entries, department data, and system records.  
