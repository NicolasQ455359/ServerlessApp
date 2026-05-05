using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEditor.Events;
using UnityEngine.Events;

public class AutoBuilder : EditorWindow
{
    [MenuItem("Serverless/1. Construir Interfaz Automáticamente")]
    public static void BuildUI()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // --- 1. Crear AppManager ---
        GameObject appManager = new GameObject("AppManager");
        var authManager = appManager.AddComponent<AuthManager>();
        var leaderboardManager = appManager.AddComponent<LeaderboardManager>();
        var gameManager = appManager.AddComponent<GameManager>();
        var uiManager = appManager.AddComponent<UIManager>();

        // --- 2. Crear Canvas y EventSystem ---
        GameObject canvasGO = new GameObject("Canvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGO.AddComponent<GraphicRaycaster>();

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<InputSystemUIInputModule>();

        // --- 3. Crear Paneles ---
        GameObject loginPanel = CreatePanel(canvasGO.transform, "LoginPanel");
        GameObject registerPanel = CreatePanel(canvasGO.transform, "RegisterPanel");
        GameObject mainMenuPanel = CreatePanel(canvasGO.transform, "MainMenuPanel");
        GameObject gamePanel = CreatePanel(canvasGO.transform, "GamePanel");
        GameObject leaderboardPanel = CreatePanel(canvasGO.transform, "LeaderboardPanel");
        GameObject gameOverPanel = CreatePanel(canvasGO.transform, "GameOverPanel");

        uiManager.loginScreen = loginPanel;
        uiManager.registerScreen = registerPanel;
        uiManager.mainMenuScreen = mainMenuPanel;
        uiManager.gameScreen = gamePanel;
        uiManager.leaderboardScreen = leaderboardPanel;
        uiManager.gameOverScreen = gameOverPanel;

        // --- 4. Crear Nombre del Estudiante ---
        CreateText(canvasGO.transform, "FirmaEstudiante", "Desarrollado por: Nicolás Quintero Cardona", new Vector2(0, 300), 24, Color.yellow);

        // --- 5. Elementos de Login ---
        uiManager.loginEmail = CreateInputField(loginPanel.transform, "EmailInput", "Correo", new Vector2(0, 50));
        var loginPass = CreateInputField(loginPanel.transform, "PassInput", "Contraseña", new Vector2(0, 0));
        uiManager.loginPassword = loginPass;
        loginPass.inputType = TMP_InputField.InputType.Password;

        CreateButton(loginPanel.transform, "LoginBtn", "Entrar", new Vector2(0, -60), uiManager, "OnLoginClicked");
        CreateButton(loginPanel.transform, "GoRegisterBtn", "Ir a Registro", new Vector2(0, -120), uiManager, "ShowRegisterScreen");
        CreateButton(loginPanel.transform, "RecoverBtn", "Recuperar Contraseña", new Vector2(0, -180), uiManager, "OnRecoverPasswordClicked");

        // --- 6. Elementos de Registro ---
        uiManager.registerUsername = CreateInputField(registerPanel.transform, "UserInput", "Nombre de Usuario", new Vector2(0, 100));
        uiManager.registerEmail = CreateInputField(registerPanel.transform, "EmailInput", "Correo", new Vector2(0, 50));
        var regPass = CreateInputField(registerPanel.transform, "PassInput", "Contraseña", new Vector2(0, 0));
        uiManager.registerPassword = regPass;
        regPass.inputType = TMP_InputField.InputType.Password;

        CreateButton(registerPanel.transform, "RegisterBtn", "Registrarse", new Vector2(0, -60), uiManager, "OnRegisterClicked");
        CreateButton(registerPanel.transform, "GoLoginBtn", "Volver al Login", new Vector2(0, -120), uiManager, "ShowLoginScreen");

        // --- 7. Main Menu ---
        CreateText(mainMenuPanel.transform, "Title", "Menú Principal", new Vector2(0, 100), 36, Color.white);
        CreateButton(mainMenuPanel.transform, "PlayBtn", "Jugar", new Vector2(0, 0), uiManager, "ShowGameScreen");
        CreateButton(mainMenuPanel.transform, "LeaderboardBtn", "Ver Puntajes", new Vector2(0, -60), uiManager, "ShowLeaderboard");
        CreateButton(mainMenuPanel.transform, "LogoutBtn", "Cerrar Sesión", new Vector2(0, -120), uiManager, "OnSignOutClicked");

        // --- 8. Status Message ---
        uiManager.statusMessageText = CreateText(canvasGO.transform, "StatusMessage", "", new Vector2(0, -250), 20, Color.red);

        // --- 9. Game Panel ---
        gameManager.scoreText = CreateText(gamePanel.transform, "ScoreText", "Score: 0", new Vector2(0, 200), 36, Color.white);

        // --- 10. Leaderboard Panel ---
        CreateText(leaderboardPanel.transform, "Title", "TOP 5 PUNTAJES", new Vector2(0, 200), 36, Color.yellow);
        var container = new GameObject("Container");
        container.transform.SetParent(leaderboardPanel.transform, false);
        var containerRect = container.AddComponent<RectTransform>();
        containerRect.anchoredPosition = new Vector2(0, 50);
        var vlg = container.AddComponent<VerticalLayoutGroup>();
        vlg.childAlignment = TextAnchor.UpperCenter;
        leaderboardManager.leaderboardContainer = container.transform;
        
        GameObject entryTemplate = new GameObject("EntryTemplate");
        var tmpText = entryTemplate.AddComponent<TextMeshProUGUI>();
        tmpText.alignment = TextAlignmentOptions.Center;
        tmpText.fontSize = 24;
        entryTemplate.GetComponent<RectTransform>().sizeDelta = new Vector2(400, 50);
        leaderboardManager.leaderboardEntryPrefab = entryTemplate;
        entryTemplate.SetActive(false);
        entryTemplate.transform.SetParent(canvasGO.transform, false);

        CreateButton(leaderboardPanel.transform, "BackBtn", "Volver", new Vector2(0, -200), uiManager, "ShowMainMenu");

        // --- 11. GameOver Panel ---
        CreateText(gameOverPanel.transform, "Title", "GAME OVER", new Vector2(0, 100), 40, Color.red);
        uiManager.gameOverScoreText = CreateText(gameOverPanel.transform, "FinalScore", "Puntaje: ", new Vector2(0, 0), 30, Color.white);
        CreateButton(gameOverPanel.transform, "BackBtn", "Volver al Menú", new Vector2(0, -100), uiManager, "ShowMainMenu");

        // --- 12. Registrar Tags personalizados ---
        AddTag("Obstacle");

        // --- 13. Setup Game Objects (Player / Obstacle) ---
        GameObject spawnPoint = new GameObject("SpawnPoint");
        spawnPoint.transform.position = new Vector3(0, 6, 0);
        gameManager.spawnPoint = spawnPoint.transform;

        GameObject obstacleTemplate = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        obstacleTemplate.name = "ObstaclePrefab";
        obstacleTemplate.tag = "Obstacle";
        obstacleTemplate.GetComponent<Renderer>().sharedMaterial.color = Color.red;
        DestroyImmediate(obstacleTemplate.GetComponent<Collider>());
        var obsCol = obstacleTemplate.AddComponent<BoxCollider2D>();
        obsCol.isTrigger = true;
        var rb = obstacleTemplate.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        obstacleTemplate.AddComponent<Obstacle>();
        gameManager.obstaclePrefab = obstacleTemplate;
        obstacleTemplate.SetActive(false);

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Cube);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(0, -3.5f, 0);
        DestroyImmediate(player.GetComponent<Collider>());
        var pCol = player.AddComponent<BoxCollider2D>();
        pCol.isTrigger = true;
        var pRb = player.AddComponent<Rigidbody2D>();
        pRb.bodyType = RigidbodyType2D.Kinematic;
        player.AddComponent<PlayerController>();
        player.SetActive(false);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainScene.unity");
        Debug.Log("¡Interfaz construida exitosamente!");
    }

    private static void AddTag(string tag)
    {
        var tagManager = new UnityEditor.SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var tagsProp = tagManager.FindProperty("tags");

        // Verificar si el tag ya existe
        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag)
                return; // Ya existe
        }

        // Agregar el tag
        tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
        tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tag;
        tagManager.ApplyModifiedProperties();
        Debug.Log($"Tag '{tag}' registrado exitosamente.");
    }

    private static GameObject CreatePanel(Transform parent, string name)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        var rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;
        var img = panel.AddComponent<Image>();
        img.color = new Color(0.1f, 0.1f, 0.1f, 0.9f);
        return panel;
    }

    private static TextMeshProUGUI CreateText(Transform parent, string name, string text, Vector2 pos, int size, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        var rect = go.GetComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(600, 50);
        return tmp;
    }

    private static TMP_InputField CreateInputField(Transform parent, string name, string placeholder, Vector2 pos)
    {
        // Contenedor principal
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(250, 40);
        var img = go.AddComponent<Image>();
        img.color = Color.white;

        // Text Area
        GameObject textArea = new GameObject("TextArea");
        textArea.transform.SetParent(go.transform, false);
        var taRect = textArea.AddComponent<RectTransform>();
        taRect.anchorMin = Vector2.zero;
        taRect.anchorMax = Vector2.one;
        taRect.offsetMin = new Vector2(10, 0); // padding
        taRect.offsetMax = new Vector2(-10, 0);
        textArea.AddComponent<RectMask2D>();

        // Placeholder
        GameObject ph = new GameObject("Placeholder");
        ph.transform.SetParent(textArea.transform, false);
        var phRect = ph.AddComponent<RectTransform>();
        phRect.anchorMin = Vector2.zero;
        phRect.anchorMax = Vector2.one;
        phRect.sizeDelta = Vector2.zero;
        var phTmp = ph.AddComponent<TextMeshProUGUI>();
        phTmp.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
        phTmp.text = placeholder;
        phTmp.alignment = TextAlignmentOptions.MidlineLeft;

        // Text
        GameObject txt = new GameObject("Text");
        txt.transform.SetParent(textArea.transform, false);
        var txtRect = txt.AddComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.sizeDelta = Vector2.zero;
        var txtTmp = txt.AddComponent<TextMeshProUGUI>();
        txtTmp.color = Color.black;
        txtTmp.alignment = TextAlignmentOptions.MidlineLeft;

        var tmpInput = go.AddComponent<TMP_InputField>();
        tmpInput.textViewport = taRect;
        tmpInput.textComponent = txtTmp;
        tmpInput.placeholder = phTmp;

        return tmpInput;
    }

    private static void CreateButton(Transform parent, string name, string text, Vector2 pos, UIManager target, string methodName)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(200, 40);
        var img = go.AddComponent<Image>();
        img.color = Color.white;
        
        GameObject txt = new GameObject("Text");
        txt.transform.SetParent(go.transform, false);
        var txtRect = txt.AddComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.sizeDelta = Vector2.zero;
        var tmp = txt.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.color = Color.black;
        tmp.alignment = TextAlignmentOptions.Center;
        
        var btn = go.AddComponent<Button>();
        UnityAction action = (UnityAction)System.Delegate.CreateDelegate(typeof(UnityAction), target, methodName);
        UnityEventTools.AddPersistentListener(btn.onClick, action);
    }
}
