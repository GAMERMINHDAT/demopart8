using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor tool that builds the entire Space Shooter game scene with one click.
/// Use: Menu -> Space Shooter -> Build Game Scene
/// </summary>
public class SpaceShooterSceneBuilder : EditorWindow
{
    [MenuItem("Space Shooter/Clean Up Scene")]
    public static void CleanUpScene()
    {
        string[] objectsToDestroy = {
            "Player", "FlyPathGroup", "EnemySpawner", "GameManager",
            "GameCanvas", "BoundaryTop", "BoundaryBottom", "BoundaryLeft", "BoundaryRight"
        };

        foreach (string name in objectsToDestroy)
        {
            GameObject[] objs = GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
            foreach (var obj in objs)
            {
                if (obj != null && obj.name == name)
                    Object.DestroyImmediate(obj);
            }
        }

        // Also destroy any clones
        GameObject[] allObjs = GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        foreach (var obj in allObjs)
        {
            if (obj != null && obj.name.Contains("(Clone)"))
                Object.DestroyImmediate(obj);
        }

        Debug.Log("Scene cleaned up!");
    }

    [MenuItem("Space Shooter/Build Game Scene")]
    public static void BuildScene()
    {
        if (!EditorUtility.DisplayDialog("Build Space Shooter",
            "This will clean up and rebuild all game objects. Continue?", "Yes", "Cancel"))
            return;

        // Clean up existing objects first
        CleanUpScene();

        // Ensure "Enemy" tag exists
        AddTag("Enemy");

        // === CAMERA SETUP (2D) ===
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = 7;
            cam.transform.position = new Vector3(0, 0, -10);
            cam.backgroundColor = new Color(0.05f, 0.05f, 0.15f); // Dark space blue
            cam.clearFlags = CameraClearFlags.SolidColor;
        }

        // === LAYERS & TAGS ===
        // We'll use Tag "Enemy" and "Player" which are built-in

        // === CREATE SPRITES ===
        Sprite playerSprite = CreateTriangleSprite(Color.cyan, "PlayerSprite", true);
        Sprite enemyRedSprite = CreateTriangleSprite(new Color(1f, 0.3f, 0.2f), "EnemyRedSprite", false);
        Sprite enemyBlueSprite = CreateTriangleSprite(new Color(0.3f, 0.5f, 1f), "EnemyBlueSprite", false);
        Sprite bossSprite = CreateDiamondSprite(new Color(1f, 0.2f, 0.8f), "BossSprite");
        Sprite bulletPlayerSprite = CreateBulletSprite(Color.yellow, "BulletPlayerSprite");
        Sprite bulletEnemySprite = CreateBulletSprite(Color.red, "BulletEnemySprite");

        // === PLAYER ===
        GameObject player = CreatePlayer(playerSprite, bulletPlayerSprite);

        // === FLYPATHS ===
        GameObject flyPathGroup = new GameObject("FlyPathGroup");
        FlyPath flyPath0 = CreateFlyPath(flyPathGroup.transform, "FlyPath (0)", new Vector3[]
        {
            new Vector3(-3, 8, 0),
            new Vector3(-3, 4, 0),
            new Vector3(-1, 2, 0),
            new Vector3(2, 3, 0),
            new Vector3(3, 1, 0),
            new Vector3(1, -1, 0),
            new Vector3(-2, -3, 0),
            new Vector3(-2, -8, 0)
        });

        FlyPath flyPath1 = CreateFlyPath(flyPathGroup.transform, "FlyPath (1)", new Vector3[]
        {
            new Vector3(3, 8, 0),
            new Vector3(3, 4, 0),
            new Vector3(1, 2, 0),
            new Vector3(-2, 3, 0),
            new Vector3(-3, 1, 0),
            new Vector3(-1, -1, 0),
            new Vector3(2, -3, 0),
            new Vector3(2, -8, 0)
        });

        FlyPath flyPath2 = CreateFlyPath(flyPathGroup.transform, "FlyPath (2)", new Vector3[]
        {
            new Vector3(0, 8, 0),
            new Vector3(-2, 5, 0),
            new Vector3(2, 3, 0),
            new Vector3(-2, 1, 0),
            new Vector3(2, -1, 0),
            new Vector3(0, -3, 0),
            new Vector3(0, -8, 0)
        });

