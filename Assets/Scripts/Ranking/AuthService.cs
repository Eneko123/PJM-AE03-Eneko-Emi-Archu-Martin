using System;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using UnityEngine;

public static class AuthService
{
    public static FirebaseUser User => FirebaseAuth.DefaultInstance.CurrentUser;
    public static bool LoggedIn => User != null;

    public static async Task<bool> InitAsync()
    {
        var status = await FirebaseApp.CheckAndFixDependenciesAsync();
        return status == DependencyStatus.Available;
    }

    // idToken: lo devuelve el puente nativo de Google Sign-In
    public static async Task<bool> SignInWithGoogleAsync(string idToken)
    {
        try
        {
            var cred = GoogleAuthProvider.GetCredential(idToken, null);
            await FirebaseAuth.DefaultInstance.SignInAndRetrieveDataWithCredentialAsync(cred);
            return true;
        }
        catch (Exception e) { Debug.LogWarning(e); return false; }
    }

    public static void SignOut() => FirebaseAuth.DefaultInstance.SignOut();
}