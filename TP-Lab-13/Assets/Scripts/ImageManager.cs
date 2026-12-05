using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.Networking;

public class ImageManager : MonoBehaviour
{
    [SerializeField] private GameObject[] planes;
    private const string webImage = "https://thumb.wikimedia.org/wikipedia/commons/thumb/a/aa/White_cat_watching_Wikipedia.jpg/250px-White_cat_watching_Wikipedia.jpg?utm_source=en.wikipedia.org&utm_campaign=parser&utm_content=thumbnail";

    private void Start()
    {
        StartCoroutine(GetWebImage(OnImageDownloaded));
    }

    private IEnumerator GetWebImage(Action<Texture2D> callback)
    {
        return DownloadImage(callback);
    }

    private IEnumerator DownloadImage(Action<Texture2D> callback)
    {
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(webImage);
        yield return request.SendWebRequest();
        callback(DownloadHandlerTexture.GetContent(request));
    }

    private void OnImageDownloaded(Texture2D image)
    {
        for (int i = 0; i < planes.Length; i++)
        {
            MeshRenderer meshRenderer = planes[i].GetComponent<MeshRenderer>();

            if (meshRenderer != null && image != null)
            {
                meshRenderer.material.mainTexture = image;
            }
        }
    }
}
