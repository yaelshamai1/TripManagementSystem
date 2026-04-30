# **מערכת לניהול ומעקב תלמידות בזמן אמת במהלך טיולים.**

המערכת פותחה כפתרון מקיף עבור מורות המלוות טיולים, המאפשר ניהול רשימות כיתתיות ומעקב גיאוגרפי חי אחר התלמידות בשטח. המערכת משלבת Backend מבוסס .NET עם מסד נתונים PostgreSQL וממשק לקוח דינמי.

---

## אופן השימוש

1. **רישום תלמידה:** רישום תלמידה למערכת.

<img width="1919" height="857" alt="image" src="https://github.com/user-attachments/assets/8d93bafc-b8fe-4cd9-9cc6-019343b7d42c" />



2.  **התחברות מורה:** המורה מזדהה במערכת.
<img width="1918" height="865" alt="image" src="https://github.com/user-attachments/assets/d0c06bdf-19dd-4609-82fc-e12536919500" />


3.  **ניהול תלמידות:** בטאב "התלמידות שלי", מוצגת רשימה דינמית של כל תלמידות הכיתה. המידע נמשך מהשרת וממופה בזמן אמת.
<img width="1914" height="851" alt="image" src="https://github.com/user-attachments/assets/ada8cc7f-6a94-4f9c-8efb-2902dc00f919" />

4.  **מפת מעקב:** בטאב "יציאה לטיול", מוצגת מפת אינטראקטיבית. על המפה מופיעים מיקומים המייצגים את מיקום התלמידות כפי שנקלט בשרת.
<img width="1919" height="855" alt="image" src="https://github.com/user-attachments/assets/526d2a32-5d16-40b3-b8f5-94d9fa9f0df2" />


---

## תלויות חיצוניות והתקנה

### דרישות מערכת
*   **.NET SDK 6.0/8.0**
*   **PostgreSQL** (pgAdmin כולל)
*   **Visual Studio 2022**

## הוראות הרצה
### 1. הגדרת בסיס הנתונים (PostgreSQL)
*   **פתחו** את ה-**pgAdmin** וצרו Database חדש.
*   **פתחו** חלון Query Tool והריצו את הסקריפטים המצורפים (בתיקיית `DB_Scripts`) ליצירת הטבלאות בסדר הבא:
    1.  טבלת `Classes`.
    2.  טבלאות `Teachers` ו-`Students`.
    3.  טבלת `Locations`.

### 2. הגדרת צד השרת (Backend)
*   **פתחו** את הקובץ `backend.sln` באמצעות **Visual Studio 2022**.
*   **גשו** לקובץ `appsettings.json` ועדכנו את מחרוזת החיבור (`DefaultConnection`):
*   **שנו** את ה-`Host`, `Username` ו-`Password` כך שיתאימו להגדרות ה-PostgreSQL המקומיות שלכם.
*   **ודאו** שמותקנות חבילות ה-NuGet הבאות: `Dapper` ו-`Npgsql`.
*   **הריצו** את הפרויקט (F5). השרת יאזין בכתובת `https://localhost:7125`.

### 3. הגדרת צד הלקוח (Frontend)
*   **גשו** לתיקיית ה-`frontend`.
*   **פתחו** את הקובץ `teacher.js` וודאו שכתובת ה-API מצביעה לכתובת ה-Localhost של השרת שלכם.
*   **פתחו** את `index.html` בדפדפן.

### 4. סימולציה ראשונית
*   מיד עם הרצת השרת, ה-`LocationSimulatorService` יתחיל לרוץ ברקע באופן אוטומטי.
*   השירות יגנרט מיקומים רנדומליים עבור התלמידות בכל דקה.

---
