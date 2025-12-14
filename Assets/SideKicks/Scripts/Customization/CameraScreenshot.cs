using System.Collections;
using System.IO;
using UnityEngine;

public class CameraScreenshot : MonoBehaviour
{
    public Camera targetCamera;
    public int width = 512;
    public int height = 512;

    private string _roomName = string.Empty;

    public void Capture(string roomNamne)
    {
        _roomName = roomNamne;
        StartCoroutine(CaptureRoutine());
    }

    IEnumerator CaptureRoutine()
    {
        yield return new WaitForEndOfFrame();

        RenderTexture rt = new RenderTexture(width, height, 24);
        targetCamera.targetTexture = rt;

        Texture2D image = new Texture2D(width, height, TextureFormat.RGB24, false);
        targetCamera.Render();

        RenderTexture.active = rt;
        image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        image.Apply();

        targetCamera.targetTexture = null;
        RenderTexture.active = null;
        Destroy(rt);

        Sprite sprite = Sprite.Create(
            image,
            new Rect(0, 0, image.width, image.height),
            new Vector2(0.5f, 0.5f),
            100f
        );

        byte[] bytes = image.EncodeToPNG();
        string path = Path.Combine(Application.persistentDataPath, GameConstants.ROOM_ICON_PATH + _roomName + ".png");

        Directory.CreateDirectory(Path.GetDirectoryName(path));

        File.WriteAllBytes(path, bytes);

        Debug.Log("Saved to: " + path);
    }
}