        FlyPath flyPath3 = CreateFlyPath(flyPathGroup.transform, "FlyPath (3)", new Vector3[]
        {
            new Vector3(-4, 8, 0),
            new Vector3(-1, 5, 0),
            new Vector3(1, 5, 0),
            new Vector3(3, 3, 0),
            new Vector3(3, 0, 0),
            new Vector3(0, -2, 0),
            new Vector3(-3, -5, 0),
            new Vector3(-3, -8, 0)
        });

        // === ENEMY PREFABS ===
        GameObject enemyRedPrefab = CreateEnemyPrefab("EnemyRed", enemyRedSprite, bulletEnemySprite, 10f, 1.5f);
        GameObject enemyBluePrefab = CreateEnemyPrefab("EnemyBlue", enemyBlueSprite, bulletEnemySprite, 15f, 1.2f);
        GameObject bossPrefab = CreateBossPrefab("Boss", bossSprite, bulletEnemySprite);

        // === WAVE DATA (ScriptableObjects) ===
        string dataPath = "Assets/WaveData";
        if (!AssetDatabase.IsValidFolder(dataPath))
            AssetDatabase.CreateFolder("Assets", "WaveData");

        WaveData wave0 = CreateWaveData(dataPath, "Wave_01", enemyRedPrefab, 3, new Vector3(0, 1.5f, 0), 0, 2f, 5f, false);
        WaveData wave1 = CreateWaveData(dataPath, "Wave_02", enemyBluePrefab, 4, new Vector3(0, 1.5f, 0), 1, 1.5f, 5f, false);
        WaveData wave2 = CreateWaveData(dataPath, "Wave_03", enemyRedPrefab, 5, new Vector3(0, 1.2f, 0), 2, 2.5f, 4f, false);
        WaveData wave3 = CreateWaveData(dataPath, "Wave_04", enemyBluePrefab, 4, new Vector3(0, 1.5f, 0), 3, 2f, 4f, false);
        WaveData wave4 = CreateWaveData(dataPath, "Wave_05", enemyRedPrefab, 6, new Vector3(0, 1f, 0), 0, 3f, 5f, false);
        WaveData waveBoss = CreateWaveData(dataPath, "Wave_Boss", bossPrefab, 1, Vector3.zero, 1, 0.5f, 0f, true, 50f);

        // === ENEMY SPAWNER ===
        GameObject spawnerObj = new GameObject("EnemySpawner");
        EnemySpawner spawner = spawnerObj.AddComponent<EnemySpawner>();
        spawner.flyPaths = new FlyPath[] { flyPath0, flyPath1, flyPath2, flyPath3 };
        spawner.waveDataList = new WaveData[] { wave0, wave1, wave2, wave3, wave4, waveBoss };

        // === GAME MANAGER ===
        GameObject gmObj = new GameObject("GameManager");
        GameManager gm = gmObj.AddComponent<GameManager>();
        gm.survivalTime = 90f;

        // Create Win/GameOver UI
        GameObject canvasGO = CreateGameUI(gm);

        // === BOUNDARIES (invisible walls) ===
        CreateBoundaries();

        // === SAVE PREFABS ===
        string prefabPath = "Assets/Prefabs";
        if (!AssetDatabase.IsValidFolder(prefabPath))
            AssetDatabase.CreateFolder("Assets", "Prefabs");

        SavePrefab(enemyRedPrefab, prefabPath + "/EnemyRed.prefab");
        SavePrefab(enemyBluePrefab, prefabPath + "/EnemyBlue.prefab");
        SavePrefab(bossPrefab, prefabPath + "/Boss.prefab");

        // Destroy temp scene instances of prefabs (spawner will instantiate them)
        Object.DestroyImmediate(enemyRedPrefab);
        Object.DestroyImmediate(enemyBluePrefab);
        Object.DestroyImmediate(bossPrefab);

