using System;
using ContextMenuManager.Methods;

internal static class Program
{
    private static int _passed;

    private static void Main()
    {
        string[] extensions = { ".a", ".b", ".c", ".d", ".e" };

        Equal("adjacent forward", ".c", Find(extensions, ".b", 1, null, out bool blocked));
        False("adjacent forward not blocked", blocked);
        Equal("adjacent backward", ".b", Find(extensions, ".c", -1, null, out blocked));
        False("adjacent backward not blocked", blocked);

        Equal("forward skips empty", ".d", Find(extensions, ".b", 1,
            ext => ext == ".c" ? ExtensionContent.Empty : ExtensionContent.NonEmpty, out blocked));
        False("forward skip not blocked", blocked);
        Equal("backward skips empty", ".b", Find(extensions, ".d", -1,
            ext => ext == ".c" ? ExtensionContent.Empty : ExtensionContent.NonEmpty, out blocked));
        False("backward skip not blocked", blocked);
        Equal("continues past consecutive empty", ".e", Find(extensions, ".b", 1,
            ext => ext == ".c" || ext == ".d" ? ExtensionContent.Empty : ExtensionContent.NonEmpty, out blocked));

        Equal("blank selects first", ".a", Find(extensions, "", 1, null, out blocked));
        Equal("blank selects last", ".e", Find(extensions, "", -1, null, out blocked));
        Equal("initial null selects first", ".a", Find(extensions, null, 1, null, out blocked));
        Equal("initial null selects last", ".e", Find(extensions, null, -1, null, out blocked));
        Equal("initial backward search skips last empty candidates", ".c", Find(extensions, null, -1,
            ext => ext == ".d" || ext == ".e" ? ExtensionContent.Empty : ExtensionContent.NonEmpty, out blocked));
        Equal("unknown insertion forward", ".c", Find(extensions, ".bb", 1, null, out blocked));
        Equal("unknown insertion backward", ".b", Find(extensions, ".bb", -1, null, out blocked));
        Equal("case-insensitive current", ".c", Find(extensions, ".B", 1, null, out blocked));

        Equal("first boundary", ".a", Find(extensions, ".a", -1, null, out blocked));
        Equal("last boundary", ".e", Find(extensions, ".e", 1, null, out blocked));
        Equal("boundary never probes", ".a", Find(extensions, ".a", -1,
            ext => throw new InvalidOperationException("Candidate outside the list: " + ext), out blocked));
        Equal("single item boundary", ".only", Find(new[] { ".only" }, ".only", 1, null, out blocked));
        Equal("empty list", ".x", Find(Array.Empty<string>(), ".x", 1, null, out blocked));
        Equal("null list", ".x", Find(null, ".x", 1, null, out blocked));
        Equal("zero direction", ".b", Find(extensions, ".b", 0, null, out blocked));

        Equal("empty candidates return current", ".b", Find(extensions, ".b", 1,
            ext => ExtensionContent.Empty, out blocked));
        False("all empty not blocked", blocked);
        Equal("unreadable returns current", ".b", Find(extensions, ".b", 1,
            ext => ExtensionContent.Unreadable, out blocked));
        True("unreadable blocks", blocked);

        int probes = 0;
        Equal("unreadable after empty returns current", "", Find(extensions, "", 1, ext =>
        {
            probes++;
            return ext == ".a" ? ExtensionContent.Empty : ExtensionContent.Unreadable;
        }, out blocked));
        True("unreadable after empty blocks", blocked);
        Equal("stops at unreadable", 2, probes);

        probes = 0;
        Equal("success stops scanning", ".b", Find(extensions, "", 1, ext =>
        {
            probes++;
            return ext == ".b" ? ExtensionContent.NonEmpty : ExtensionContent.Empty;
        }, out blocked));
        Equal("ignores probes after success", 2, probes);
        False("success not blocked", blocked);

        Console.WriteLine("Passed " + _passed + " custom extension navigation checks.");
    }

    private static string Find(string[] extensions, string current, int direction,
        Func<string, ExtensionContent> probe, out bool blocked)
    {
        return CustomExtensionNavigationSelector.FindTarget(extensions, current, direction, probe, out blocked);
    }

    private static void Equal<T>(string name, T expected, T actual)
    {
        if(!Equals(expected, actual))
            throw new Exception(name + ": expected " + expected + ", got " + actual);
        _passed++;
    }

    private static void True(string name, bool value)
    {
        Equal(name, true, value);
    }

    private static void False(string name, bool value)
    {
        Equal(name, false, value);
    }
}
