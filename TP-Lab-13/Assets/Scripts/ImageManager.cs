using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.Networking;

public class ImageManager : MonoBehaviour
{
    [System.Serializable]
    public struct ImageBillboard
    {
        public GameObject billboard;
        public string link;
    }
    
    [SerializeField] private ImageBillboard[] billboards;

    private void Start()
    {
        for (int i = 0; i < billboards.Length; i++)
        {
            StartCoroutine(GetWebImage(billboards[i], OnImageDownloaded));
        }
    }

    private IEnumerator GetWebImage(ImageBillboard billboard, Action<ImageBillboard, Texture2D> callback)
    {
        return DownloadImage(billboard, callback);
    }

    private IEnumerator DownloadImage(ImageBillboard billboard, Action<ImageBillboard, Texture2D> callback)
    {
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(billboard.link);
        yield return request.SendWebRequest();
        callback(billboard, DownloadHandlerTexture.GetContent(request));
    }

    private void OnImageDownloaded(ImageBillboard billboard, Texture2D image)
    {
        MeshRenderer meshRenderer = billboard.billboard.GetComponent<MeshRenderer>();
        meshRenderer.material.mainTexture = image;
    }
}
