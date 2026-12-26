using BluePointLilac.Methods;
using ContextMenuManager.Controls;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security;

namespace ContextMenuManager.Methods
{
    internal static class CustomExtensionNavigation
    {
        private const string FileExtsPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\FileExts";
        private const string ClassesRootPrefix = @"HKEY_CLASSES_ROOT\";

        internal static string[] GetExtensions()
        {
            using(RegistryKey key = Registry.CurrentUser.OpenSubKey(FileExtsPath, false))
            {
                if(key == null) return new string[0];
                return key.GetSubKeyNames()
                    .Where(name => name.Length > 1 && name[0] == '.')
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                    .ToArray();
            }
        }

        internal static string[] GetMenuPaths(string extension, out string primaryPath, out bool unreadable)
        {
            primaryPath = null;
            unreadable = false;
            if(string.IsNullOrWhiteSpace(extension)) return new string[0];
            List<string> paths = new List<string>();
            bool shortcut = extension.Equals(".lnk", StringComparison.OrdinalIgnoreCase);
            if(!shortcut)
            {
                primaryPath = $@"{ClassesRootPrefix}SystemFileAssociations\{extension}";
                paths.Add(primaryPath);
            }
            try
            {
                string progId = FileExtension.GetOpenMode(extension);
                if(!string.IsNullOrWhiteSpace(progId))
                {
                    string associatedPath = ClassesRootPrefix + progId;
                    if(shortcut) primaryPath = associatedPath;
                    if(shortcut || !StringComparer.OrdinalIgnoreCase.Equals(associatedPath, primaryPath)) paths.Add(associatedPath);
                }
            }
            catch(Exception ex) when(IsRegistryReadError(ex)) { unreadable = true; }
            return paths.ToArray();
        }

        internal static bool IsRegistryReadError(Exception ex)
            => ex is UnauthorizedAccessException || ex is SecurityException || ex is IOException;

        internal static ExtensionContent Probe(string extension)
        {
            string[] paths = GetMenuPaths(extension, out _, out bool unreadable);
            using(RegistryKey root = Registry.ClassesRoot)
            {
                foreach(string path in paths)
                {
                    string subPath = path.Substring(ClassesRootPrefix.Length);
                    try
                    {
                        using(RegistryKey shell = root.OpenSubKey(subPath + @"\shell", false))
                        {
                            if(shell != null && shell.SubKeyCount > 0) return ExtensionContent.NonEmpty;
                        }
                    }
                    catch(Exception ex) when(IsRegistryReadError(ex)) { unreadable = true; }

                    foreach(string group in ShellExItem.CmhParts)
                    {
                        string groupPath = $@"{subPath}\ShellEx\{group}";
                        if(ProbeHandlers(root, groupPath, ref unreadable)) return ExtensionContent.NonEmpty;
                    }
                }
            }
            return unreadable ? ExtensionContent.Unreadable : ExtensionContent.Empty;
        }

        private static bool ProbeHandlers(RegistryKey root, string path, ref bool unreadable)
        {
            try
            {
                using(RegistryKey group = root.OpenSubKey(path, false))
                {
                    if(group == null) return false;
                    foreach(string name in group.GetSubKeyNames())
                    {
                        try
                        {
                            using(RegistryKey handler = group.OpenSubKey(name, false))
                            {
                                if(ShellExItem.TryGetGuid(handler, name, out _)) return true;
                            }
                        }
                        catch(Exception ex) when(IsRegistryReadError(ex)) { unreadable = true; }
                    }
                }
            }
            catch(Exception ex) when(IsRegistryReadError(ex)) { unreadable = true; }
            return false;
        }
    }
}
