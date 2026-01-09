using UnityEngine;

public class TerrainGenerator : MonoBehaviour
{
    [Header("Terrain Settings")]
    [SerializeField] private int width = 512;
    [SerializeField] private int depth = 512;
    [SerializeField] private int height = 60; // 地形の最大高さ
    [SerializeField] private float scale = 5f; // ノイズの粗さ（小さいほど緩やか）
    
    [Header("Village Features")]
    [SerializeField] private float flatness = 1.0f; // 平坦化の係数

    [Header("Texture Settings")]
    [SerializeField] private Color grassColor = new Color(0.3f, 0.8f, 0.3f);
    [SerializeField] private Color dirtColor = new Color(0.6f, 0.4f, 0.2f);
    [SerializeField] private Color rockColor = new Color(0.5f, 0.5f, 0.5f);

    [Header("Village Objects")]
    [SerializeField] private int houseCount = 20;
    [SerializeField] private Color wallColor = new Color(0.9f, 0.9f, 0.8f);
    [SerializeField] private Color roofColor = new Color(0.8f, 0.3f, 0.3f);

    [Header("Vegetation")]
    [SerializeField] private int treeCount = 100;
    [SerializeField] private Color trunkColor = new Color(0.4f, 0.3f, 0.1f);
    [SerializeField] private Color leafColor = new Color(0.1f, 0.6f, 0.1f);

    private Material wallMaterial;
    private Material roofMaterial;
    private Material trunkMaterial;
    private Material leafMaterial;

    void Start()
    {
        if (GameObject.Find("Generated Village Terrain"))
        {
            Debug.Log("Terrain already exists.");
            return;
        }

        CreateTerrain();
    }

    void CreateTerrain()
    {
        TerrainData terrainData = new TerrainData();
        terrainData.heightmapResolution = width + 1;
        terrainData.size = new Vector3(width, height, depth);
        
        // 1. 地形形状の生成
        terrainData.SetHeights(0, 0, GenerateHeights());

        // 2. テクスチャレイヤーの生成と適用
        terrainData.terrainLayers = GenerateTextureLayers();

        // 3. スプラットマップ（塗り分け）の生成
        GenerateSplatMap(terrainData);

        GameObject terrainObj = Terrain.CreateTerrainGameObject(terrainData);
        terrainObj.transform.position = Vector3.zero;
        terrainObj.name = "Generated Village Terrain";
        
        Terrain terrain = terrainObj.GetComponent<Terrain>();

        // 4. オブジェクトの配置
        PlaceHouses(terrain);
        PlaceTrees(terrain);

        Debug.Log("Village Terrain created with Textures, Houses, and Trees!");
    }

