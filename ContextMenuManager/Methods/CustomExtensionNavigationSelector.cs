using System;

namespace ContextMenuManager.Methods
{
    internal enum ExtensionContent { Empty, NonEmpty, Unreadable }

    internal static class CustomExtensionNavigationSelector
    {
        internal static string FindTarget(string[] extensions, string current, int direction,
            Func<string, ExtensionContent> probe, out bool blocked)
        {
            blocked = false;
            if(extensions == null || extensions.Length == 0 || direction == 0) return current;
            int step = Math.Sign(direction);
            int index;
            if(string.IsNullOrEmpty(current)) index = step > 0 ? 0 : extensions.Length - 1;
            else
            {
                index = Array.BinarySearch(extensions, current, StringComparer.OrdinalIgnoreCase);
                if(index < 0) index = step > 0 ? ~index : ~index - 1;
                else index += step;
            }

            while(index >= 0 && index < extensions.Length)
            {
                string candidate = extensions[index];
                if(probe == null) return candidate;
                ExtensionContent content = probe(candidate);
                if(content == ExtensionContent.NonEmpty) return candidate;
                if(content == ExtensionContent.Unreadable)
                {
                    blocked = true;
                    return current;
                }
                index += step;
            }
            return current;
        }
    }
}
