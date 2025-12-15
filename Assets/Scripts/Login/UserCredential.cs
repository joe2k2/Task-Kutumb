using System;
using UnityEngine;

[Serializable]
public class UserCredential
{
    public string username;
    public string password;

    public UserCredential(string username, string password)
    {
        this.username = username;
        this.password = password;
    }
}
