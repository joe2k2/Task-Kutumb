using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UserCredentialsData", menuName = "Login/User Credentials Data")]
public class UserCredentialsData : ScriptableObject
{
    public List<UserCredential> users = new List<UserCredential>();

    public bool ValidateCredentials(string username, string password)
    {
        foreach (var user in users)
        {
            if (user.username == username && user.password == password)
            {
                return true;
            }
        }
        return false;
    }

    public bool UsernameExists(string username)
    {
        foreach (var user in users)
        {
            if (user.username == username)
            {
                return true;
            }
        }
        return false;
    }
}
