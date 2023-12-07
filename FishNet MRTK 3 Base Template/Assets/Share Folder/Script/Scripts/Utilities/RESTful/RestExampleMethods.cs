using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RestExampleMethods : MonoBehaviour
{
    /// <summary>
    /// This script serves as an example on how to perform RESTful methods with the RestServiceManager.cs
    /// We are using a free webhosted REST-API site Reqres for this example
    /// Note: POST/PUT/DELETE Request does not reflect in the live API for some reason even though the response is successfull
    /// TODO: Convert to internal server functions
    /// </summary>
    
    [SerializeField]
    private string baseUrl = "https://reqres.in/";

#region GET Request
    public void GetRequestExample()
    {
        // Sends a GET Request for REQUES's user list example
        StartCoroutine(RestServiceManager.Instance.HttpGet($"{baseUrl}api/users?page=1", (r) => OnGetRequestComplete(r)));
    }

    //Callback on request complete
    void OnGetRequestComplete(Response response)
    {
        //Debug.Log($"Status Code: {response.StatusCode}");
        //Debug.Log($"Error: {response.Error}");

        Debug.Log($"Data: {response.Data}");
    }
    #endregion

#region POST Request
    public void PostRequestExample()
    {
        // Sends a POST Request for a new user on REQUES's user list

        //Create a new user Json
        User userToPost = new()
        {
            name = "Benjamin",
            job = "Software Engineer"
        };

        StartCoroutine(RestServiceManager.Instance.HttpPost($"{baseUrl}api/users", JsonUtility.ToJson(userToPost), (r) => OnPostRequestComplete(r)));
    }

    //Callback on request complete
    void OnPostRequestComplete(Response response)
    {
        //Debug.Log($"Status Code: {response.StatusCode}");
        //Debug.Log($"Error: {response.Error}");

        Debug.Log($"Data: {response.Data}");
    }
    #endregion

#region PUT Request
    public void PutRequestExample()
    {
        // Sends a PUT Request for an existing user on REQUES's user list

        //Create a new user Json
        User userToPost = new()
        {
            name = "Benjamin",
            job = "Software Engineer"
        };

        StartCoroutine(RestServiceManager.Instance.HttpPut($"{baseUrl}api/users/2", JsonUtility.ToJson(userToPost), (r) => OnPutRequestComplete(r)));
    }

    //Callback on request complete
    void OnPutRequestComplete(Response response)
    {
        Debug.Log($"Status Code: {response.StatusCode}");
        //Debug.Log($"Error: {response.Error}");
        //Debug.Log($"Data: {response.Data}");
    }
    #endregion

#region DELETE Request
    public void DeleteRequestExample()
    {
        // Sends a DELETE Request for an existing user on REQUES's user list

        StartCoroutine(RestServiceManager.Instance.HttpDelete($"{baseUrl}api/users/2", (r) => OnDeleteRequestComplete(r)));
    }

    //Callback on request complete
    void OnDeleteRequestComplete(Response response)
    {
        Debug.Log($"Status Code: {response.StatusCode}");
        //Debug.Log($"Error: {response.Error}");
        //Debug.Log($"Data: {response.Data}");
    }
#endregion
}

public class User
{
    public string name;
    public string job;
}
