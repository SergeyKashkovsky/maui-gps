namespace BurnOffTheFat.Common.Utils;

/// <summary>
/// Утилиты для формирования текстов для отображения в представлениях
/// </summary>
public static class TextUtils
{
    /// <summary>
    /// Возвращает строку вида "5 тренировок", "1 тренировка", "21 тренировка" и т.п.
    /// </summary>
    /// <param name="count">Количество тренировок. Допускаются отрицательные значения (берётся модуль).</param>
    public static string FormatTrainingsCount(this int count)
    {
        var n = Math.Abs(count);
        var mod100 = n % 100;
        var mod10 = n % 10;

        string word;
        if (mod100 >= 11 && mod100 <= 14)
        {
            // 11-14 — всегда "тренировок"
            word = "тренировок";
        }
        else if (mod10 == 1)
        {
            word = "тренировка";
        }
        else if (mod10 >= 2 && mod10 <= 4)
        {
            word = "тренировки";
        }
        else
        {
            word = "тренировок";
        }

        return $"{count} {word}";
    }
}
