# 🌐 Nexus HR System
### [cite_start]Official Project Documentation & Setup Guide (README) [cite: 1, 2]

---

## 📝 1. Project Overview
[cite_start]Nexus HR System is an enterprise-level web application built using **ASP.NET MVC (.NET Framework)** and **Entity Framework (Database First Approach)**[cite: 3, 4]. [cite_start]The system provides a seamless digital workflow between the Human Resources (HR) Department and internal Employees for managing job openings, scheduling recruitment processes, and updating hiring statuses in real-time[cite: 5].

---

## ⚙️ 2. Core Modules & Architecture
[cite_start]The system utilizes a secure role-based authorization mechanism driven by active session states (`Session["EmployeeNo"]` and `Session["Department_Id"]`) to segregate features[cite: 6, 7]:

* [cite_start]**💼 HR Portal (Admin):** Full CRUD controls over recruitment[cite: 8]. [cite_start]Allows creating and updating vacancies, modifying descriptions, managing application deadlines, and evaluating interview cycles[cite: 8].
* [cite_start]**👥 Employee Portal:** Transparent dashboard where internal candidates can view available company vacancies, check interview rosters, and monitor live status feedback instantly[cite: 9].

---

## 📊 3. Database Structure (Schema Alignment)
[cite_start]The application connects to a SQL Server database[cite: 10, 11]. [cite_start]The structure relies on precise property binding matching the Entity Data Model[cite: 11]:

### 📄 Vacancy Table Columns

| Column Name | Data Type | Description |
| :--- | :--- | :--- |
| **Vacancy_Id** | String (PK) | [cite_start]Unique identifier for the job opening (e.g., V0001) [cite: 13] |
| **Vacancy_Title** | String | [cite_start]Job title designated by HR (e.g., HR Assistant) [cite: 13] |
| **Description** | String (Max) | [cite_start]Detailed job profile guidelines and responsibilities [cite: 13] |
| **Department_Id** | String (FK) | [cite_start]Associated department ID (e.g., D0001) [cite: 13] |
| **Openings_Count** | Integer | [cite_start]Total number of active available positions [cite: 13] |
| **Target_Close_Date** | DateTime | [cite_start]The final expiration date to apply for the vacancy [cite: 14] |
| **Status** | String | [cite_start]Current posture of vacancy (Open / Closed) [cite: 14] |

### 🚦 Applicant / Interview Status Values
* [cite_start]⏳ **Pending:** Default evaluation state[cite: 15, 16].
* [cite_start]✅ **Passed:** Candidate cleared the specific milestone[cite: 17, 18].
* [cite_start]❌ **Failed:** Evaluation rejected[cite: 19].
* [cite_start]📌 **Shortlisted:** Reserved for subsequent selection processing[cite: 20, 21].

---

## 🛠️ 4. Key Application Features & Fixes Included
* [cite_start]**⚡ Real-Time Synchronization:** Integrated direct `Database.SqlQuery<string>` commands to completely bypass Entity Framework's internal tracing cache[cite: 22, 23]. [cite_start]This forces the employee interface to pull live evaluation metrics straight from the server instantly upon HR modification[cite: 24].
* [cite_start]**🔄 Dual-Table State Updates:** Overhauled the `UpdateStatus` action routine in `InterviewController.cs` to write transactional state records simultaneously into both the *Applicants* and *Interviews* tables[cite: 25].
* [cite_start]**🛣️ Robust Safe Model-Routing:** Resolved routing conflicts on action handlers by refactoring link pathways inside views to cleanly serve parameters explicitly across both legacy configurations (handling both `id` and `Vacancy_Id` transparently)[cite: 26].

---

## 💻 5. Local Deployment & Setup Guide

### 📋 Prerequisites
* [cite_start]Visual Studio 2019/2022 (with ASP.NET and web development workload enabled) [cite: 28, 29]
* [cite_start]Microsoft SQL Server Management Studio (SSMS) [cite: 30]
* [cite_start].NET Framework 4.8 compatible runtime environment [cite: 31]

### 🚀 Step-by-Step Installation

1. [cite_start]**Clone or Extract Project:** Place the project repository directory securely inside your preferred local workstation folder[cite: 32, 33].
2. **Database Configuration:**
   * [cite_start]Open SQL Server Management Studio (SSMS) and connect to your local engine[cite: 34, 35].
   * [cite_start]Verify or build the tables matching the `Nexus_HR_DB` specifications[cite: 36].
3. [cite_start]**Update Web.config Connection String:** Open `Web.config` in the root folder and configure the metadata endpoint to point directly to your local instance[cite: 37, 38]:
   ```xml
   <connectionStrings>
     <add name="Nexus_HR_DBEntities1" connectionString="metadata=res://*/Models.HRModel..." />
   </connectionStrings>
   [cite_start]
http://googleusercontent.com/immersive_entry_chip/0

Is file ko save karne ke baad jab aap GitHub par push karenge, to aapki repository bilkul standard aur professional projects jaisi premium dikhegi!