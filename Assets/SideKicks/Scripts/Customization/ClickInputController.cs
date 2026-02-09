using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Vuplex.WebView;

public class ClickInputController : MonoBehaviour
{



    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.gameObject.tag.Equals("Clickable") && hit.collider.gameObject.name.StartsWith("Television1"))
                {
                    url = "https://sidekicks-tv.vercel.app";
                    OpenWebView();
                }
                if (hit.collider.gameObject.tag.Equals("Clickable") && hit.collider.gameObject.name.StartsWith("Poster"))
                {
                    url = "https://sidekicks-tv.vercel.app/prize-wheel";
                    OpenWebView();
                }
            }
        }
    }

    public CanvasWebViewPrefab webViewPrefab;
    public GameObject webView;
    private string url;
    

    async void OpenWebView()
    {
        webView.SetActive(true);
        webViewPrefab.gameObject.SetActive(true);

        //string url = "https://sidekickstv.vercel.app/tv";

        webViewPrefab.InitialUrl = url;

        await webViewPrefab.WaitUntilInitialized();
        webViewPrefab.WebView.LoadUrl(url);
    }
}
