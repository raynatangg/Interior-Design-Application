using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class RestServiceManager : Singleton<RestServiceManager>
{
    public IEnumerator HttpGet(string url, System.Action<Response> callback)
    {
        using UnityWebRequest webRequest = UnityWebRequest.Get(url);

        yield return webRequest.SendWebRequest();

        if (webRequest.result == UnityWebRequest.Result.ConnectionError || webRequest.result == UnityWebRequest.Result.ProtocolError)
        {
            callback(new Response
            {
                StatusCode = webRequest.responseCode,
                Error = webRequest.error,
            });

            yield break;
        }

        if (webRequest.isDone)
        {
            string data = System.Text.Encoding.UTF8.GetString(webRequest.downloadHandler.data);
            callback(new Response
            {
                StatusCode = webRequest.responseCode,
                Error = webRequest.error,
                Data = data
            });
        }
    }

    public IEnumerator HttpDelete(string url, System.Action<Response> callback)
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Delete(url))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.ConnectionError || webRequest.result == UnityWebRequest.Result.ProtocolError)
            {
                callback(new Response
                {
                    StatusCode = webRequest.responseCode,
                    Error = webRequest.error
                });

                yield break;
            }

            if (webRequest.isDone)
            {
                callback(new Response
                {
                    StatusCode = webRequest.responseCode
                });
            }
        }
    }

    public IEnumerator HttpPost(string url, string body, System.Action<Response> callback, IEnumerable<RequestHeader> headers = null)
    {
        using UnityWebRequest webRequest = UnityWebRequest.PostWwwForm(url, body);

        if (headers != null)
        {
            foreach (RequestHeader header in headers)
            {
                webRequest.SetRequestHeader(header.Key, header.Value);
            }
        }

        yield return webRequest.SendWebRequest();

        if (webRequest.result == UnityWebRequest.Result.ConnectionError || webRequest.result == UnityWebRequest.Result.ProtocolError)
        {
            callback(new Response
            {
                StatusCode = webRequest.responseCode,
                Error = webRequest.error
            });
            yield break;
        }

        if (webRequest.isDone)
        {
            string data = System.Text.Encoding.UTF8.GetString(webRequest.downloadHandler.data);
            callback(new Response
            {
                StatusCode = webRequest.responseCode,
                Error = webRequest.error,
                Data = data
            });
            yield break;
        }
    }

    public IEnumerator HttpPut(string url, string body, System.Action<Response> callback, IEnumerable<RequestHeader> headers = null)
    {
        using UnityWebRequest webRequest = UnityWebRequest.Put(url, body);

        if (headers != null)
        {
            foreach (RequestHeader header in headers)
            {
                webRequest.SetRequestHeader(header.Key, header.Value);
            }
        }

        yield return webRequest.SendWebRequest();

        if (webRequest.result == UnityWebRequest.Result.ConnectionError || webRequest.result == UnityWebRequest.Result.ProtocolError)
        {
            callback(new Response
            {
                StatusCode = webRequest.responseCode,
                Error = webRequest.error,
            });

            yield break;
        }

        if (webRequest.isDone)
        {
            callback(new Response
            {
                StatusCode = webRequest.responseCode,
            });
        }
    }

    public IEnumerator HttpHead(string url, System.Action<Response> callback)
    {
        using UnityWebRequest webRequest = UnityWebRequest.Head(url);

        yield return webRequest.SendWebRequest();

        if (webRequest.result == UnityWebRequest.Result.ConnectionError || webRequest.result == UnityWebRequest.Result.ProtocolError)
        {
            callback(new Response
            {
                StatusCode = webRequest.responseCode,
                Error = webRequest.error,
            });

            yield break;
        }

        if (webRequest.isDone)
        {
            var responseHeaders = webRequest.GetResponseHeaders();
            callback(new Response
            {
                StatusCode = webRequest.responseCode,
                Error = webRequest.error,
                Headers = responseHeaders
            });
        }
    }
}

public class Response
{
    public long StatusCode { get; set; }

    public string Error { get; set; }

    public string Data { get; set; }

    public Dictionary<string, string> Headers { get; set; }
}

public class RequestHeader
{
    public string Key { get; set; }

    public string Value { get; set; }
}