    float[,] GenerateHeights()
    {
        float[,] heights = new float[width, depth];
        float offsetX = Random.Range(0f, 9999f);
        float offsetY = Random.Range(0f, 9999f);

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < depth; z++)
            {
                heights[x, z] = CalculateHeight(x, z, offsetX, offsetY);
            }
        }
        return heights;
    }

    float CalculateHeight(int x, int z, float offsetX, float offsetY)
    {
        float xCoord = (float)x / width * scale + offsetX;
        float zCoord = (float)z / depth * scale + offsetY;

        float y = Mathf.PerlinNoise(xCoord, zCoord);
        return Mathf.Pow(y, flatness) * 0.5f; 
    }

    TerrainLayer[] GenerateTextureLayers()
    {
        TerrainLayer[] layers = new TerrainLayer[3];

        layers[0] = CreateLayer(grassColor, "Grass");
        layers[1] = CreateLayer(dirtColor, "Dirt");
        layers[2] = CreateLayer(rockColor, "Rock");

        return layers;
    }

    TerrainLayer CreateLayer(Color color, string layerName)
    {
        TerrainLayer layer = new TerrainLayer();
        
        Texture2D texture = new Texture2D(64, 64);
        Color[] pixels = new Color[64 * 64];
        for (int i = 0; i < pixels.Length; i++)
        {
            float noise = Random.Range(0.9f, 1.1f);
            pixels[i] = color * noise;
            pixels[i].a = 1f;
        }
        texture.SetPixels(pixels);
        texture.Apply();

        layer.diffuseTexture = texture;
        layer.tileSize = new Vector2(10, 10);
        layer.name = layerName;

        return layer;
    }

    void GenerateSplatMap(TerrainData terrainData)
    {
        float[,,] splatmapData = new float[terrainData.alphamapWidth, terrainData.alphamapHeight, terrainData.alphamapLayers];

        for (int y = 0; y < terrainData.alphamapHeight; y++)
        {
            for (int x = 0; x < terrainData.alphamapWidth; x++)
            {
                float y_01 = (float)y / (float)terrainData.alphamapHeight;
                float x_01 = (float)x / (float)terrainData.alphamapWidth;

                float heightVal = terrainData.GetHeight(y, x) / terrainData.size.y;
                float steepness = terrainData.GetSteepness(y_01, x_01);

                float[] splat = new float[3];
                float noise = Mathf.PerlinNoise(x * 0.05f, y * 0.05f);

                if (steepness > 30) 
                {
                    splat[2] = 1.0f; 
                }
                else if (heightVal > 0.4f) 
                {
                    splat[2] = heightVal; 
                    splat[1] = 1.0f - heightVal;
                }
                else
                {
                    splat[0] = 1.0f - (noise * 0.5f);
                    splat[1] = noise * 0.5f;
                }

                float sum = splat[0] + splat[1] + splat[2];
                for (int i = 0; i < 3; i++) splatmapData[x, y, i] = splat[i] / sum;
            }
        }

        terrainData.SetAlphamaps(0, 0, splatmapData);
    }

    void InitializeMaterials()
    {
        if (wallMaterial == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");

            wallMaterial = new Material(shader);
            wallMaterial.mainTexture = GenerateBuildingTexture(wallColor, "Noise");
            wallMaterial.color = Color.white;

            roofMaterial = new Material(shader);
            roofMaterial.mainTexture = GenerateBuildingTexture(roofColor, "Grid");
            roofMaterial.color = Color.white;

            trunkMaterial = new Material(shader);
            trunkMaterial.color = trunkColor;

            leafMaterial = new Material(shader);
            leafMaterial.mainTexture = GenerateBuildingTexture(leafColor, "Noise");
            leafMaterial.color = Color.white;
        }
    }

    void PlaceHouses(Terrain terrain)
    {
        InitializeMaterials();

        GameObject villageGroup = new GameObject("Village Houses");
        int placedCount = 0;
        int attempts = 0;

        while (placedCount < houseCount && attempts < 1000)
        {
            attempts++;
            
            float x = Random.Range(0, width);
            float z = Random.Range(0, depth);
            float y = terrain.SampleHeight(new Vector3(x, 0, z));

            float normX = x / width;
            float normZ = z / depth;
            float steepness = terrain.terrainData.GetSteepness(normX, normZ);

            if (steepness < 10 && y > 1.0f)
            {
                CreateHouse(new Vector3(x, y, z), villageGroup.transform);
                placedCount++;
            }
        }
        
        Debug.Log($"Placed {placedCount} houses.");
    }

    void PlaceTrees(Terrain terrain)
    {
        InitializeMaterials();

        GameObject treesGroup = new GameObject("Village Trees");
        int placedCount = 0;
        int attempts = 0;

        while (placedCount < treeCount && attempts < 2000)
        {
            attempts++;
            
            float x = Random.Range(0, width);
            float z = Random.Range(0, depth);
            float y = terrain.SampleHeight(new Vector3(x, 0, z));

            float normX = x / width;
            float normZ = z / depth;
            float steepness = terrain.terrainData.GetSteepness(normX, normZ);

            // 木は多少の傾斜(25度未満)でも生える
            if (steepness < 25 && y > 1.0f)
            {
                CreateTree(new Vector3(x, y, z), treesGroup.transform);
                placedCount++;
            }
        }
        Debug.Log($"Placed {placedCount} trees.");
    }

    void CreateTree(Vector3 position, Transform parent)
    {
        GameObject tree = new GameObject("Tree");
        tree.transform.position = position;
        tree.transform.parent = parent;

        // 幹 (Cylinder)
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "Trunk";
        trunk.transform.parent = tree.transform;
        trunk.transform.localPosition = new Vector3(0, 1.5f, 0);
        trunk.transform.localScale = new Vector3(0.5f, 1.5f, 0.5f);
        
        Renderer trunkRenderer = trunk.GetComponent<Renderer>();
        trunkRenderer.sharedMaterial = trunkMaterial;

        // 葉 (Sphere)
        GameObject leaves = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        leaves.name = "Leaves";
        leaves.transform.parent = tree.transform;
        leaves.transform.localPosition = new Vector3(0, 3.5f, 0); // 幹の上
        leaves.transform.localScale = new Vector3(2.5f, 2.5f, 2.5f);

        Renderer leafRenderer = leaves.GetComponent<Renderer>();
        leafRenderer.sharedMaterial = leafMaterial;
    }

    Texture2D GenerateBuildingTexture(Color baseColor, string pattern)
    {
        int res = 128;
        Texture2D tex = new Texture2D(res, res);
        Color[] pixels = new Color[res * res];

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float noise = Random.Range(0.9f, 1.1f);
                Color c = baseColor * noise;

                if (pattern == "Grid")
                {
                    if (x % 16 == 0 || y % 16 == 0) c *= 0.8f;
                }
                else if (pattern == "Noise")
                {
                    if (Random.value > 0.9f) c *= 0.95f;
                }

                c.a = 1f;
                pixels[y * res + x] = c;
            }
        }
        
        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    void CreateHouse(Vector3 position, Transform parent)
    {
        GameObject house = new GameObject("House");
        house.transform.position = position;
        house.transform.parent = parent;

        // 壁
        GameObject walls = GameObject.CreatePrimitive(PrimitiveType.Cube);
        walls.name = "Walls";
        walls.transform.parent = house.transform;
        walls.transform.localPosition = new Vector3(0, 1.5f, 0);
        walls.transform.localScale = new Vector3(4, 3, 4);
        
        Renderer wallRenderer = walls.GetComponent<Renderer>();
        wallRenderer.sharedMaterial = wallMaterial;

        // 屋根
        GameObject roof = new GameObject("Roof");
        roof.transform.parent = house.transform;
        roof.transform.localPosition = new Vector3(0, 3f, 0);
        
        MeshFilter meshFilter = roof.AddComponent<MeshFilter>();
        MeshRenderer meshRenderer = roof.AddComponent<MeshRenderer>();
        
        meshFilter.mesh = GeneratePrismMesh(4.5f, 2f);
        meshRenderer.sharedMaterial = roofMaterial;
    }

    Mesh GeneratePrismMesh(float width, float height)
    {
        Mesh mesh = new Mesh();
        float w = width / 2;
        float d = width / 2;
        float h = height;

        Vector3[] vertices = new Vector3[]
        {
            // Front
            new Vector3(-w, 0, -d), new Vector3(w, 0, -d), new Vector3(0, h, -d),
            // Back
            new Vector3(w, 0, d), new Vector3(-w, 0, d), new Vector3(0, h, d),
            // Left
            new Vector3(-w, 0, d), new Vector3(-w, 0, -d), new Vector3(0, h, -d), new Vector3(0, h, d),
            // Right
            new Vector3(w, 0, -d), new Vector3(w, 0, d), new Vector3(0, h, d), new Vector3(0, h, -d),
        };

        Vector2[] uvs = new Vector2[]
        {
            // Front (Triangle)
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 1),
            // Back (Triangle)
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 1),
            // Left (Quad)
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1),
            // Right (Quad)
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1),
        };

        int[] triangles = new int[]
        {
            // Front
            0, 2, 1,
            // Back
            3, 5, 4,
            // Left
            6, 8, 7, 6, 9, 8,
            // Right
            10, 12, 11, 10, 13, 12
        };

        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        
        return mesh;
    }
}
