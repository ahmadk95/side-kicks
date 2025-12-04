// File: Assets/Editor/DracoFindAndDisable.cs
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class DisableDracoNativePluginsForWebGL
{
    // The symbol names reported by the linker errors you posted
    static readonly string[] DracoSymbols = new string[] {
        "DecodeDracoMeshStep1",
        "DecodeDracoMeshStep2",
        "GetAttribute",
        "GetAttributeByType",
        "GetAttributeByUniqueId",
        "GetAttributeData",
        "GetMeshIndices",
        "ReleaseDracoAttribute",
        "ReleaseDracoData",
        "ReleaseDracoMesh"
    };

    // directories to search (project root relative)
    static readonly string[] SearchDirs = new string[] {
        "Assets",
        "Packages",
        "Library/PackageCache",
        "Assets/Plugins",
        "Assets/StreamingAssets"
    };

    [MenuItem("Tools/Draco/Find Draco Symbols")]
    public static void MenuFindDracoSymbols()
    {
        string projRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        var matches = new List<string>();

        Debug.Log($"[DracoFind] Searching for Draco symbol strings under project root: {projRoot}");

        foreach (var rel in SearchDirs)
        {
            string absDir = Path.Combine(projRoot, rel);
            if (!Directory.Exists(absDir))
            {
                Debug.Log($"[DracoFind] Skip missing dir: {rel}");
                continue;
            }

            var files = Directory.GetFiles(absDir, "*.*", SearchOption.AllDirectories)
                // ignore huge generated or irrelevant folders
                .Where(p =>
                {
                    var l = p.Replace(projRoot, "").Replace("\\", "/").ToLowerInvariant();
                    if (l.Contains("/node_modules/")) return false;
                    if (l.Contains("/.git/")) return false;
                    if (l.Contains("/obj/")) return false;
                    if (l.Contains("/temp/")) return false;
                    return true;
                });

            foreach (var f in files)
            {
                // skip very large binaries > 50MB to save time
                try
                {
                    var fi = new FileInfo(f);
                    if (fi.Length > 50 * 1024 * 1024) continue;

                    // read bytes and search for any ASCII occurrence of symbols
                    byte[] bytes = File.ReadAllBytes(f);

                    foreach (var sym in DracoSymbols)
                    {
                        byte[] needle = Encoding.ASCII.GetBytes(sym);
                        if (IndexOf(bytes, needle) >= 0)
                        {
                            string relPath = f.Replace(projRoot + Path.DirectorySeparatorChar, "").Replace("\\", "/");
                            matches.Add(relPath);
                            Debug.Log($"[DracoFind] Found symbol '{sym}' in: {relPath}");
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[DracoFind] Error scanning {f}: {ex.Message}");
                }
            }
        }

        if (matches.Count == 0)
        {
            Debug.Log("[DracoFind] No occurrences of Draco symbols found in scanned folders.");
        }
        else
        {
            Debug.Log($"[DracoFind] Found {matches.Count} file(s) containing Draco symbol strings. Use 'Disable Found Plugins for WebGL' to try to disable corresponding native plugins.");
        }

        // Save matched list into EditorPrefs so Disable menu can use it
        EditorPrefs.SetString("DracoFind_LastMatches", string.Join("|", matches.Select(s => s.Replace("|", "%7C"))));
    }

    [MenuItem("Tools/Draco/Disable Found Plugins for WebGL")]
    public static void MenuDisableFoundPlugins()
    {
        var raw = EditorPrefs.GetString("DracoFind_LastMatches", "");
        if (string.IsNullOrEmpty(raw))
        {
            EditorUtility.DisplayDialog("Draco", "No previous search results saved. Run 'Find Draco Symbols' first.", "OK");
            return;
        }
        var matches = raw.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Replace("%7C", "|")).ToArray();
        if (matches.Length == 0)
        {
            EditorUtility.DisplayDialog("Draco", "No previous search results saved. Run 'Find Draco Symbols' first.", "OK");
            return;
        }

        int changed = 0;
        foreach (var rel in matches)
        {
            // Try get PluginImporter for that asset path (works for Assets/ and for package assets Unity exposes)
            try
            {
                var importer = AssetImporter.GetAtPath(rel) as PluginImporter;
                if (importer != null)
                {
                    bool was = importer.GetCompatibleWithPlatform(BuildTarget.WebGL);
                    if (was)
                    {
                        importer.SetCompatibleWithPlatform(BuildTarget.WebGL, false);
                        importer.SaveAndReimport();
                        Debug.Log($"[DracoDisable] Disabled WebGL compatibility for plugin importer: {rel}");
                        changed++;
                    }
                    else
                    {
                        Debug.Log($"[DracoDisable] WebGL already disabled for: {rel}");
                    }
                    continue;
                }

                // If not a plugin importer, try to find plugin files in same folder (for package caches)
                var folder = Path.GetDirectoryName(Path.Combine(Application.dataPath, "..", rel));
                if (folder == null) continue;
                var pluginCandidates = Directory.GetFiles(folder, "*.*", SearchOption.TopDirectoryOnly)
                    .Where(p => p.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) || p.EndsWith(".so", StringComparison.OrdinalIgnoreCase) || p.EndsWith(".dylib", StringComparison.OrdinalIgnoreCase) || p.EndsWith(".bundle", StringComparison.OrdinalIgnoreCase) || p.EndsWith(".wasm", StringComparison.OrdinalIgnoreCase));
                foreach (var cand in pluginCandidates)
                {
                    string candRel = cand.Replace(Path.GetFullPath(Path.Combine(Application.dataPath, "..")) + Path.DirectorySeparatorChar, "").Replace("\\", "/");
                    var imp = AssetImporter.GetAtPath(candRel) as PluginImporter;
                    if (imp != null)
                    {
                        bool was = imp.GetCompatibleWithPlatform(BuildTarget.WebGL);
                        if (was)
                        {
                            imp.SetCompatibleWithPlatform(BuildTarget.WebGL, false);
                            imp.SaveAndReimport();
                            Debug.Log($"[DracoDisable] Disabled WebGL compatibility for plugin importer: {candRel}");
                            changed++;
                        }
                        else Debug.Log($"[DracoDisable] WebGL already disabled for plugin importer: {candRel}");
                    }
                    else
                    {
                        Debug.Log($"[DracoDisable] Could not get PluginImporter for {candRel}. You may need to disable it manually in the Inspector (select asset).");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[DracoDisable] Exception while handling {rel}: {ex.Message}");
            }
        }

        if (changed == 0)
        {
            EditorUtility.DisplayDialog("Draco", "No plugin importers were changed automatically. Check Console for file list and follow manual steps.", "OK");
            Debug.Log("[DracoDisable] No plugin importer changed automatically. Please inspect the listed files and disable WebGL compatibility in their Inspector.");
        }
        else
        {
            EditorUtility.DisplayDialog("Draco", $"Updated {changed} plugin importer(s) to disable WebGL compatibility. Rebuild now.", "OK");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    [MenuItem("Tools/Draco/Disable ALL native plugins for WebGL (last resort)")]
    public static void MenuDisableAllNativePluginsForWebGL()
    {
        if (!EditorUtility.DisplayDialog("Confirm", "This will disable WebGL compatibility for ALL native plugin importers in the project. This may break plugins you want on WebGL. Continue?", "Yes", "No"))
            return;

        var all = PluginImporter.GetAllImporters();
        int changed = 0;
        foreach (var imp in all)
        {
            try
            {
                if (imp.GetCompatibleWithAnyPlatform())
                {
                    bool was = imp.GetCompatibleWithPlatform(BuildTarget.WebGL);
                    if (was)
                    {
                        imp.SetCompatibleWithPlatform(BuildTarget.WebGL, false);
                        imp.SaveAndReimport();
                        changed++;
                        Debug.Log($"[DracoDisableAll] Disabled WebGL for plugin: {imp.assetPath}");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[DracoDisableAll] Failed for {imp.assetPath}: {ex.Message}");
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Done", $"Disabled WebGL compatibility on {changed} plugin importer(s).", "OK");
    }

    // simple bytes indexer
    static int IndexOf(byte[] hay, byte[] needle)
    {
        if (needle.Length == 0) return 0;
        int limit = hay.Length - needle.Length;
        for (int i = 0; i <= limit; i++)
        {
            bool ok = true;
            for (int j = 0; j < needle.Length; j++)
            {
                if (hay[i + j] != needle[j]) { ok = false; break; }
            }
            if (ok) return i;
        }
        return -1;
    }
}
#endif
