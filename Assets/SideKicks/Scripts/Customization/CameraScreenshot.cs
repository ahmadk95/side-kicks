using UnityEngine;
using System.IO;
using System.Collections;

public class CameraScreenshot : MonoBehaviour
{
    public Camera targetCamera;
    public int width = 512;
    public int height = 512;

    public void Capture()
    {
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

        byte[] bytes = image.EncodeToPNG();

        string path = "Assets/Resources/Thumbnails/CameraView.png";
        File.WriteAllBytes(path, bytes);

        Debug.Log("Saved to: " + path);
    }
}