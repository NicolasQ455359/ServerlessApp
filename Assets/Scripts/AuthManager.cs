using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using TMPro;

public class AuthManager : MonoBehaviour
{
    public static AuthManager Instance;

    // Dependencias de Firebase
    [Header("Firebase")]
    public FirebaseAuth auth;
    public FirebaseUser user;
    public DatabaseReference DBreference;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else if (Instance != this)
            Destroy(gameObject);
    }

    void Start()
    {
        InitializeFirebase();
    }

    private void InitializeFirebase()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                InitializeAuth();
            }
            else
            {
                Debug.LogError($"Could not resolve all Firebase dependencies: {dependencyStatus}");
            }
        });
    }

    private void InitializeAuth()
    {
        auth = FirebaseAuth.DefaultInstance;
        DBreference = FirebaseDatabase.DefaultInstance.RootReference;

        auth.StateChanged += AuthStateChanged;
        AuthStateChanged(this, null);
    }

    private void AuthStateChanged(object sender, System.EventArgs eventArgs)
    {
        if (auth.CurrentUser != user)
        {
            bool signedIn = user != auth.CurrentUser && auth.CurrentUser != null;
            if (!signedIn && user != null)
            {
                Debug.Log("Signed out " + user.UserId);
            }
            user = auth.CurrentUser;
            if (signedIn)
            {
                Debug.Log("Signed in " + user.UserId);
                // Ir al menú principal al iniciar sesión automáticamente si es necesario
            }
        }
    }

    public void RegisterUser(string email, string password, string username)
    {
        StartCoroutine(RegisterCoroutine(email, password, username));
    }

    private IEnumerator RegisterCoroutine(string email, string password, string username)
    {
        var registerTask = auth.CreateUserWithEmailAndPasswordAsync(email, password);
        yield return new WaitUntil(() => registerTask.IsCompleted);

        if (registerTask.Exception != null)
        {
            Debug.LogWarning($"Failed to register task with {registerTask.Exception}");
            UIManager.Instance.ShowMessage("Error al registrarse.");
        }
        else
        {
            user = registerTask.Result.User;
            Debug.Log($"Successfully registered user {user.Email}");
            
            // Guardar datos adicionales en la base de datos
            SaveUserData(user.UserId, username, email);
            
            UIManager.Instance.ShowMessage("Registro exitoso.");
            UIManager.Instance.ShowLoginScreen();
        }
    }

    private void SaveUserData(string userId, string username, string email)
    {
        StartCoroutine(SaveUserDataCoroutine(userId, username, email));
    }

    private IEnumerator SaveUserDataCoroutine(string userId, string username, string email)
    {
        var dbTask1 = DBreference.Child("users").Child(userId).Child("username").SetValueAsync(username);
        var dbTask2 = DBreference.Child("users").Child(userId).Child("email").SetValueAsync(email);
        var dbTask3 = DBreference.Child("users").Child(userId).Child("score").SetValueAsync(0);

        yield return new WaitUntil(() => dbTask1.IsCompleted && dbTask2.IsCompleted && dbTask3.IsCompleted);

        if (dbTask1.Exception != null || dbTask2.Exception != null)
        {
            Debug.LogError("Error guardando datos de usuario");
        }
        else
        {
            Debug.Log("Datos guardados correctamente");
        }
    }

    public void LoginUser(string email, string password)
    {
        StartCoroutine(LoginCoroutine(email, password));
    }

    private IEnumerator LoginCoroutine(string email, string password)
    {
        var loginTask = auth.SignInWithEmailAndPasswordAsync(email, password);
        yield return new WaitUntil(() => loginTask.IsCompleted);

        if (loginTask.Exception != null)
        {
            Debug.LogWarning($"Failed to register task with {loginTask.Exception}");
            UIManager.Instance.ShowMessage("Credenciales incorrectas.");
        }
        else
        {
            user = loginTask.Result.User;
            Debug.Log($"Successfully logged in user {user.Email}");
            UIManager.Instance.ShowMainMenu();
        }
    }

    public void RecoverPassword(string email)
    {
        if (auth == null)
        {
            UIManager.Instance.ShowMessage("Firebase aún no está listo. Espera un momento.");
            return;
        }
        StartCoroutine(RecoverPasswordCoroutine(email));
    }

    private IEnumerator RecoverPasswordCoroutine(string email)
    {
        var recoverTask = auth.SendPasswordResetEmailAsync(email);
        yield return new WaitUntil(() => recoverTask.IsCompleted);

        if (recoverTask.Exception != null)
        {
            Debug.LogWarning($"Error al recuperar contraseña: {recoverTask.Exception}");
            UIManager.Instance.ShowMessage("Error: verifica que el correo esté registrado.");
        }
        else
        {
            UIManager.Instance.ShowMessage("¡Correo de recuperación enviado! Revisa tu bandeja.");
        }
    }

    public void SignOut()
    {
        auth.SignOut();
        user = null;
        UIManager.Instance.ShowLoginScreen();
    }
}