        // Reassign prefab references from saved assets
        GameObject redPrefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath + "/EnemyRed.prefab");
        GameObject bluePrefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath + "/EnemyBlue.prefab");
        GameObject bossPrefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath + "/Boss.prefab");

        // Update WaveData references to use saved prefabs
        wave0.enemyPrefab = redPrefabAsset;
        wave2.enemyPrefab = redPrefabAsset;
        wave4.enemyPrefab = redPrefabAsset;
        wave1.enemyPrefab = bluePrefabAsset;
        wave3.enemyPrefab = bluePrefabAsset;
        waveBoss.enemyPrefab = bossPrefabAsset;

        EditorUtility.SetDirty(wave0);
        EditorUtility.SetDirty(wave1);
        EditorUtility.SetDirty(wave2);
        EditorUtility.SetDirty(wave3);
        EditorUtility.SetDirty(wave4);
        EditorUtility.SetDirty(waveBoss);

        // Create bullet prefab
        GameObject bulletPrefab = CreateBulletPrefab("PlayerBullet", bulletPlayerSprite, Vector2.up, 8f, true);
        SavePrefab(bulletPrefab, prefabPath + "/PlayerBullet.prefab");
        Object.DestroyImmediate(bulletPrefab);

        GameObject enemyBulletPrefab = CreateBulletPrefab("EnemyBullet", bulletEnemySprite, Vector2.down, 5f, false);
        SavePrefab(enemyBulletPrefab, prefabPath + "/EnemyBullet.prefab");
        Object.DestroyImmediate(enemyBulletPrefab);

        // Assign bullet prefab to player shooting
        GameObject playerBulletAsset = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath + "/PlayerBullet.prefab");
        PlayerShooting playerShooting = player.GetComponent<PlayerShooting>();
        if (playerShooting != null)
            playerShooting.bulletPrefab = playerBulletAsset;

        // Assign bullet prefab to boss
        GameObject enemyBulletAsset = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath + "/EnemyBullet.prefab");
        // Update boss prefab
        BossEnemy bossComp = bossPrefabAsset.GetComponent<BossEnemy>();
        if (bossComp != null)
        {
            bossComp.bulletPrefab = enemyBulletAsset;
            EditorUtility.SetDirty(bossPrefabAsset);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        EditorUtility.DisplayDialog("Done!", "Space Shooter scene built!\n\nPress ▶ Play to start the game.", "OK");
    }

    // ===========================
    // HELPER METHODS
    // ===========================

    static Sprite CreateTriangleSprite(Color color, string name, bool pointUp)
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color[] pixels = new Color[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                int cy = pointUp ? y : (size - 1 - y);
                float halfWidth = (float)cy / size * (size / 2f);
                float center = size / 2f;

                if (x >= center - halfWidth && x <= center + halfWidth && cy > 2)
                    pixels[y * size + x] = color;
                else
                    pixels[y * size + x] = Color.clear;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        // Save texture as asset
        string path = $"Assets/Sprites";
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder("Assets", "Sprites");

        string texPath = $"{path}/{name}.png";
        System.IO.File.WriteAllBytes(texPath, tex.EncodeToPNG());
        AssetDatabase.Refresh();

        TextureImporter importer = AssetImporter.GetAtPath(texPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 32;
            importer.filterMode = FilterMode.Point;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(texPath);
    }

    static Sprite CreateDiamondSprite(Color color, string name)
    {
        int size = 48;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color[] pixels = new Color[size * size];

        float center = size / 2f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Abs(x - center);
                float dy = Mathf.Abs(y - center);
                if ((dx / (size / 2f) + dy / (size / 2f)) <= 1f)
                {
                    // Gradient edge glow
                    float dist = dx / (size / 2f) + dy / (size / 2f);
                    Color c = Color.Lerp(color, Color.white, dist > 0.7f ? (dist - 0.7f) * 2f : 0f);
                    pixels[y * size + x] = c;
                }
                else
                    pixels[y * size + x] = Color.clear;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        string path = "Assets/Sprites";
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder("Assets", "Sprites");

        string texPath = $"{path}/{name}.png";
        System.IO.File.WriteAllBytes(texPath, tex.EncodeToPNG());
        AssetDatabase.Refresh();

        TextureImporter importer = AssetImporter.GetAtPath(texPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 32;
            importer.filterMode = FilterMode.Point;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(texPath);
    }

    static Sprite CreateBulletSprite(Color color, string name)
    {
        int w = 4, h = 12;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color[] pixels = new Color[w * h];

        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                pixels[y * w + x] = color;

        tex.SetPixels(pixels);
        tex.Apply();

        string path = "Assets/Sprites";
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder("Assets", "Sprites");

        string texPath = $"{path}/{name}.png";
        System.IO.File.WriteAllBytes(texPath, tex.EncodeToPNG());
        AssetDatabase.Refresh();

        TextureImporter importer = AssetImporter.GetAtPath(texPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 16;
            importer.filterMode = FilterMode.Point;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(texPath);
    }

    static GameObject CreatePlayer(Sprite sprite, Sprite bulletSprite)
    {
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0, -5, 0);
        player.layer = LayerMask.NameToLayer("Default");

        SpriteRenderer sr = player.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 10;

        BoxCollider2D col = player.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.8f, 0.8f);
        col.isTrigger = true;

        Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;

        player.AddComponent<PlayerMovement>();
        player.AddComponent<PlayerShooting>();
        player.AddComponent<PlayerHealth>();

        return player;
    }

    static GameObject CreateEnemyPrefab(string name, Sprite sprite, Sprite bulletSprite, float health, float attackRate)
    {
        GameObject enemy = new GameObject(name);
        enemy.tag = "Enemy";
        enemy.layer = LayerMask.NameToLayer("Default");

        SpriteRenderer sr = enemy.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 9;

        BoxCollider2D col = enemy.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.8f, 0.8f);
        col.isTrigger = true;

        Rigidbody2D rb = enemy.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;

        enemy.AddComponent<FlyPathAgent>();
        EnemyHealth eh = enemy.AddComponent<EnemyHealth>();
        eh.maxHealth = health;

        return enemy;
    }

    static GameObject CreateBossPrefab(string name, Sprite sprite, Sprite bulletSprite)
    {
        GameObject boss = new GameObject(name);
        boss.tag = "Enemy";
        boss.layer = LayerMask.NameToLayer("Default");
        boss.transform.localScale = new Vector3(2f, 2f, 1f);

        SpriteRenderer sr = boss.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 9;

        BoxCollider2D col = boss.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1.2f, 1.2f);
        col.isTrigger = true;

        Rigidbody2D rb = boss.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;

        boss.AddComponent<FlyPathAgent>();

        BossEnemy be = boss.AddComponent<BossEnemy>();
        be.health = 50f;
        be.attackRate = 0.8f;
        be.bulletsPerShot = 5;
        be.spreadAngle = 60f;
        be.bulletSpeed = 4f;

        EnemyHealth eh = boss.AddComponent<EnemyHealth>();
        eh.maxHealth = 50f;

        return boss;
    }

    static GameObject CreateBulletPrefab(string name, Sprite sprite, Vector2 direction, float speed, bool isPlayer)
    {
        GameObject bullet = new GameObject(name);

        SpriteRenderer sr = bullet.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 8;

        BoxCollider2D col = bullet.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.2f, 0.5f);
        col.isTrigger = true;

        Rigidbody2D rb = bullet.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;

        Bullet bulletComp = bullet.AddComponent<Bullet>();
        bulletComp.speed = speed;
        bulletComp.direction = direction;
        bulletComp.isPlayerBullet = isPlayer;
        bulletComp.damage = isPlayer ? 5f : 10f;

        return bullet;
    }

    static FlyPath CreateFlyPath(Transform parent, string name, Vector3[] positions)
    {
        GameObject pathObj = new GameObject(name);
        pathObj.transform.SetParent(parent);
        FlyPath flyPath = pathObj.AddComponent<FlyPath>();

        Waypoint[] waypoints = new Waypoint[positions.Length];
        for (int i = 0; i < positions.Length; i++)
        {
            GameObject wp = new GameObject($"Waypoint ({i})");
            wp.transform.SetParent(pathObj.transform);
            wp.transform.position = positions[i];
            waypoints[i] = wp.AddComponent<Waypoint>();
        }

        flyPath.waypoints = waypoints;
        return flyPath;
    }

    static WaveData CreateWaveData(string folder, string name, GameObject prefab,
        int count, Vector3 offset, int pathIndex, float speed, float delay, bool isBoss, float bossHp = 50f)
    {
        WaveData data = ScriptableObject.CreateInstance<WaveData>();
        data.enemyPrefab = prefab;
        data.numberOfEnemy = count;
        data.formationOffset = offset;
        data.flyPathIndex = pathIndex;
        data.speed = speed;
        data.nextWaveDelay = delay;
        data.isBossWave = isBoss;
        data.bossHealth = bossHp;

        AssetDatabase.CreateAsset(data, $"{folder}/{name}.asset");
        return data;
    }

    static GameObject CreateGameUI(GameManager gm)
    {
        // Canvas
        GameObject canvasObj = new GameObject("GameCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        // Game Over panel
        GameObject goPanel = CreateUIPanel(canvasObj.transform, "CanvasGameOver", "GAME OVER", Color.red);
        goPanel.SetActive(false);
        gm.canvasGameOver = goPanel;

        // Win panel
        GameObject winPanel = CreateUIPanel(canvasObj.transform, "CanvasGameWin", "YOU WIN!", Color.green);
        winPanel.SetActive(false);
        gm.canvasGameWin = winPanel;

        // Timer text
        GameObject timerObj = new GameObject("TimerText");
        timerObj.transform.SetParent(canvasObj.transform, false);
        UnityEngine.UI.Text timerText = timerObj.AddComponent<UnityEngine.UI.Text>();
        timerText.text = "TIME: 90";
        timerText.fontSize = 24;
        timerText.color = Color.white;
        timerText.alignment = TextAnchor.UpperRight;
        timerText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        RectTransform timerRect = timerObj.GetComponent<RectTransform>();
        timerRect.anchorMin = new Vector2(0.7f, 0.9f);
        timerRect.anchorMax = new Vector2(1f, 1f);
        timerRect.offsetMin = Vector2.zero;
        timerRect.offsetMax = Vector2.zero;

        // HP text
        GameObject hpObj = new GameObject("HPText");
        hpObj.transform.SetParent(canvasObj.transform, false);
        UnityEngine.UI.Text hpText = hpObj.AddComponent<UnityEngine.UI.Text>();
        hpText.text = "HP: 100";
        hpText.fontSize = 24;
        hpText.color = Color.green;
        hpText.alignment = TextAnchor.UpperLeft;
        hpText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        RectTransform hpRect = hpObj.GetComponent<RectTransform>();
        hpRect.anchorMin = new Vector2(0f, 0.9f);
        hpRect.anchorMax = new Vector2(0.3f, 1f);
        hpRect.offsetMin = new Vector2(10, 0);
        hpRect.offsetMax = Vector2.zero;

        // Add HUD updater
        GameHUD hud = canvasObj.AddComponent<GameHUD>();
        hud.timerText = timerText;
        hud.hpText = hpText;

        return canvasObj;
    }

    static GameObject CreateUIPanel(Transform parent, string name, string message, Color textColor)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);

        UnityEngine.UI.Image img = panel.AddComponent<UnityEngine.UI.Image>();
        img.color = new Color(0, 0, 0, 0.8f);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(panel.transform, false);
        UnityEngine.UI.Text text = textObj.AddComponent<UnityEngine.UI.Text>();
        text.text = message;
        text.fontSize = 48;
        text.color = textColor;
        text.alignment = TextAnchor.MiddleCenter;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        return panel;
    }

    static void CreateBoundaries()
    {
        // Top
        CreateBoundaryWall("BoundaryTop", new Vector3(0, 8, 0), new Vector2(20, 1));
        // Bottom
        CreateBoundaryWall("BoundaryBottom", new Vector3(0, -8, 0), new Vector2(20, 1));
        // Left
        CreateBoundaryWall("BoundaryLeft", new Vector3(-6, 0, 0), new Vector2(1, 20));
        // Right
        CreateBoundaryWall("BoundaryRight", new Vector3(6, 0, 0), new Vector2(1, 20));
    }

    static void CreateBoundaryWall(string name, Vector3 position, Vector2 size)
    {
        GameObject wall = new GameObject(name);
        wall.transform.position = position;
        BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
        col.size = size;
        col.isTrigger = true;
        wall.AddComponent<BulletDestroyer>();
    }

    static void SavePrefab(GameObject obj, string path)
    {
        PrefabUtility.SaveAsPrefabAsset(obj, path);
    }

    static void AddTag(string tag)
    {
        // Check if tag already exists
        foreach (string t in UnityEditorInternal.InternalEditorUtility.tags)
        {
            if (t == tag) return;
        }

        // Add tag via TagManager
        SerializedObject tagManager = new SerializedObject(
            AssetDatabase.LoadMainAssetAtPath("ProjectSettings/TagManager.asset"));
        SerializedProperty tagsProp = tagManager.FindProperty("tags");

        tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
        SerializedProperty newTag = tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1);
        newTag.stringValue = tag;

        tagManager.ApplyModifiedProperties();
        Debug.Log($"Tag '{tag}' added successfully!");
    }
}
