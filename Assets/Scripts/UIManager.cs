using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Screens")]
    public GameObject loginScreen;
    public GameObject registerScreen;
    public GameObject mainMenuScreen;
    public GameObject gameScreen;
    public GameObject leaderboardScreen;
    public GameObject gameOverScreen;

    [Header("Login Fields")]
    public TMP_InputField loginEmail;
    public TMP_InputField loginPassword;

    [Header("Register Fields")]
    public TMP_InputField registerUsername;
    public TMP_InputField registerEmail;
    public TMP_InputField registerPassword;

    [Header("General")]
    public TMP_Text statusMessageText;
    public TMP_Text gameOverScoreText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        ShowLoginScreen();
    }

    private void HideAllScreens()
    {
        loginScreen.SetActive(false);
        registerScreen.SetActive(false);
        mainMenuScreen.SetActive(false);
        gameScreen.SetActive(false);
        leaderboardScreen.SetActive(false);
        gameOverScreen.SetActive(false);
    }

    public void ShowLoginScreen()
    {
        HideAllScreens();
        loginScreen.SetActive(true);
    }

    public void ShowRegisterScreen()
    {
        HideAllScreens();
        registerScreen.SetActive(true);
    }

    public void ShowMainMenu()
    {
        HideAllScreens();
        mainMenuScreen.SetActive(true);
    }

    public void ShowGameScreen()
    {
        HideAllScreens();
        gameScreen.SetActive(true);

        // Ocultar el fondo oscuro del GamePanel para poder ver el mundo del juego
        var bgImage = gameScreen.GetComponent<UnityEngine.UI.Image>();
        if (bgImage != null) bgImage.enabled = false;

        GameManager.Instance.StartGame();
        
        // Find player (incluso si está inactivo)
        PlayerController playerCtrl = FindObjectOfType<PlayerController>(true);
        if (playerCtrl != null)
        {
            playerCtrl.gameObject.SetActive(true);
            playerCtrl.transform.position = new Vector3(0, -3.5f, 0); // Posición inicial
        }
    }

    public void ShowLeaderboard()
    {
        HideAllScreens();
        leaderboardScreen.SetActive(true);
    }

    public void ShowGameOver(int finalScore)
    {
        HideAllScreens();
        gameOverScreen.SetActive(true);
        if (gameOverScoreText != null)
            gameOverScoreText.text = "Puntaje Final: " + finalScore;
    }

    public void ShowMessage(string msg)
    {
        if (statusMessageText != null)
        {
            statusMessageText.text = msg;
            Invoke("ClearMessage", 3f);
        }
    }

    private void ClearMessage()
    {
        if (statusMessageText != null) statusMessageText.text = "";
    }

    // --- Botones UI ---

    public void OnLoginClicked()
    {
        if (string.IsNullOrEmpty(loginEmail.text) || string.IsNullOrEmpty(loginPassword.text))
        {
            ShowMessage("Completa los campos.");
            return;
        }
        AuthManager.Instance.LoginUser(loginEmail.text, loginPassword.text);
    }

    public void OnRegisterClicked()
    {
        if (string.IsNullOrEmpty(registerEmail.text) || string.IsNullOrEmpty(registerPassword.text) || string.IsNullOrEmpty(registerUsername.text))
        {
            ShowMessage("Completa todos los campos.");
            return;
        }
        AuthManager.Instance.RegisterUser(registerEmail.text, registerPassword.text, registerUsername.text);
    }

    public void OnRecoverPasswordClicked()
    {
        if (string.IsNullOrEmpty(loginEmail.text))
        {
            ShowMessage("Ingresa tu correo en Login para recuperar.");
            return;
        }
        AuthManager.Instance.RecoverPassword(loginEmail.text);
    }

    public void OnSignOutClicked()
    {
        AuthManager.Instance.SignOut();
    }

    public void OnQuitGameClicked()
    {
        GameManager.Instance.QuitGame();
    }
}
