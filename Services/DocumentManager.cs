using System.Text;

namespace NotePadLite.Services;

/// <summary>
/// Керує текстовим буфером документа та файловими операціями.
/// </summary>
public class DocumentManager
{
    private readonly List<string> _lines = [];
    public string CurrentFileName { get; private set; } = "Без_назви.txt";

    public IReadOnlyList<string> Lines => _lines;

    public void NewDocument()
    {
        _lines.Clear();
        CurrentFileName = "Без_назви.txt";
    }

    public void AppendLine(string text)
    {
        _lines.Add(text ?? string.Empty);
    }

    public bool ReplaceLine(int oneBasedIndex, string newText)
    {
        if (oneBasedIndex < 1 || oneBasedIndex > _lines.Count)
        {
            return false;
        }
        _lines[oneBasedIndex - 1] = newText ?? string.Empty;
        return true;
    }

    public int FindAndReplace(string findText, string replaceText)
    {
        if (string.IsNullOrEmpty(findText)) return 0;

        int replacements = 0;
        for (int i = 0; i < _lines.Count; i++)
        {
            if (_lines[i].Contains(findText, StringComparison.OrdinalIgnoreCase))
            {
                _lines[i] = _lines[i].Replace(findText, replaceText, StringComparison.OrdinalIgnoreCase);
                replacements++;
            }
        }
        return replacements;
    }

    public (int LineCount, int WordCount, int CharCount) GetStatistics()
    {
        int lineCount = _lines.Count;
        int wordCount = 0;
        int charCount = 0;

        foreach (string line in _lines)
        {
            charCount += line.Length;
            if (!string.IsNullOrWhiteSpace(line))
            {
                wordCount += line.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries).Length;
            }
        }

        return (lineCount, wordCount, charCount);
    }

    public void SaveToFile(string filePath)
    {
        File.WriteAllLines(filePath, _lines, Encoding.UTF8);
        CurrentFileName = Path.GetFileName(filePath);
    }

    public bool LoadFromFile(string filePath)
    {
        if (!File.Exists(filePath)) return false;

        _lines.Clear();
        _lines.AddRange(File.ReadAllLines(filePath, Encoding.UTF8));
        CurrentFileName = Path.GetFileName(filePath);
        return true;
    }
}
