# 🗓️ Timetable System v1.5 rev1  
### :desktop_computer: Timetable Management System built with Visual Basic .NET 8 Core  

---

## 📌 Updates & Changelog  

### [v1.5.1] - 2025-09-27  

#### 🔥 New Features  
- **Marquee Text Display**  
  Displays a scrolling marquee text to notify the user when the trial period is about to expire within 3 days.  

- **UI Revamped**  
  - Removed the border of the system to implement a flat-style interface.  
  - Added custom minimize and close buttons to enhance the user interface.  
  - The sign-out method remains the same but is now located in a new ledger.  

#### 🛠 Improvements  
- **3-Day Grace Period / Trial**  
  Allows the user to test the application for 3 days from the first launch before the trial expires.  

- **Expired Trial**  
  If the trial of the application has expired, the user can still use it but with limited features:  
  - 🔒 Capped registration of jobs/projects to a maximum of 5  
  - 🗑️ Unlimited deletion of projects  
  - ⚙️ Limited usage of customization features  
  - ⛔ No access to exporting records to Excel (including export filtering mode)  

- **Resilient Error Handling**  
  Improved handling of missing, corrupted, or incomplete registry values to reduce startup failures and false tampering alerts.  

---

### [v1.5.0] - 2025-09-12  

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

#### 🐛 Fixes  
- **First-Run Trial Creation**  
  Resolved an issue where trial data was not properly initialized in the registry on the first execution of the system.  

- **False Tamper Alerts**  
  Fixed a bug where missing registry trial entries incorrectly triggered tampering warnings.  

---

> [!NOTE]  
> This project is **private**. Any external requests, contributions, or inquiries regarding source access will not be considered.  

---

## ✅ Development Progress Checklist  

- [x] Design GUI for Calendar and other controls  
- [x] Create Module for SaveJob, LoadJobs, and DeleteJob functions  
- [x] Create `JobEntry` including Title, Description, StartDate, EndDate, and BackColorHex  
- [x] Implement restrictions and error catching across the project  
- [x] Auto-Generation of Calendar in Main Menu  
- [x] Month navigation (Buttons & Hotkeys)  
- [x] Generate max date options dynamically in dropdown menus  
- [x] Display currently browsing month  
- [x] Create panel for Add Project  
- [x] Move Add Project panel to a separate form  
- [x] Create Delete Job form with GUI  
- [x] Link Delete button to module function  
- [x] Add borders for job titles in calendar tiles  
- [x] Tile click handler to show detailed job info  
- [x] Add Hex Color property to JobEntry  
- [x] Update Save Job module for Hex Color | *Aug 6, 2025*  
- [x] Update Add Job form for Hex Color | *Aug 6, 2025*  
- [x] Add color picker in Add Job form | *Aug 6, 2025*  
- [x] Add warning if no custom color is selected | *Aug 6, 2025*  
- [x] Add job status property to JobEntry | *Aug 7, 2025*  
- [x] Display status in tile | *Aug 7, 2025*  
- [x] Create detailed description window (replacing MessageBox) | *Aug 7, 2025*  
- [x] Show job status in detailed description window | *Aug 7, 2025*  
- [x] Status tracking for jobs (done, overdue, upcoming) | *Aug 8, 2025*  
- [x] Fix job status not updating properly | *Aug 8, 2025*  
- [x] Add Project Management (edit name, dates, status, description) | *Aug 8, 2025*  
- [x] Update Manage Projects GUI with editable fields  
- [x] Save changes from Manage Projects form  
- [x] Fix Add Job bug: status “Upcoming” incorrectly shown as “Pending”  
- [x] Fix word wrapping issue in `JobDetailWindow` description  
- [x] Fix Add Project bug: warning for missing color still appears after successful job registration  
- [x] Implement Bootstrap-style table for Project Records summary  
- [x] Revise Dashboard GUI for better visuals  
- [x] Integrate Add Job, Delete Job, Manage Job, and Records forms | *Day 14*  
- [x] Revise Delete Job page to display essential details before confirmation  
- [x] Add export to Excel for records | *Day 18*  
- [x] Create Login Page (*optional*)  
- [x] Recent changes and continuous progress…  

---

## ❓ Features Overview  

The Timetable System provides an efficient way to organize, manage, and track projects or jobs through a user-friendly calendar-based interface:  

- :arrow_right: **Auto-Generated Calendar** – Automatically creates monthly and daily schedules.  
- :arrow_right: **Job/Project Management** – Add, edit, or delete jobs with ease.  
- :arrow_right: **History & Summary** – Keep track of all created jobs for monitoring and reporting.  

---

## 🛠️ Tech Stack  

- :arrow_right: **Visual Basic .NET 8.0 Core** – Primary application logic and UI.  
- :arrow_right: **MySQL** – Database for storing job entries, department data, and system records.  

---

## 🗓️ Planned Features  

- 💳 **GCash Payment Integration**  
  Display merchant QR codes for purchases with fixed amounts, and later verify scanned payments automatically.  
