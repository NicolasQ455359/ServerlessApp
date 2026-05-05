using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEditor.Events;
using UnityEngine.Events;
using TMPro;

public class VisualEnhancer : EditorWindow
{
    [MenuItem("Serverless/2. Aplicar Mejoras Visuales")]
    public static void EnhanceVisuals()
    {
        // 1. Configurar Texturas como Sprites con PixelsPerUnit alto para reducir tamaño
        SetTextureToSprite("Assets/Sprites/game_background.png", 100);
        SetTextureToSprite("Assets/Sprites/player_sprite.png", 700);
        SetTextureToSprite("Assets/Sprites/obstacle_sprite.png", 700);

        Sprite bgSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/game_background.png");
        Sprite playerSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/player_sprite.png");
        Sprite obstacleSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/obstacle_sprite.png");

        // Material que hace el negro transparente (efecto de brillo)
        Material additiveMat = new Material(Shader.Find("Mobile/Particles/Additive"));

        // 2. Mejorar Player
        GameObject player = null;
        PlayerController pc = FindObjectOfType<PlayerController>(true);
        if (pc != null) player = pc.gameObject;
        if (player == null) player = GameObject.Find("Player");

        if (player != null)
        {
            // Limpiar componentes 3D si existen
            if (player.GetComponent<MeshFilter>() != null)
                DestroyImmediate(player.GetComponent<MeshFilter>());
            if (player.GetComponent<MeshRenderer>() != null)
                DestroyImmediate(player.GetComponent<MeshRenderer>());
            
            var sr = player.GetComponent<SpriteRenderer>();
            if (sr == null) sr = player.AddComponent<SpriteRenderer>();
            sr.sprite = playerSprite;
            sr.sortingOrder = 5;
            sr.material = additiveMat;
            player.transform.localScale = new Vector3(1f, 1f, 1f);

            // Recrear Collider para ajustarlo al sprite
            var oldCol = player.GetComponent<BoxCollider2D>();
            if (oldCol != null) DestroyImmediate(oldCol);
            var newCol = player.AddComponent<BoxCollider2D>();
            newCol.isTrigger = true;
        }

        // 3. Mejorar ObstaclePrefab
        GameObject obstacle = null;
        Obstacle obs = FindObjectOfType<Obstacle>(true);
        if (obs != null) obstacle = obs.gameObject;
        if (obstacle == null) obstacle = GameObject.Find("ObstaclePrefab");

        if (obstacle != null)
        {
            if (obstacle.GetComponent<MeshFilter>() != null)
                DestroyImmediate(obstacle.GetComponent<MeshFilter>());
            if (obstacle.GetComponent<MeshRenderer>() != null)
                DestroyImmediate(obstacle.GetComponent<MeshRenderer>());
            
            var sr = obstacle.GetComponent<SpriteRenderer>();
            if (sr == null) sr = obstacle.AddComponent<SpriteRenderer>();
            sr.sprite = obstacleSprite;
            sr.sortingOrder = 4;
            sr.material = additiveMat;
            obstacle.transform.localScale = new Vector3(1f, 1f, 1f);

            // Recrear Collider
            var oldCol = obstacle.GetComponent<BoxCollider2D>();
            if (oldCol != null) DestroyImmediate(oldCol);
            var newCol = obstacle.AddComponent<BoxCollider2D>();
            newCol.isTrigger = true;
        }

        // 4. Agregar/Actualizar Fondo
        GameObject bg = GameObject.Find("GameBackground");
        if (bg == null)
        {
            bg = new GameObject("GameBackground");
            var sr = bg.AddComponent<SpriteRenderer>();
            sr.sprite = bgSprite;
            sr.sortingOrder = -10;
            bg.transform.position = new Vector3(0, 0, 10);
            bg.transform.localScale = new Vector3(3f, 3f, 1f);
        }
        else
        {
            var sr = bg.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sprite = bgSprite;
                sr.sortingOrder = -10;
            }
            bg.transform.localScale = new Vector3(3f, 3f, 1f);
        }

