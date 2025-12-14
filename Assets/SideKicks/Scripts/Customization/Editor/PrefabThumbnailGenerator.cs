#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;
using SideKicks.Scripts.Customization;

public class PrefabThumbnailGenerator
{
    
    private const string outputFolder = "Assets/Resources/Thumbnails/";

    [MenuItem("Tools/Generate Furniture Thumbnails")]
    public static void GenerateThumbnails()
    {
        foreach (FurnitureType type in RoomManager.Instance.FurnitureTypes)
        {
            string outputPath = $"{outputFolder}{type.ToString()}/";
            if (!Directory.Exists(outputPath))
                Directory.CreateDirectory(outputPath);

            // Change this to your furniture prefabs folder
            string[] prefabGUIDs = AssetDatabase.FindAssets("t:Prefab", new[] { $"Assets/Prefabs/Furniture/{type.ToString()}/" });
            int index = 0;
            foreach (string guid in prefabGUIDs)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

                Texture2D preview = AssetPreview.GetAssetPreview(prefab);

                if (preview == null)
                {
                    Debug.LogWarning($"Thumbnail not ready for: {prefab.name}");
                    continue;
                }

                byte[] bytes = preview.EncodeToPNG();
                string savePath = outputPath + prefab.name + ".png";

                File.WriteAllBytes(savePath, bytes);

                Debug.Log($"Thumbnail generated: {prefab.name}");
            }
        }

        AssetDatabase.Refresh();
    }
}
#endif