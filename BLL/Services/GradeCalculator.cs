namespace GradingSystem.BLL.Services;

public static class GradeCalculator
{
    public const int MaxTermMark = 30;
    public const int MaxSubjectTotal = 60;   

    // نفس قيمة الحد الأقصى بس بنوع double، لأن [Range] مع decimal بتحتاج double
    // (لو استخدمنا int هتتقرّب الدرجة وممكن 30.4 تعدّي)

    public const double MaxTermMarkDouble = MaxTermMark;

    public const int MaxDecimalPlaces = 2;

    // بنقارن (total * 100) بدل القسمة عشان نتفادى مشاكل الكسور
    public static string GetGrade(decimal total, decimal maxTotal)
    {
        if (maxTotal <= 0) return "-";

        var scaled = total * 100;
        if (scaled >= 90 * maxTotal) return "A";
        if (scaled >= 75 * maxTotal) return "B";
        if (scaled >= 65 * maxTotal) return "C";
        if (scaled >= 50 * maxTotal) return "D";
        return "F";
    }

    // : 50% بالظبط = ناجح
    public static bool IsPassed(decimal total, decimal maxTotal)
        => maxTotal > 0 && total * 100 >= 50 * maxTotal;

    
    public static bool HasValidPrecision(decimal mark)
        => decimal.Round(mark, MaxDecimalPlaces) == mark;
}