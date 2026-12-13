# AsyncBreakfast — סדרת async/await ב-C#

פרויקט הליווי לסדרת הסרטונים "async/await ב-#C" (מיקה, רועי ונועם מכינים ארוחת בוקר).
הפתרון מכיל **פרויקט לכל פרק**: נקודת הפתיחה של הפרק בסדרה — הקוד שמוצג בתחילת הפרק, שממנו כותבים יחד עם הסרטון.

| פרויקט | פרק | מה יש בקוד |
|---|---|---|
| `Episode1` | פרק 1 — "שבע דקות עד הצלצול" | מחלקת Breakfast הסינכרונית: ביצוע סדרתי עם Thread.Sleep |
| `Episode2` | פרק 2 — "התחלנו, אבל איפה הטוסט?" | מחלקת Kitchen הסינכרונית עם MakeNoamBreakfast, Toast ו-Coffee — לפני ההמרה ל-async/await |
| `Episode3` | פרק 3 — "Task.WhenAll ו-WhenAny" | שלוש פעולות async כמעט זהות: MakeToast, MakeMilk, MakePastry |
| `Episode4` | פרק 4 — "נועם מוותר על המאפה" (ביטול שיתופי) | הקוד כפי שהסתיים בפרק 3: מחלקת Meal, המנות, ו-NoamBreakfast עם WhenAll |

הקוד בכל פרויקט שוחזר מהסרטונים הסופיים של הסדרה.

## מבנה התיקיות

```
AsyncBreakfast/
  AsyncBreakfast.slnx      ← פותחים את זה
  Episode1/
    Episode1.csproj
    Program.cs
  Episode2/ ... Episode4/
```

## פתיחה ב-Visual Studio

חלצו את ה-ZIP כולו ופתחו את `AsyncBreakfast.slnx` שבתיקיית האב.
נדרשים Visual Studio 2026 (או גרסה שתומכת ב-`.slnx`) ו-.NET 10 SDK.
כל פרויקט הוא תוכנית Console עצמאית: לחצו לחיצה ימנית על הפרויקט הרצוי ו-Set as Startup Project, ואז F5.

## הרצה משורת הפקודה

דרוש .NET 10 SDK. מתיקיית הפתרון:

```
dotnet run --project Episode1
```

זמני ההכנה בקוד מדמים דקות-סיפור בשניות (דקה = שנייה), כמו בסרטונים.