        // 5. Configurar la cámara para el fondo
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.backgroundColor = new Color(0.02f, 0.02f, 0.08f);
            mainCam.orthographic = true;
            mainCam.orthographicSize = 5;
        }

        // 6. Mejorar UI Layout
        EnhancePanel("LoginPanel");
        EnhancePanel("RegisterPanel");
        EnhancePanel("MainMenuPanel");
        EnhancePanel("GameOverPanel");
        EnhancePanel("LeaderboardPanel");

        // 7. Crear botón Salir y texto Vidas en el GamePanel
        SetupGamePanel();

        Debug.Log("¡Mejoras visuales aplicadas con éxito!");
    }

    private static void SetTextureToSprite(string path, int pixelsPerUnit)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }
    }

    private static void EnhancePanel(string panelName)
    {
        GameObject panel = GameObject.Find(panelName);
        if (panel == null) return;

        // Fondo semi-transparente elegante
        Image img = panel.GetComponent<Image>();
        if (img != null)
        {
            img.color = new Color(0.05f, 0.05f, 0.12f, 0.9f);
        }

        // Agregar Vertical Layout Group
        VerticalLayoutGroup vlg = panel.GetComponent<VerticalLayoutGroup>();
        if (vlg == null) vlg = panel.AddComponent<VerticalLayoutGroup>();
        
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.spacing = 15;
        vlg.childControlHeight = false;
        vlg.childControlWidth = false;
        vlg.childForceExpandHeight = false;
        vlg.childForceExpandWidth = false;
        vlg.padding = new RectOffset(20, 20, 40, 40);

        // Mejorar los hijos
        foreach (Transform child in panel.transform)
        {
            RectTransform childRect = child.GetComponent<RectTransform>();
            
            // Ajustar tamaño de botones
            Button btn = child.GetComponent<Button>();
            if (btn != null && childRect != null)
            {
                childRect.sizeDelta = new Vector2(280, 45);
                
                Image btnImg = child.GetComponent<Image>();
                if (btnImg != null)
                {
                    btnImg.color = new Color(0.15f, 0.45f, 0.9f, 1f);
                }

                TextMeshProUGUI tmp = child.GetComponentInChildren<TextMeshProUGUI>();
                if (tmp != null)
                {
                    tmp.color = Color.white;
                    tmp.fontStyle = FontStyles.Bold;
                    tmp.fontSize = 18;
                }
            }

            // Ajustar tamaño de InputFields
            TMP_InputField input = child.GetComponent<TMP_InputField>();
            if (input != null && childRect != null)
            {
                childRect.sizeDelta = new Vector2(300, 40);
            }

            // Ajustar textos sueltos (títulos)
            TextMeshProUGUI text = child.GetComponent<TextMeshProUGUI>();
            if (text != null && btn == null && input == null)
            {
                if (text.fontSize > 30) text.fontSize = 28;
                if (text.fontSize > 24 && text.fontSize <= 30) text.fontSize = 22;
            }
        }
    }

    private static void SetupGamePanel()
    {
        GameObject gamePanel = GameObject.Find("GamePanel");
        if (gamePanel == null) return;

        // Hacer el fondo del GamePanel completamente transparente para ver el juego
        Image panelImg = gamePanel.GetComponent<Image>();
        if (panelImg != null)
        {
            panelImg.color = new Color(0, 0, 0, 0);
            panelImg.raycastTarget = false;
        }

        // Buscar UIManager y GameManager
        UIManager uiManager = FindObjectOfType<UIManager>();
        GameManager gameManager = FindObjectOfType<GameManager>();

        // Crear botón de Salir si no existe
        Transform existingQuitBtn = gamePanel.transform.Find("QuitBtn");
        if (existingQuitBtn == null && uiManager != null)
        {
            GameObject quitGO = new GameObject("QuitBtn");
            quitGO.transform.SetParent(gamePanel.transform, false);
            var rect = quitGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(10, -10);
            rect.sizeDelta = new Vector2(120, 40);
            
            var img = quitGO.AddComponent<Image>();
            img.color = new Color(0.8f, 0.2f, 0.2f, 0.9f);
            
            GameObject txtGO = new GameObject("Text");
            txtGO.transform.SetParent(quitGO.transform, false);
            var txtRect = txtGO.AddComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.sizeDelta = Vector2.zero;
            var tmp = txtGO.AddComponent<TextMeshProUGUI>();
            tmp.text = "Salir";
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = 18;
            tmp.fontStyle = FontStyles.Bold;

            var btn = quitGO.AddComponent<Button>();
            UnityAction action = (UnityAction)System.Delegate.CreateDelegate(typeof(UnityAction), uiManager, "OnQuitGameClicked");
            UnityEventTools.AddPersistentListener(btn.onClick, action);
        }

        // Crear texto de Vidas si no existe
        Transform existingLivesText = gamePanel.transform.Find("LivesText");
        if (existingLivesText == null && gameManager != null)
        {
            GameObject livesGO = new GameObject("LivesText");
            livesGO.transform.SetParent(gamePanel.transform, false);
            var rect = livesGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(1, 1);
            rect.anchorMax = new Vector2(1, 1);
            rect.pivot = new Vector2(1, 1);
            rect.anchoredPosition = new Vector2(-10, -10);
            rect.sizeDelta = new Vector2(200, 40);
            
            var tmp = livesGO.AddComponent<TextMeshProUGUI>();
            tmp.text = "Vidas: 3";
            tmp.color = Color.red;
            tmp.alignment = TextAlignmentOptions.Right;
            tmp.fontSize = 22;
            tmp.fontStyle = FontStyles.Bold;

            gameManager.livesText = tmp;
        }

        // Ajustar el ScoreText existente
        Transform scoreTextTransform = gamePanel.transform.Find("ScoreText");
        if (scoreTextTransform != null)
        {
            var scoreTmp = scoreTextTransform.GetComponent<TextMeshProUGUI>();
            if (scoreTmp != null)
            {
                scoreTmp.fontSize = 24;
                var scoreRect = scoreTextTransform.GetComponent<RectTransform>();
                if (scoreRect != null)
                {
                    scoreRect.anchorMin = new Vector2(0.5f, 1);
                    scoreRect.anchorMax = new Vector2(0.5f, 1);
                    scoreRect.pivot = new Vector2(0.5f, 1);
                    scoreRect.anchoredPosition = new Vector2(0, -10);
                }
            }
        }
    }
}
