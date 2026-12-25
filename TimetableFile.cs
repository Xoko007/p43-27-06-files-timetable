static class TimetableFile
{
    // Условие: README.md, пункт 2.
    public static List<Lesson> Load(string path)
    {
        List<Lesson> lessons = new List<Lesson>();
        if (!File.Exists(path)) return lessons;

        string[] lines = File.ReadAllLines(path);
        // С 1, потому что строка 0 — заголовок.
        for (int i = 1; i < lines.Length; i++)
        {
            Lesson? lesson = LessonParser.ParseLine(lines[i]);
            if (lesson != null) lessons.Add(lesson);
        }
        return lessons;
    }

    // Условие: README.md, пункт 3.
    public static List<int> BadLines(string path)
    {
        List<int> bad = new List<int>();
        if (!File.Exists(path)) return bad;

        string[] lines = File.ReadAllLines(path);
        for (int i = 1; i < lines.Length; i++)
        {
            if (lines[i].Trim() == "") continue;   // пустая строка — не ошибка
            if (LessonParser.ParseLine(lines[i]) == null) bad.Add(i + 1);
        }
        return bad;
    }
}
