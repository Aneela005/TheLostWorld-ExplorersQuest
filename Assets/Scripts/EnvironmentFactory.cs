using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds the expansive 220m x 220m 3D adventure environment: sculpted Terrain with river canyon,
/// secondary stream gap, elevated upper ruins plateau, cliff walls, PBR materials with normal maps,
/// reflective water, cliff waterfall with mist particles, dense trees, glowing mushrooms,
/// spiky poison plants, moving floating log platforms, checkpoints, ruins arches, and Knowledge Crystal shrine.
/// </summary>
public static class EnvironmentFactory
{
    public const float TerrainWidth = 220f;
    public const float TerrainLength = 220f;
    public const float TerrainMaxHeight = 32f;
    public static readonly Vector3 TerrainOrigin = new Vector3(-110f, 0f, -55f);

    public const float BaseClearingHeight = 5.0f;
    public const float UpperPlateauHeight = 10.5f;

    public const float RiverCenterZ = 21.0f;
    public const float RiverWaterY = 2.60f;

    public const float StreamCenterZ = 51.0f;
    public const float StreamWaterY = 4.20f;

    public static float GetRiverZAtX(float worldX)
    {
        float bend = Mathf.Sin(worldX * 0.065f) * 2.2f * Mathf.SmoothStep(0f, 1f, Mathf.Abs(worldX) / 18f);
        return RiverCenterZ + bend;
    }

    public static float GetStreamZAtX(float worldX)
    {
        float bend = Mathf.Cos(worldX * 0.08f) * 1.1f * Mathf.SmoothStep(0f, 1f, Mathf.Abs(worldX) / 14f);
        return StreamCenterZ + bend;
    }

    public static float EvaluateWorldHeight(float wx, float wz)
    {
        // Base elevation transitions from South/Mid clearings (5m) to Upper Plateau (10.5m)
        float h = BaseClearingHeight;

        if (wz > 71f)
        {
            float rampT = Mathf.Clamp01((wz - 71f) / 15f);
            float smoothRamp = 0.5f - 0.5f * Mathf.Cos(rampT * Mathf.PI);
            h = Mathf.Lerp(BaseClearingHeight, UpperPlateauHeight, smoothRamp);
        }

        // Cliff wall ridge at Z = 71f outside the Stone Gate pass (|wx| > 4.6)
        float distGateZ = Mathf.Abs(wz - 71.5f);
        if (distGateZ < 5.5f && Mathf.Abs(wx) > 4.2f)
        {
            float wallZFactor = 1f - (distGateZ / 5.5f);
            float wallXFactor = Mathf.SmoothStep(0f, 1f, (Mathf.Abs(wx) - 4.2f) / 3.5f);
            h += wallZFactor * wallXFactor * 9.5f;
        }

        // Subtle organic ground undulation
        float microNoise = (Mathf.PerlinNoise(wx * 0.055f + 12.3f, wz * 0.055f + 45.7f) - 0.5f) * 0.55f;

        // Playable corridor mask: X in [-20, 20], Z in [-32, 125]
        float dxOut = Mathf.Max(0f, Mathf.Abs(wx) - 18f);
        float dzOut = wz < -32f ? (-32f - wz) : (wz > 125f ? (wz - 125f) : 0f);
        float outDist = Mathf.Sqrt(dxOut * dxOut + dzOut * dzOut);
        float hillMask = Mathf.SmoothStep(0f, 1f, outDist / 18f);

        // Surrounding rolling hills & canyon cliffs
        float n1 = Mathf.PerlinNoise(wx * 0.018f + 100f, wz * 0.018f + 100f);
        float n2 = Mathf.PerlinNoise(wx * 0.050f + 200f, wz * 0.050f + 200f) * 0.45f;
        float hillHeight = Mathf.Pow(Mathf.Clamp01(n1 * 0.72f + n2 * 0.42f), 1.25f) * 19.5f;

        // Extra high waterfall cliff on West canyon side (-45..-21, Z 12..30)
        if (wx < -20f && wz > 10f && wz < 32f)
        {
            float wfCliff = Mathf.SmoothStep(0f, 1f, (-20f - wx) / 8f)
                          * Mathf.Sin(Mathf.Clamp01((wz - 10f) / 22f) * Mathf.PI);
            hillHeight = Mathf.Max(hillHeight, wfCliff * 14.5f);
        }

        h += microNoise * (0.25f + 0.75f * hillMask) + hillHeight * hillMask;

        // Gentle temple shrine mound at (0, 116)
        float distShrine = Vector2.Distance(new Vector2(wx, wz), new Vector2(0f, 116f));
        if (distShrine < 8.5f)
        {
            float mound = Mathf.Cos((distShrine / 8.5f) * Mathf.PI * 0.5f);
            h += mound * mound * 0.45f;
        }

        // Deep River Canyon around Z = 21
        float riverZ = GetRiverZAtX(wx);
        float distRiver = Mathf.Abs(wz - riverZ);
        float riverHalfW = 6.6f;
        if (distRiver < riverHalfW)
        {
            float t = distRiver / riverHalfW;
            float profile = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI);
            float riverFloor = 0.65f + (Mathf.PerlinNoise(wx * 0.14f, wz * 0.14f) - 0.5f) * 0.25f;
            h = Mathf.Lerp(riverFloor, h, profile);
        }

        // Secondary Stream Gap around Z = 51 (within valley X [-38, 38])
        if (Mathf.Abs(wx) < 42f)
        {
            float streamZ = GetStreamZAtX(wx);
            float distStream = Mathf.Abs(wz - streamZ);
            float streamHalfW = 4.7f;
            if (distStream < streamHalfW)
            {
                float t = distStream / streamHalfW;
                float profile = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI);
                float xFade = Mathf.SmoothStep(1f, 0f, Mathf.Max(0f, Mathf.Abs(wx) - 26f) / 16f);
                float streamFloor = 2.40f + (Mathf.PerlinNoise(wx * 0.18f, wz * 0.18f) - 0.5f) * 0.20f;
                float carved = Mathf.Lerp(streamFloor, h, profile);
                h = Mathf.Lerp(h, carved, xFade);
            }
        }

        return Mathf.Clamp(h, 0.15f, TerrainMaxHeight - 0.5f);
    }

    private static float DistanceToTrail(float wx, float wz)
    {
        float minD = 999f;

        // Main exploration trail from Z = -28 to Z = 116
        if (wz >= -30f && wz <= 117f)
        {
            float curveX = Mathf.Sin(wz * 0.11f) * 1.45f;
            // Straighten across bridge (13..29), stream (45..57), stone gate (69..75), and shrine (110..118)
            if ((wz > 12f && wz < 30f) || (wz > 44f && wz < 58f) || (wz > 68f && wz < 76f) || wz > 109f)
                curveX *= 0.12f;
            minD = Mathf.Min(minD, Mathf.Abs(wx - curveX));
        }

        // Branch to Quest 1 Clue Tablet (-4.5, -11)
        minD = Mathf.Min(minD, DistancePointToSegment(new Vector2(wx, wz), new Vector2(0f, -15f), new Vector2(-4.5f, -11f)));
        minD = Mathf.Min(minD, DistancePointToSegment(new Vector2(wx, wz), new Vector2(-4.5f, -11f), new Vector2(0f, -4f)));
        // Branch to Ranger Leo (5.5, 10.5)
        minD = Mathf.Min(minD, DistancePointToSegment(new Vector2(wx, wz), new Vector2(0f, 6f), new Vector2(5.5f, 10.5f)));
        minD = Mathf.Min(minD, DistancePointToSegment(new Vector2(wx, wz), new Vector2(5.5f, 10.5f), new Vector2(0f, 14f)));
        // Branch to Ruins Obelisk (-3.5, 63)
        minD = Mathf.Min(minD, DistancePointToSegment(new Vector2(wx, wz), new Vector2(0f, 58f), new Vector2(-3.5f, 63f)));
        minD = Mathf.Min(minD, DistancePointToSegment(new Vector2(wx, wz), new Vector2(-3.5f, 63f), new Vector2(0f, 69f)));
        // Branch to Scholar Maya (5.0, 95)
        minD = Mathf.Min(minD, DistancePointToSegment(new Vector2(wx, wz), new Vector2(0f, 90f), new Vector2(5.0f, 95f)));
        minD = Mathf.Min(minD, DistancePointToSegment(new Vector2(wx, wz), new Vector2(5.0f, 95f), new Vector2(0f, 102f)));

        return minD;
    }

    private static float DistancePointToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float lenSq = ab.sqrMagnitude;
        if (lenSq < 0.0001f) return Vector2.Distance(p, a);
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq);
        return Vector2.Distance(p, a + ab * t);
    }

    public static Terrain CreateJungleTerrain(
        Func<UnityEngine.Object, string, UnityEngine.Object> persistAsset = null)
    {
        TerrainData td = new TerrainData();
        td.name = "Level1_TerrainData";
        int hmRes = 513;
        td.heightmapResolution = hmRes;
        td.size = new Vector3(TerrainWidth, TerrainMaxHeight, TerrainLength);

        float[,] heights = new float[hmRes, hmRes];
        for (int z = 0; z < hmRes; z++)
        {
            float wz = TerrainOrigin.z + ((float)z / (hmRes - 1)) * TerrainLength;
            for (int x = 0; x < hmRes; x++)
            {
                float wx = TerrainOrigin.x + ((float)x / (hmRes - 1)) * TerrainWidth;
                heights[z, x] = EvaluateWorldHeight(wx, wz) / TerrainMaxHeight;
            }
        }
        td.SetHeights(0, 0, heights);

        TerrainLayer grassLayer = CreateTerrainLayer(
            "Layer_JungleGrass",
            new Color(0.15f, 0.42f, 0.14f), new Color(0.25f, 0.56f, 0.20f),
            9f, 2.2f, 14f, 1, persistAsset);

        TerrainLayer dirtLayer = CreateTerrainLayer(
            "Layer_DirtTrail",
            new Color(0.36f, 0.25f, 0.14f), new Color(0.52f, 0.38f, 0.23f),
            12f, 2.8f, 9f, 2, persistAsset);

        TerrainLayer rockLayer = CreateTerrainLayer(
            "Layer_CliffStone",
            new Color(0.27f, 0.28f, 0.26f), new Color(0.45f, 0.44f, 0.40f),
            11f, 3.8f, 12f, 3, persistAsset);

        TerrainLayer mossLayer = CreateTerrainLayer(
            "Layer_ForestMoss",
            new Color(0.10f, 0.27f, 0.11f), new Color(0.19f, 0.35f, 0.14f),
            10f, 2.4f, 14f, 4, persistAsset);

        td.terrainLayers = new TerrainLayer[] { grassLayer, dirtLayer, rockLayer, mossLayer };

        int alphaRes = 512;
        td.alphamapResolution = alphaRes;
        float[,,] splat = new float[alphaRes, alphaRes, 4];

        for (int z = 0; z < alphaRes; z++)
        {
            float nz = (float)z / (alphaRes - 1);
            float wz = TerrainOrigin.z + nz * TerrainLength;
            for (int x = 0; x < alphaRes; x++)
            {
                float nx = (float)x / (alphaRes - 1);
                float wx = TerrainOrigin.x + nx * TerrainWidth;

                float worldH = td.GetInterpolatedHeight(nx, nz);
                float steepness = td.GetSteepness(nx, nz);

                float dPath = DistanceToTrail(wx, wz);
                float pathNoise = (Mathf.PerlinNoise(wx * 0.45f, wz * 0.45f) - 0.5f) * 0.75f;
                bool aboveWater = worldH > StreamWaterY + 0.5f;
                float dirtW = aboveWater ? Mathf.Clamp01(1f - (dPath + pathNoise - 1.3f) / 1.4f) : 0f;

                float underWaterRock = Mathf.Clamp01((StreamWaterY + 0.6f - worldH) / 1.2f);
                float slopeRock = Mathf.Clamp01((steepness - 20f) / 16f);
                // Upper stone plateau courtyard stone tint
                float plateauStone = (wz > 88f && wz < 123f && Mathf.Abs(wx) < 16f)
                    ? Mathf.Clamp01(Mathf.PerlinNoise(wx * 0.12f, wz * 0.12f) * 0.55f) * (1f - dirtW)
                    : 0f;
                float rockW = Mathf.Clamp01(Mathf.Max(Mathf.Max(underWaterRock, slopeRock), plateauStone));

                float forestNoise = Mathf.PerlinNoise(wx * 0.08f + 50f, wz * 0.08f + 50f);
                float hillFactor = Mathf.Clamp01((worldH - 6.0f) / 8.0f);
                float mossW = Mathf.Clamp01(forestNoise * 0.55f + hillFactor * 0.45f) * (1f - dirtW) * (1f - rockW);

                float grassW = Mathf.Max(0.01f, (1f - rockW) * (1f - dirtW) - mossW);
                float total = grassW + dirtW + rockW + mossW;
                splat[z, x, 0] = grassW / total;
                splat[z, x, 1] = dirtW / total;
                splat[z, x, 2] = rockW / total;
                splat[z, x, 3] = mossW / total;
            }
        }
        td.SetAlphamaps(0, 0, splat);

        if (persistAsset != null)
            td = (TerrainData)persistAsset(td, "Level1_TerrainData");

        GameObject terrainGO = Terrain.CreateTerrainGameObject(td);
        terrainGO.name = "JungleTerrain";
        terrainGO.transform.position = TerrainOrigin;

        Terrain terrain = terrainGO.GetComponent<Terrain>();
        terrain.heightmapPixelError = 3f;
        terrain.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        terrain.drawInstanced = true;

        return terrain;
    }

    private static TerrainLayer CreateTerrainLayer(
        string name,
        Color cA,
        Color cB,
        float noiseScale,
        float normalStrength,
        float tileSize,
        int seed,
        Func<UnityEngine.Object, string, UnityEngine.Object> persistAsset)
    {
        Texture2D diffuse = ProceduralMeshUtils.CreateNoiseTexture(name + "_Albedo", 256, cA, cB, noiseScale, seed);
        Texture2D normal = ProceduralMeshUtils.CreateNormalMap(name + "_Normal", 256, noiseScale * 1.2f, normalStrength, seed + 10);

        if (persistAsset != null)
        {
            diffuse = (Texture2D)persistAsset(diffuse, diffuse.name);
            normal = (Texture2D)persistAsset(normal, normal.name);
        }

        TerrainLayer layer = new TerrainLayer
        {
            name = name,
            diffuseTexture = diffuse,
            normalMapTexture = normal,
            tileSize = new Vector2(tileSize, tileSize),
            metallic = 0f,
            smoothness = 0.10f
        };

        if (persistAsset != null)
            layer = (TerrainLayer)persistAsset(layer, name);

        return layer;
    }

    public static GameObject CreateRiverAndStreamWater(
        Func<Mesh, string, Mesh> persistMesh = null,
        Func<Material, string, Material> persistMat = null,
        Func<UnityEngine.Object, string, UnityEngine.Object> persistAsset = null)
    {
        GameObject waterGroup = new GameObject("JungleWaterways");

        Texture2D waterAlbedo = ProceduralMeshUtils.CreateNoiseTexture(
            "Water_Albedo", 256,
            new Color(0.05f, 0.34f, 0.56f, 0.80f),
            new Color(0.11f, 0.52f, 0.72f, 0.74f),
            6f, 77);
        Texture2D waterNormal = ProceduralMeshUtils.CreateNormalMap("Water_Normal", 256, 7f, 2.4f, 88);
        if (persistAsset != null)
        {
            waterAlbedo = (Texture2D)persistAsset(waterAlbedo, "Water_Albedo");
            waterNormal = (Texture2D)persistAsset(waterNormal, "Water_Normal");
        }

        Material waterMat = MakeTransparentMat("RiverWater_Mat", new Color(0.18f, 0.62f, 0.85f, 0.80f), 0.93f, null);
        waterMat.mainTexture = waterAlbedo;
        waterMat.SetFloat("_Metallic", 0.28f);
        waterMat.EnableKeyword("_NORMALMAP");
        waterMat.SetTexture("_BumpMap", waterNormal);
        waterMat.SetFloat("_BumpScale", 0.60f);
        if (persistMat != null) waterMat = persistMat(waterMat, "RiverWater_Mat");

        // 1. Main River Canyon Water + Hazard
        Mesh riverMesh = SaveMesh(ProceduralMeshUtils.CreateSubdividedPlane("RiverWaterMesh", 216f, 16f, 72, 16), persistMesh);
        GameObject riverSurf = CreateMeshPart("RiverWaterSurface", waterGroup.transform, riverMesh, waterMat,
            new Vector3(0f, RiverWaterY, RiverCenterZ));
        riverSurf.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        riverSurf.AddComponent<WaterAnimator>();

        GameObject probeObj = new GameObject("RiverReflectionProbe");
        probeObj.transform.SetParent(waterGroup.transform, false);
        probeObj.transform.position = new Vector3(0f, RiverWaterY + 2.5f, RiverCenterZ);
        ReflectionProbe probe = probeObj.AddComponent<ReflectionProbe>();
        probe.mode = UnityEngine.Rendering.ReflectionProbeMode.Realtime;
        probe.refreshMode = UnityEngine.Rendering.ReflectionProbeRefreshMode.OnAwake;
        probe.size = new Vector3(140f, 30f, 50f);
        probe.resolution = 256;
        probe.intensity = 1.2f;

        GameObject riverHazard = new GameObject("RiverHazard");
        riverHazard.transform.SetParent(waterGroup.transform, false);
        riverHazard.transform.position = new Vector3(0f, RiverWaterY - 0.95f, RiverCenterZ);
        BoxCollider rbc = riverHazard.AddComponent<BoxCollider>();
        rbc.isTrigger = true;
        rbc.size = new Vector3(214f, 1.85f, 11.2f);
        riverHazard.AddComponent<HazardAndCrystal>().isCrystal = false;

        // 2. Secondary Stream Gap Water + Hazard
        Mesh streamMesh = SaveMesh(ProceduralMeshUtils.CreateSubdividedPlane("StreamWaterMesh", 78f, 11f, 36, 10), persistMesh);
        GameObject streamSurf = CreateMeshPart("StreamWaterSurface", waterGroup.transform, streamMesh, waterMat,
            new Vector3(0f, StreamWaterY, StreamCenterZ));
        streamSurf.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        WaterAnimator swa = streamSurf.AddComponent<WaterAnimator>();
        swa.flowSpeed = new Vector2(0.08f, 0.02f);

        GameObject streamHazard = new GameObject("StreamHazard");
        streamHazard.transform.SetParent(waterGroup.transform, false);
        streamHazard.transform.position = new Vector3(0f, StreamWaterY - 0.90f, StreamCenterZ);
        BoxCollider sbc = streamHazard.AddComponent<BoxCollider>();
        sbc.isTrigger = true;
        sbc.size = new Vector3(72f, 1.70f, 7.6f);
        streamHazard.AddComponent<HazardAndCrystal>().isCrystal = false;

        return waterGroup;
    }

    public static GameObject CreateSuspensionBridge(
        Func<Mesh, string, Mesh> persistMesh = null,
        Func<Material, string, Material> persistMat = null)
    {
        GameObject bridge = new GameObject("WoodenBridge");
        bridge.transform.position = new Vector3(0f, BaseClearingHeight, RiverCenterZ);

        Material plankMatA = MakePBRMat("Bridge_PlankA", new Color(0.45f, 0.28f, 0.14f), 0.22f, 0.04f, persistMat);
        Material plankMatB = MakePBRMat("Bridge_PlankB", new Color(0.38f, 0.23f, 0.11f), 0.22f, 0.04f, persistMat);
        Material postMat = MakePBRMat("Bridge_Post", new Color(0.30f, 0.18f, 0.09f), 0.16f, 0f, persistMat);
        Material ropeMat = MakePBRMat("Bridge_Rope", new Color(0.68f, 0.56f, 0.34f), 0.12f, 0f, persistMat);
        Material stoneMat = MakePBRMat("Bridge_AnchorStone", new Color(0.42f, 0.41f, 0.38f), 0.18f, 0.05f, persistMat);

        Mesh postMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Bridge_PostMesh", 0.13f, 0.10f, 1.55f, 10, 1), persistMesh);
        Mesh ropeSegMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Bridge_RopeSeg", 0.032f, 0.032f, 1f, 8, 1), persistMesh);

        float halfLen = 6.9f;
        float halfWidth = 1.60f;
        float archHeight = 0.42f;

        int plankCount = 22;
        for (int i = 0; i < plankCount; i++)
        {
            float t = (float)i / (plankCount - 1);
            float lz = Mathf.Lerp(-halfLen + 0.25f, halfLen - 0.25f, t);
            float archY = Mathf.Sin(t * Mathf.PI) * archHeight;

            GameObject plank = new GameObject("Plank_" + i);
            plank.transform.SetParent(bridge.transform, false);
            plank.transform.localPosition = new Vector3(0f, archY + 0.04f, lz);
            plank.transform.localRotation = Quaternion.Euler(0f, Mathf.Cos(i * 1.7f) * 1.1f, Mathf.Sin(i * 2.1f) * 1.1f);
            plank.AddComponent<MeshFilter>().sharedMesh = GetCubeMesh();
            plank.transform.localScale = new Vector3(3.25f, 0.11f, 0.48f);
            plank.AddComponent<MeshRenderer>().sharedMaterial = (i % 2 == 0) ? plankMatA : plankMatB;
        }

        for (int s = -1; s <= 1; s += 2)
        {
            GameObject beam = new GameObject("SupportBeam_" + (s < 0 ? "L" : "R"));
            beam.transform.SetParent(bridge.transform, false);
            beam.transform.localPosition = new Vector3(s * 1.15f, -0.06f, 0f);
            beam.transform.localScale = new Vector3(0.22f, 0.18f, halfLen * 2f + 0.4f);
            beam.AddComponent<MeshFilter>().sharedMesh = GetCubeMesh();
            beam.AddComponent<MeshRenderer>().sharedMaterial = postMat;
        }

        CreateDeckCollider(bridge.transform, "DeckSouth", new Vector3(0f, 0.08f, -4.6f), new Vector3(3.35f, 0.22f, 4.9f), -4.8f);
        CreateDeckCollider(bridge.transform, "DeckCenter", new Vector3(0f, 0.36f, 0f), new Vector3(3.35f, 0.22f, 4.8f), 0f);
        CreateDeckCollider(bridge.transform, "DeckNorth", new Vector3(0f, 0.08f, 4.6f), new Vector3(3.35f, 0.22f, 4.9f), 4.8f);

        int postPairs = 6;
        for (int s = -1; s <= 1; s += 2)
        {
            List<Vector3> topPts = new List<Vector3>();
            List<Vector3> midPts = new List<Vector3>();

            for (int p = 0; p < postPairs; p++)
            {
                float t = (float)p / (postPairs - 1);
                float lz = Mathf.Lerp(-halfLen, halfLen, t);
                float archY = Mathf.Sin(t * Mathf.PI) * archHeight;

                if (p == 0 || p == postPairs - 1)
                {
                    GameObject anchor = new GameObject("AnchorStone");
                    anchor.transform.SetParent(bridge.transform, false);
                    anchor.transform.localPosition = new Vector3(s * halfWidth, archY - 0.1f, lz);
                    anchor.transform.localScale = new Vector3(0.55f, 0.7f, 0.55f);
                    anchor.AddComponent<MeshFilter>().sharedMesh = GetCubeMesh();
                    anchor.AddComponent<MeshRenderer>().sharedMaterial = stoneMat;
                }

                GameObject post = CreateMeshPart("RopePost_" + (s < 0 ? "L" : "R") + p, bridge.transform, postMesh, postMat,
                    new Vector3(s * halfWidth, archY - 0.25f, lz));

                topPts.Add(new Vector3(s * halfWidth, archY + 1.20f, lz));
                midPts.Add(new Vector3(s * halfWidth, archY + 0.65f, lz));
            }

            for (int p = 0; p < postPairs - 1; p++)
            {
                CreateRopeSpan(bridge.transform, topPts[p], topPts[p + 1], 0.16f, ropeSegMesh, ropeMat);
                CreateRopeSpan(bridge.transform, midPts[p], midPts[p + 1], 0.11f, ropeSegMesh, ropeMat);
            }
        }

        return bridge;
    }

    private static void CreateDeckCollider(Transform parent, string name, Vector3 localPos, Vector3 size, float pitchDeg)
    {
        GameObject colObj = new GameObject(name);
        colObj.transform.SetParent(parent, false);
        colObj.transform.localPosition = localPos;
        colObj.transform.localRotation = Quaternion.Euler(pitchDeg, 0f, 0f);
        BoxCollider bc = colObj.AddComponent<BoxCollider>();
        bc.size = size;
    }

    private static void CreateRopeSpan(Transform parent, Vector3 a, Vector3 b, float sag, Mesh segMesh, Material ropeMat)
    {
        int steps = 4;
        Vector3 prev = a;
        for (int i = 1; i <= steps; i++)
        {
            float t = (float)i / steps;
            Vector3 next = Vector3.Lerp(a, b, t);
            next.y -= Mathf.Sin(t * Mathf.PI) * sag;

            Vector3 diff = next - prev;
            GameObject seg = CreateMeshPart("RopeSeg", parent, segMesh, ropeMat, prev);
            seg.transform.localRotation = Quaternion.FromToRotation(Vector3.up, diff.normalized);
            seg.transform.localScale = new Vector3(1f, diff.magnitude, 1f);
            prev = next;
        }
    }

    public static GameObject CreateFloatingLogPlatform(
        Vector3 worldPos,
        float moveRange,
        float moveSpeed,
        float phaseOffset,
        int index,
        Func<Mesh, string, Mesh> persistMesh = null,
        Func<Material, string, Material> persistMat = null)
    {
        GameObject log = new GameObject("FloatingLogPlatform_" + index);
        log.transform.position = worldPos;

        Material barkMat = MakePBRMat("Log_Bark", new Color(0.32f, 0.20f, 0.10f), 0.16f, 0f, persistMat);
        Material deckMat = MakePBRMat("Log_TopWood", new Color(0.50f, 0.34f, 0.17f), 0.24f, 0f, persistMat);
        Material mossMat = MakePBRMat("Log_Moss", new Color(0.18f, 0.38f, 0.16f), 0.14f, 0f, persistMat);

        Mesh logCylMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Log_Cylinder", 0.42f, 0.40f, 2.9f, 14, 2), persistMesh);
        Mesh ringMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Log_EndRing", 0.36f, 0.36f, 0.04f, 12, 1), persistMesh);

        GameObject cyl = CreateMeshPart("LogBody", log.transform, logCylMesh, barkMat, new Vector3(-1.45f, -0.35f, 0f));
        cyl.transform.localRotation = Quaternion.Euler(0f, 0f, -90f);

        // Flat top deck plank on the log for crisp footing
        GameObject topDeck = new GameObject("LogWalkDeck");
        topDeck.transform.SetParent(log.transform, false);
        topDeck.transform.localPosition = new Vector3(0f, -0.04f, 0f);
        topDeck.transform.localScale = new Vector3(2.85f, 0.12f, 1.45f);
        topDeck.AddComponent<MeshFilter>().sharedMesh = GetCubeMesh();
        topDeck.AddComponent<MeshRenderer>().sharedMaterial = deckMat;

        CreateMeshPart("LogEnd_L", log.transform, ringMesh, deckMat, new Vector3(-1.46f, -0.35f, 0f))
            .transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        CreateMeshPart("LogEnd_R", log.transform, ringMesh, deckMat, new Vector3(1.46f, -0.35f, 0f))
            .transform.localRotation = Quaternion.Euler(0f, 0f, -90f);
        CreateMeshPart("MossPatch", log.transform,
            SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Log_MossPatch", new Vector3(0.45f, 0.08f, 0.22f), 8, 6), persistMesh),
            mossMat, new Vector3(-0.9f, -0.01f, 0.58f));

        // Solid platform collider
        BoxCollider solid = log.AddComponent<BoxCollider>();
        solid.center = new Vector3(0f, -0.22f, 0f);
        solid.size = new Vector3(2.90f, 0.48f, 1.50f);

        // Rider trigger slightly above top surface
        GameObject riderTrigger = new GameObject("RiderTrigger");
        riderTrigger.transform.SetParent(log.transform, false);
        riderTrigger.transform.localPosition = new Vector3(0f, 0.22f, 0f);
        BoxCollider trig = riderTrigger.AddComponent<BoxCollider>();
        trig.isTrigger = true;
        trig.size = new Vector3(2.85f, 0.45f, 1.45f);

        FloatingLogPlatform plat = log.AddComponent<FloatingLogPlatform>();
        plat.moveAxis = Vector3.right;
        plat.moveRange = moveRange;
        plat.moveSpeed = moveSpeed;
        plat.phaseOffset = phaseOffset;

        return log;
    }

    public static GameObject CreateDetailedTree(
        Vector3 worldPos,
        bool isPine,
        float scale,
        int variantSeed,
        Func<Mesh, string, Mesh> persistMesh = null,
        Func<Material, string, Material> persistMat = null)
    {
        GameObject tree = new GameObject(isPine ? "JunglePineTree" : "JungleCanopyTree");
        tree.transform.position = worldPos;
        tree.transform.rotation = Quaternion.Euler(0f, (variantSeed * 67f) % 360f, 0f);
        tree.transform.localScale = Vector3.one * scale;

        Material barkMat = MakePBRMat("Tree_Bark", new Color(0.32f, 0.20f, 0.11f), 0.14f, 0f, persistMat);
        Material leafMatA = MakePBRMat("Tree_LeafA", new Color(0.11f, 0.36f, 0.14f), 0.18f, 0f, persistMat);
        Material leafMatB = MakePBRMat("Tree_LeafB", new Color(0.16f, 0.44f, 0.16f), 0.20f, 0f, persistMat);
        Material pineMat = MakePBRMat("Tree_PineNeedles", new Color(0.08f, 0.28f, 0.13f), 0.16f, 0f, persistMat);

        if (isPine)
        {
            Mesh trunkMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Pine_Trunk", 0.34f, 0.10f, 5.4f, 10, 2), persistMesh);
            CreateMeshPart("Trunk", tree.transform, trunkMesh, barkMat, Vector3.zero);
            CapsuleCollider cc = tree.AddComponent<CapsuleCollider>();
            cc.center = new Vector3(0f, 2.5f, 0f);
            cc.radius = 0.34f;
            cc.height = 5.0f;

            for (int tier = 0; tier < 4; tier++)
            {
                float bRad = Mathf.Lerp(2.15f, 0.95f, tier / 3f);
                float tRad = Mathf.Lerp(0.45f, 0.05f, tier / 3f);
                float h = Mathf.Lerp(2.2f, 1.6f, tier / 3f);
                float y = 2.0f + tier * 1.15f;

                Mesh boughMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Pine_Bough_" + tier, bRad, tRad, h, 12, 1), persistMesh);
                GameObject bough = CreateMeshPart("PineTier_" + tier, tree.transform, boughMesh,
                    (tier % 2 == 0) ? pineMat : leafMatA, new Vector3(0f, y, 0f));
                bough.transform.localRotation = Quaternion.Euler(0f, tier * 24f, 0f);
            }
        }
        else
        {
            Mesh trunkMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Jungle_Trunk", 0.42f, 0.20f, 3.8f, 12, 2), persistMesh);
            CreateMeshPart("Trunk", tree.transform, trunkMesh, barkMat, Vector3.zero);

            Mesh branchMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Jungle_Branch", 0.16f, 0.08f, 1.8f, 8, 1), persistMesh);
            GameObject b1 = CreateMeshPart("Branch_1", tree.transform, branchMesh, barkMat, new Vector3(0f, 2.9f, 0f));
            b1.transform.localRotation = Quaternion.Euler(28f, 30f, 35f);
            GameObject b2 = CreateMeshPart("Branch_2", tree.transform, branchMesh, barkMat, new Vector3(0f, 3.1f, 0f));
            b2.transform.localRotation = Quaternion.Euler(-25f, 140f, -32f);

            CapsuleCollider cc = tree.AddComponent<CapsuleCollider>();
            cc.center = new Vector3(0f, 2.0f, 0f);
            cc.radius = 0.40f;
            cc.height = 4.0f;

            Vector3[] clusterOffsets = {
                new Vector3(0f, 4.6f, 0f),
                new Vector3(1.1f, 4.1f, 0.7f),
                new Vector3(-1.15f, 4.0f, -0.6f),
                new Vector3(0.4f, 4.2f, -1.1f),
                new Vector3(-0.4f, 5.1f, 0.5f)
            };
            Vector3[] clusterRadii = {
                new Vector3(2.1f, 1.35f, 2.0f),
                new Vector3(1.45f, 1.05f, 1.45f),
                new Vector3(1.50f, 1.00f, 1.40f),
                new Vector3(1.35f, 0.95f, 1.35f),
                new Vector3(1.25f, 0.95f, 1.25f)
            };

            for (int c = 0; c < clusterOffsets.Length; c++)
            {
                Mesh canopyMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid(
                    "Jungle_Canopy_" + c, clusterRadii[c], 12, 8, 0.16f, (variantSeed % 5) + c * 7), persistMesh);
                CreateMeshPart("Canopy_" + c, tree.transform, canopyMesh,
                    (c % 2 == 0) ? leafMatA : leafMatB, clusterOffsets[c]);
            }
        }

        return tree;
    }

    public static GameObject CreateBoulder(
        Vector3 worldPos,
        Vector3 radii,
        int seed,
        Func<Mesh, string, Mesh> persistMesh = null,
        Func<Material, string, Material> persistMat = null)
    {
        GameObject rock = new GameObject("JungleBoulder_" + seed);
        rock.transform.position = worldPos + new Vector3(0f, radii.y * 0.35f, 0f);
        rock.transform.rotation = Quaternion.Euler(0f, (seed * 47f) % 360f, 0f);

        Mesh rockMesh = SaveMesh(ProceduralMeshUtils.CreateBoulderMesh("BoulderMesh_" + (seed % 5), radii, seed % 5), persistMesh);
        Material rockMat = MakePBRMat("Boulder_Mat_" + (seed % 2),
            (seed % 2 == 0) ? new Color(0.36f, 0.37f, 0.34f) : new Color(0.28f, 0.33f, 0.25f),
            0.20f, 0.04f, persistMat);

        rock.AddComponent<MeshFilter>().sharedMesh = rockMesh;
        rock.AddComponent<MeshRenderer>().sharedMaterial = rockMat;
        SphereCollider sc = rock.AddComponent<SphereCollider>();
        sc.radius = Mathf.Max(radii.x, radii.z) * 0.85f;
        return rock;
    }

    public static GameObject CreateRuinsPillar(
        Vector3 worldPos,
        bool broken,
        float tiltDeg,
        Func<Mesh, string, Mesh> persistMesh = null,
        Func<Material, string, Material> persistMat = null)
    {
        GameObject pillar = new GameObject(broken ? "AncientRuin_BrokenPillar" : "AncientRuin_Pillar");
        pillar.transform.position = worldPos;
        pillar.transform.rotation = Quaternion.Euler(tiltDeg, (worldPos.x * 19f) % 360f, tiltDeg * 0.4f);

        Material stoneMat = MakePBRMat("Ruins_Stone", new Color(0.47f, 0.46f, 0.41f), 0.22f, 0.05f, persistMat);
        Material mossStoneMat = MakePBRMat("Ruins_MossStone", new Color(0.32f, 0.39f, 0.28f), 0.16f, 0.03f, persistMat);

        GameObject plinth = new GameObject("Plinth");
        plinth.transform.SetParent(pillar.transform, false);
        plinth.transform.localPosition = new Vector3(0f, 0.22f, 0f);
        plinth.transform.localScale = new Vector3(1.25f, 0.44f, 1.25f);
        plinth.AddComponent<MeshFilter>().sharedMesh = GetCubeMesh();
        plinth.AddComponent<MeshRenderer>().sharedMaterial = mossStoneMat;

        float shaftHeight = broken ? 2.1f : 3.8f;
        Mesh shaftMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder(
            broken ? "Ruin_ShaftBroken" : "Ruin_ShaftFull", 0.42f, 0.35f, shaftHeight, 12, 1), persistMesh);
        CreateMeshPart("ColumnShaft", pillar.transform, shaftMesh, stoneMat, new Vector3(0f, 0.42f, 0f));

        if (!broken)
        {
            GameObject capital = new GameObject("Capital");
            capital.transform.SetParent(pillar.transform, false);
            capital.transform.localPosition = new Vector3(0f, 0.42f + shaftHeight + 0.16f, 0f);
            capital.transform.localScale = new Vector3(1.12f, 0.34f, 1.12f);
            capital.AddComponent<MeshFilter>().sharedMesh = GetCubeMesh();
            capital.AddComponent<MeshRenderer>().sharedMaterial = mossStoneMat;
        }

        CapsuleCollider cc = pillar.AddComponent<CapsuleCollider>();
        cc.center = new Vector3(0f, (shaftHeight + 0.5f) * 0.5f, 0f);
        cc.radius = 0.48f;
        cc.height = shaftHeight + 0.6f;

        return pillar;
    }

    public static GameObject CreateAncientStoneArchAndGate(
        Vector3 worldPos,
        out GameObject stoneGateObj,
        Func<Mesh, string, Mesh> persistMesh = null,
        Func<Material, string, Material> persistMat = null)
    {
        GameObject archway = new GameObject("AncientStoneArchway");
        archway.transform.position = worldPos;

        Material stoneMat = MakePBRMat("Gate_Stone", new Color(0.44f, 0.42f, 0.37f), 0.22f, 0.05f, persistMat);
        Material mossStoneMat = MakePBRMat("Gate_MossStone", new Color(0.30f, 0.37f, 0.27f), 0.18f, 0.03f, persistMat);
        Material gateRuneMat = MakeEmissiveMat("Gate_RuneGlow", new Color(0.95f, 0.65f, 0.18f), new Color(1.0f, 0.62f, 0.15f) * 1.6f, persistMat);

        Mesh pillarMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Gate_Pillar", 0.65f, 0.52f, 5.2f, 10, 1), persistMesh);

        // Twin massive arch pillars
        for (int s = -1; s <= 1; s += 2)
        {
            GameObject p = CreateMeshPart("ArchPillar_" + (s < 0 ? "L" : "R"), archway.transform, pillarMesh, stoneMat, new Vector3(s * 3.4f, 0f, 0f));
            CapsuleCollider pcc = p.AddComponent<CapsuleCollider>();
            pcc.center = new Vector3(0f, 2.6f, 0f);
            pcc.radius = 0.68f;
            pcc.height = 5.4f;

            // Flanking solid ruins wall segments to seal the pass around the arch
            GameObject wingWall = new GameObject("WingWall_" + (s < 0 ? "L" : "R"));
            wingWall.transform.SetParent(archway.transform, false);
            wingWall.transform.localPosition = new Vector3(s * 6.5f, 2.2f, 0f);
            wingWall.transform.localScale = new Vector3(5.6f, 4.6f, 1.4f);
            wingWall.AddComponent<MeshFilter>().sharedMesh = GetCubeMesh();
            wingWall.AddComponent<MeshRenderer>().sharedMaterial = mossStoneMat;
            wingWall.AddComponent<BoxCollider>();
        }

        // Overhead stone lintel beam
        GameObject lintel = new GameObject("ArchLintel");
        lintel.transform.SetParent(archway.transform, false);
        lintel.transform.localPosition = new Vector3(0f, 5.4f, 0f);
        lintel.transform.localScale = new Vector3(8.2f, 1.1f, 1.5f);
        lintel.AddComponent<MeshFilter>().sharedMesh = GetCubeMesh();
        lintel.AddComponent<MeshRenderer>().sharedMaterial = mossStoneMat;

        // Heavy Ancient Stone Gate blocking the archway (deactivated when Quest 3 is solved)
        GameObject gate = new GameObject("AncientStoneGate");
        gate.transform.SetParent(archway.transform, false);
        gate.transform.localPosition = new Vector3(0f, 2.4f, 0f);

        GameObject slab = new GameObject("GateSlab");
        slab.transform.SetParent(gate.transform, false);
        slab.transform.localScale = new Vector3(5.8f, 4.8f, 0.75f);
        slab.AddComponent<MeshFilter>().sharedMesh = GetCubeMesh();
        slab.AddComponent<MeshRenderer>().sharedMaterial = stoneMat;
        slab.AddComponent<BoxCollider>();

        // Glowing ancient seal emblem on the gate
        Mesh sealMesh = SaveMesh(ProceduralMeshUtils.CreateFacetedCrystal("Gate_Seal", 0.55f, 0.4f, 0.4f, 6), persistMesh);
        CreateMeshPart("GateSeal", gate.transform, sealMesh, gateRuneMat, new Vector3(0f, 0.2f, -0.42f));

        Light gateLight = gate.AddComponent<Light>();
        gateLight.type = LightType.Point;
        gateLight.color = new Color(1.0f, 0.65f, 0.20f);
        gateLight.range = 7f;
        gateLight.intensity = 1.8f;

        stoneGateObj = gate;
        return archway;
    }

    public static GameObject CreateCrystalAndPedestal(
        Vector3 worldPos,
        out GameObject shrineObj,
        out GameObject innerShieldObj,
        out GameObject outerEnergyBarrierObj,
        Func<Mesh, string, Mesh> persistMesh = null,
        Func<Material, string, Material> persistMat = null)
    {
        GameObject shrine = new GameObject("KnowledgeCrystal_Altar");
        shrine.transform.position = worldPos;
        shrineObj = shrine;

        Material pedestalStone = MakePBRMat("Pedestal_Stone", new Color(0.36f, 0.37f, 0.39f), 0.28f, 0.08f, persistMat);
        Material runeGlowMat = MakeEmissiveMat("Pedestal_RuneGlow", new Color(0.1f, 0.65f, 0.85f), new Color(0.15f, 0.85f, 1.0f) * 1.5f, persistMat);
        Material crystalMat = MakeEmissiveMat("KnowledgeCrystal_Mat", new Color(0.20f, 0.95f, 1.0f), new Color(0.18f, 0.88f, 1.0f) * 2.4f, persistMat);
        crystalMat.SetFloat("_Glossiness", 0.95f);
        crystalMat.SetFloat("_Metallic", 0.30f);

        Material shieldMat = MakeTransparentMat("CrystalShield_Mat", new Color(0.25f, 0.78f, 1.0f, 0.28f), 0.9f, persistMat);
        shieldMat.EnableKeyword("_EMISSION");
        shieldMat.SetColor("_EmissionColor", new Color(0.15f, 0.65f, 1.0f) * 0.75f);

        Material barrierMat = MakeTransparentMat("TempleEnergyBarrier_Mat", new Color(0.75f, 0.25f, 0.95f, 0.24f), 0.92f, persistMat);
        barrierMat.EnableKeyword("_EMISSION");
        barrierMat.SetColor("_EmissionColor", new Color(0.70f, 0.20f, 1.0f) * 0.9f);

        Mesh baseTierMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Pedestal_Tier1", 1.65f, 1.40f, 0.34f, 8, 1), persistMesh);
        Mesh midTierMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Pedestal_Tier2", 1.15f, 0.98f, 0.36f, 8, 1), persistMesh);
        Mesh altarMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Pedestal_Altar", 0.64f, 0.74f, 0.72f, 8, 1), persistMesh);
        Mesh runeRingMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Pedestal_RuneRing", 0.77f, 0.77f, 0.08f, 8, 1), persistMesh);
        Mesh shieldMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("CrystalShield_Dome", new Vector3(0.95f, 1.05f, 0.95f), 16, 12), persistMesh);
        Mesh barrierMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("TempleBarrier_Dome", new Vector3(4.2f, 4.4f, 4.2f), 20, 14), persistMesh);

        CreateMeshPart("BaseTier", shrine.transform, baseTierMesh, pedestalStone, Vector3.zero);
        CreateMeshPart("MidTier", shrine.transform, midTierMesh, pedestalStone, new Vector3(0f, 0.34f, 0f));
        CreateMeshPart("AltarStand", shrine.transform, altarMesh, pedestalStone, new Vector3(0f, 0.70f, 0f));
        CreateMeshPart("RuneRing", shrine.transform, runeRingMesh, runeGlowMat, new Vector3(0f, 1.35f, 0f));

        CylinderColliderProxy(shrine, 0.88f, 1.38f);

        // Outer Temple Energy Barrier (deactivated by Quest 4: Scholar_Maya)
        GameObject barrier = CreateMeshPart("TempleEnergyBarrier", shrine.transform, barrierMesh, barrierMat, new Vector3(0f, 1.4f, 0f));
        SphereCollider barrierSolid = barrier.AddComponent<SphereCollider>();
        barrierSolid.radius = 4.15f;
        outerEnergyBarrierObj = barrier;

        // Floating faceted Knowledge Crystal
        GameObject crystal = new GameObject("CrystalPiece_1");
        crystal.transform.position = worldPos + new Vector3(0f, 2.02f, 0f);

        Mesh crystalMesh = SaveMesh(ProceduralMeshUtils.CreateFacetedCrystal("KnowledgeCrystal_Mesh", 0.44f, 0.70f, 0.44f, 6), persistMesh);
        Mesh shardMesh = SaveMesh(ProceduralMeshUtils.CreateFacetedCrystal("CrystalShard_Mesh", 0.11f, 0.18f, 0.12f, 5), persistMesh);

        CreateMeshPart("CrystalCore", crystal.transform, crystalMesh, crystalMat, Vector3.zero);
        for (int i = 0; i < 3; i++)
        {
            float ang = i * (Mathf.PI * 2f / 3f);
            GameObject shard = CreateMeshPart("OrbitShard_" + i, crystal.transform, shardMesh, crystalMat,
                new Vector3(Mathf.Cos(ang) * 0.72f, (i - 1) * 0.14f, Mathf.Sin(ang) * 0.72f));
            shard.transform.localRotation = Quaternion.Euler(18f, i * 120f, 12f);
        }

        innerShieldObj = CreateMeshPart("CrystalShield", crystal.transform, shieldMesh, shieldMat, Vector3.zero);

        SphereCollider trigger = crystal.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.center = new Vector3(0f, -0.35f, 0f);
        trigger.radius = 1.75f;
        trigger.enabled = false;

        crystal.AddComponent<HazardAndCrystal>().isCrystal = true;

        Light cLight = crystal.AddComponent<Light>();
        cLight.type = LightType.Point;
        cLight.color = new Color(0.20f, 0.95f, 1.0f);
        cLight.range = 12f;
        cLight.intensity = 3.5f;

        return crystal;
    }

    public static GameObject CreateClueTablet(
        string objectName,
        Vector3 worldPos,
        float yawDeg,
        Color glowColor,
        bool isObelisk = false,
        Func<Mesh, string, Mesh> persistMesh = null,
        Func<Material, string, Material> persistMat = null)
    {
        GameObject tablet = new GameObject(objectName);
        tablet.transform.position = worldPos;
        tablet.transform.rotation = Quaternion.Euler(0f, yawDeg, 0f);

        Material mossStone = MakePBRMat("Clue_MossStone", new Color(0.32f, 0.38f, 0.29f), 0.18f, 0.03f, persistMat);
        Material carvedStone = MakePBRMat("Clue_CarvedStone", new Color(0.45f, 0.44f, 0.40f), 0.24f, 0.05f, persistMat);
        string glowKey = "Clue_GlyphGlow_" + ColorUtility.ToHtmlStringRGB(glowColor);
        Material glyphGlow = MakeEmissiveMat(glowKey, glowColor, glowColor * 1.9f, persistMat);

        Mesh baseMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Clue_Base", 1.15f, 0.95f, 0.36f, 6, 1), persistMesh);
        CreateMeshPart("TabletBase", tablet.transform, baseMesh, mossStone, Vector3.zero);

        if (isObelisk)
        {
            Mesh shaftMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Obelisk_Shaft", 0.56f, 0.34f, 2.35f, 4, 1), persistMesh);
            Mesh tipMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Obelisk_Tip", 0.34f, 0.01f, 0.55f, 4, 1), persistMesh);
            Mesh bandMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Obelisk_RuneBand", 0.50f, 0.46f, 0.12f, 4, 1), persistMesh);

            CreateMeshPart("ObeliskShaft", tablet.transform, shaftMesh, carvedStone, new Vector3(0f, 0.35f, 0f));
            CreateMeshPart("ObeliskTip", tablet.transform, tipMesh, glyphGlow, new Vector3(0f, 2.70f, 0f));
            CreateMeshPart("RuneBand1", tablet.transform, bandMesh, glyphGlow, new Vector3(0f, 1.25f, 0f));
            CreateMeshPart("RuneBand2", tablet.transform, bandMesh, glyphGlow, new Vector3(0f, 1.85f, 0f));
        }
        else
        {
            Mesh slabMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Clue_Slab", new Vector3(0.68f, 0.92f, 0.20f), 12, 10), persistMesh);
            Mesh glyphMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Clue_Glyph", new Vector3(0.38f, 0.045f, 0.04f), 8, 4), persistMesh);
            Mesh diamondMesh = SaveMesh(ProceduralMeshUtils.CreateFacetedCrystal("Clue_Gem", 0.14f, 0.16f, 0.14f, 4), persistMesh);

            GameObject slab = CreateMeshPart("TabletSlab", tablet.transform, slabMesh, carvedStone, new Vector3(0f, 1.05f, 0f));
            slab.transform.localRotation = Quaternion.Euler(-6f, 0f, 0f);

            for (int i = 0; i < 3; i++)
                CreateMeshPart("GlyphLine_" + i, slab.transform, glyphMesh, glyphGlow, new Vector3(0f, 0.18f - i * 0.22f, 0.18f));
            CreateMeshPart("TabletGem", slab.transform, diamondMesh, glyphGlow, new Vector3(0f, 0.52f, 0.14f));
        }

        Light glow = tablet.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = glowColor;
        glow.range = 7.0f;
        glow.intensity = 2.0f;

        CapsuleCollider solid = tablet.AddComponent<CapsuleCollider>();
        solid.center = new Vector3(0f, 1.0f, 0f);
        solid.radius = 0.72f;
        solid.height = 2.2f;

        SphereCollider trig = tablet.AddComponent<SphereCollider>();
        trig.isTrigger = true;
        trig.center = new Vector3(0f, 1.0f, 0f);
        trig.radius = 2.8f;

        return tablet;
    }

    public static GameObject CreateCheckpointPillar(
        string checkpointName,
        Vector3 worldPos,
        bool activateOnStart,
        Func<Mesh, string, Mesh> persistMesh = null,
        Func<Material, string, Material> persistMat = null)
    {
        GameObject cp = new GameObject("CheckpointPillar_" + checkpointName.Replace(" ", ""));
        cp.transform.position = worldPos;

        Material stoneMat = MakePBRMat("CP_Stone", new Color(0.38f, 0.39f, 0.37f), 0.22f, 0.04f, persistMat);
        Material inactiveMat = MakeEmissiveMat("CP_InactiveOrb", new Color(0.55f, 0.55f, 0.60f), new Color(0.30f, 0.35f, 0.45f), persistMat);
        Material activeMat = MakeEmissiveMat("CP_ActiveOrb", new Color(0.20f, 1.0f, 0.42f), new Color(0.15f, 1.0f, 0.38f) * 2.4f, persistMat);

        Mesh baseMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("CP_Base", 0.58f, 0.45f, 0.32f, 6, 1), persistMesh);
        Mesh colMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("CP_Col", 0.26f, 0.20f, 1.35f, 6, 1), persistMesh);
        Mesh orbMesh = SaveMesh(ProceduralMeshUtils.CreateFacetedCrystal("CP_Orb", 0.24f, 0.28f, 0.24f, 6), persistMesh);

        CreateMeshPart("Base", cp.transform, baseMesh, stoneMat, Vector3.zero);
        CreateMeshPart("Column", cp.transform, colMesh, stoneMat, new Vector3(0f, 0.32f, 0f));
        GameObject orb = CreateMeshPart("BeaconOrb", cp.transform, orbMesh, activateOnStart ? activeMat : inactiveMat, new Vector3(0f, 1.98f, 0f));

        Light l = cp.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = activateOnStart ? new Color(0.18f, 1.0f, 0.40f) : new Color(0.55f, 0.65f, 0.80f);
        l.range = 6.5f;
        l.intensity = activateOnStart ? 2.4f : 0.9f;

        SphereCollider trig = cp.AddComponent<SphereCollider>();
        trig.isTrigger = true;
        trig.center = new Vector3(0f, 1.0f, 0f);
        trig.radius = 2.8f;

        CheckpointPillar comp = cp.AddComponent<CheckpointPillar>();
        comp.checkpointName = checkpointName;
        comp.beaconRenderer = orb.GetComponent<MeshRenderer>();
        comp.beaconLight = l;
        comp.activeMaterial = activeMat;
        comp.activateOnStart = activateOnStart;

        return cp;
    }

    public static GameObject CreateSpikyPoisonPlant(
        Vector3 worldPos,
        int seed,
        Func<Mesh, string, Mesh> persistMesh = null,
        Func<Material, string, Material> persistMat = null)
    {
        GameObject plant = new GameObject("SpikyPoisonPlant_" + seed);
        plant.transform.position = worldPos;
        plant.transform.rotation = Quaternion.Euler(0f, (seed * 59f) % 360f, 0f);

        Material leafMat = MakePBRMat("Poison_Leaf", new Color(0.22f, 0.10f, 0.28f), 0.32f, 0.05f, persistMat);
        Material spikeMat = MakeEmissiveMat("Poison_Spike", new Color(0.85f, 0.16f, 0.72f), new Color(0.75f, 0.10f, 0.68f) * 1.5f, persistMat);
        Material bulbMat = MakeEmissiveMat("Poison_Bulb", new Color(0.45f, 1.0f, 0.22f), new Color(0.40f, 1.0f, 0.18f) * 1.9f, persistMat);

        Mesh baseMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Poison_Base", new Vector3(0.45f, 0.22f, 0.45f), 10, 6), persistMesh);
        Mesh spikeMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Poison_SpikeMesh", 0.11f, 0.01f, 0.78f, 8, 1), persistMesh);
        Mesh bulbMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Poison_BulbMesh", new Vector3(0.24f, 0.26f, 0.24f), 10, 8), persistMesh);

        CreateMeshPart("BaseRosette", plant.transform, baseMesh, leafMat, new Vector3(0f, 0.14f, 0f));
        CreateMeshPart("ToxicBulb", plant.transform, bulbMesh, bulbMat, new Vector3(0f, 0.38f, 0f));

        for (int i = 0; i < 6; i++)
        {
            float yaw = i * 60f;
            GameObject sp = CreateMeshPart("Spike_" + i, plant.transform, spikeMesh, spikeMat, new Vector3(0f, 0.20f, 0f));
            sp.transform.localRotation = Quaternion.Euler(42f, yaw, 0f);
        }

        Light l = plant.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = new Color(0.65f, 1.0f, 0.30f);
        l.range = 4.2f;
        l.intensity = 1.2f;

        SphereCollider trig = plant.AddComponent<SphereCollider>();
        trig.isTrigger = true;
        trig.center = new Vector3(0f, 0.45f, 0f);
        trig.radius = 0.78f;

        plant.AddComponent<HazardAndCrystal>().isCrystal = false;
        return plant;
    }

    public static GameObject CreateGlowingMushroomCluster(
        Vector3 worldPos,
        int seed,
        Func<Mesh, string, Mesh> persistMesh = null,
        Func<Material, string, Material> persistMat = null)
    {
        GameObject cluster = new GameObject("GlowingMushrooms_" + seed);
        cluster.transform.position = worldPos;
        cluster.transform.rotation = Quaternion.Euler(0f, (seed * 73f) % 360f, 0f);

        Material stemMat = MakePBRMat("Mushroom_Stem", new Color(0.85f, 0.84f, 0.78f), 0.20f, 0f, persistMat);
        Material capMat = MakeEmissiveMat("Mushroom_GlowCap", new Color(0.18f, 0.88f, 0.92f), new Color(0.14f, 0.78f, 0.95f) * 1.5f, persistMat);

        Mesh stemMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Shroom_Stem", 0.055f, 0.038f, 0.28f, 8, 1), persistMesh);
        Mesh capMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Shroom_Cap", new Vector3(0.16f, 0.09f, 0.16f), 10, 6), persistMesh);

        Vector3[] offsets = { Vector3.zero, new Vector3(0.22f, 0f, 0.14f), new Vector3(-0.18f, 0f, 0.18f) };
        float[] scales = { 1.15f, 0.85f, 0.70f };
        for (int i = 0; i < offsets.Length; i++)
        {
            GameObject sh = new GameObject("Mushroom_" + i);
            sh.transform.SetParent(cluster.transform, false);
            sh.transform.localPosition = offsets[i];
            sh.transform.localScale = Vector3.one * scales[i];
            CreateMeshPart("Stem", sh.transform, stemMesh, stemMat, Vector3.zero);
            CreateMeshPart("Cap", sh.transform, capMesh, capMat, new Vector3(0f, 0.28f, 0f));
        }

        Light l = cluster.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = new Color(0.20f, 0.90f, 1.0f);
        l.range = 4.0f;
        l.intensity = 1.0f;

        return cluster;
    }

    public static GameObject CreateTrailLanterns(
        Terrain terrain,
        Vector3[] positions,
        Func<Mesh, string, Mesh> persistMesh = null,
        Func<Material, string, Material> persistMat = null)
    {
        GameObject group = new GameObject("PathGuidanceLights");

        Material stoneMat = MakePBRMat("Lantern_Stone", new Color(0.36f, 0.37f, 0.34f), 0.18f, 0f, persistMat);
        Material orbMat = MakeEmissiveMat("Lantern_GlowOrb", new Color(1.0f, 0.82f, 0.28f), new Color(1.0f, 0.76f, 0.22f) * 2.2f, persistMat);

        Mesh postMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Lantern_Post", 0.20f, 0.14f, 0.72f, 8, 1), persistMesh);
        Mesh orbMesh = SaveMesh(ProceduralMeshUtils.CreateFacetedCrystal("Lantern_Orb", 0.15f, 0.18f, 0.15f, 6), persistMesh);

        for (int i = 0; i < positions.Length; i++)
        {
            Vector3 p = positions[i];
            if (terrain != null)
                p.y = terrain.SampleHeight(p) + terrain.transform.position.y;

            GameObject lantern = new GameObject("TrailLantern_" + i);
            lantern.transform.SetParent(group.transform, false);
            lantern.transform.position = p;

            CreateMeshPart("Post", lantern.transform, postMesh, stoneMat, Vector3.zero);
            CreateMeshPart("GlowCrystal", lantern.transform, orbMesh, orbMat, new Vector3(0f, 0.94f, 0f));

            Light l = lantern.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(1.0f, 0.80f, 0.30f);
            l.range = 6.0f;
            l.intensity = 1.7f;
        }

        return group;
    }

    public static GameObject CreateCliffWaterfall(
        Vector3 baseWorldPos,
        float yawDeg,
        Func<Mesh, string, Mesh> persistMesh = null,
        Func<Material, string, Material> persistMat = null,
        Func<UnityEngine.Object, string, UnityEngine.Object> persistAsset = null)
    {
        GameObject wf = new GameObject("JungleWaterfall");
        wf.transform.position = baseWorldPos;
        wf.transform.rotation = Quaternion.Euler(0f, yawDeg, 0f);

        Material cliffMat = MakePBRMat("Waterfall_CliffRock", new Color(0.28f, 0.30f, 0.27f), 0.18f, 0.04f, persistMat);
        Material mossRockMat = MakePBRMat("Waterfall_MossRock", new Color(0.20f, 0.32f, 0.18f), 0.16f, 0.02f, persistMat);

        Vector3[] cliffOffsets = {
            new Vector3(0f, 6.2f, -2.0f),
            new Vector3(-3.8f, 5.2f, -0.9f),
            new Vector3( 3.8f, 5.4f, -0.9f),
            new Vector3(-2.9f, 1.0f,  0.6f),
            new Vector3( 2.9f, 1.1f,  0.5f),
            new Vector3(0f, 11.5f, -2.4f)
        };
        Vector3[] cliffRadii = {
            new Vector3(4.8f, 7.2f, 2.6f),
            new Vector3(2.8f, 5.8f, 2.4f),
            new Vector3(2.8f, 6.0f, 2.4f),
            new Vector3(1.8f, 1.4f, 1.6f),
            new Vector3(1.7f, 1.5f, 1.5f),
            new Vector3(4.2f, 2.8f, 2.6f)
        };
        for (int i = 0; i < cliffOffsets.Length; i++)
        {
            Mesh cMesh = SaveMesh(ProceduralMeshUtils.CreateBoulderMesh("WF_Cliff_" + i, cliffRadii[i], 30 + i), persistMesh);
            CreateMeshPart("CliffRock_" + i, wf.transform, cMesh, (i % 2 == 0) ? cliffMat : mossRockMat, cliffOffsets[i]);
        }

        Texture2D wfAlbedo = ProceduralMeshUtils.CreateNoiseTexture(
            "Waterfall_Albedo", 256,
            new Color(0.32f, 0.72f, 0.92f, 0.86f),
            new Color(0.88f, 0.97f, 1.0f, 0.92f),
            10f, 99);
        Texture2D wfNormal = ProceduralMeshUtils.CreateNormalMap("Waterfall_Normal", 256, 9f, 2.4f, 105);
        if (persistAsset != null)
        {
            wfAlbedo = (Texture2D)persistAsset(wfAlbedo, "Waterfall_Albedo");
            wfNormal = (Texture2D)persistAsset(wfNormal, "Waterfall_Normal");
        }

        Material wfMat = MakeTransparentMat("Waterfall_Mat", new Color(0.65f, 0.90f, 1.0f, 0.86f), 0.90f, null);
        wfMat.mainTexture = wfAlbedo;
        wfMat.EnableKeyword("_NORMALMAP");
        wfMat.SetTexture("_BumpMap", wfNormal);
        wfMat.SetFloat("_BumpScale", 0.65f);
        wfMat.EnableKeyword("_EMISSION");
        wfMat.SetColor("_EmissionColor", new Color(0.14f, 0.35f, 0.45f));
        if (persistMat != null) wfMat = persistMat(wfMat, "Waterfall_Mat");

        Mesh sheetMesh = SaveMesh(ProceduralMeshUtils.CreateSubdividedPlane("Waterfall_Sheet", 4.4f, 13.0f, 12, 24), persistMesh);
        GameObject sheet = CreateMeshPart("WaterfallCascade", wf.transform, sheetMesh, wfMat, new Vector3(0f, 6.0f, 0.1f));
        sheet.transform.localRotation = Quaternion.Euler(78f, 0f, 0f);
        WaterAnimator wa = sheet.AddComponent<WaterAnimator>();
        wa.flowSpeed = new Vector2(0f, -1.55f);
        wa.secondarySpeed = new Vector2(0.04f, -1.95f);

        Material foamMat = MakeTransparentMat("Waterfall_FoamRing", new Color(0.88f, 0.96f, 1.0f, 0.65f), 0.4f, persistMat);
        Mesh ringMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Waterfall_FoamPool", new Vector3(3.2f, 0.08f, 2.2f), 16, 6), persistMesh);
        CreateMeshPart("SplashFoamPool", wf.transform, ringMesh, foamMat, new Vector3(0f, 0.06f, 1.25f));

        Texture2D softTex = ProceduralMeshUtils.CreateSoftParticleTexture("MistParticle_Tex", 64);
        if (persistAsset != null) softTex = (Texture2D)persistAsset(softTex, "MistParticle_Tex");

        Shader pShader = Shader.Find("Particles/Standard Unlit");
        if (pShader == null) pShader = Shader.Find("Legacy Shaders/Particles/Alpha Blended");
        Material mistMat = new Material(pShader);
        mistMat.name = "WaterfallMist_ParticleMat";
        mistMat.mainTexture = softTex;
        mistMat.SetFloat("_Mode", 2f);
        mistMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mistMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mistMat.SetInt("_ZWrite", 0);
        mistMat.EnableKeyword("_ALPHABLEND_ON");
        mistMat.renderQueue = 3000;
        if (persistMat != null) mistMat = persistMat(mistMat, "WaterfallMist_ParticleMat");

        GameObject mistObj = new GameObject("WaterfallMist_Particles");
        mistObj.transform.SetParent(wf.transform, false);
        mistObj.transform.localPosition = new Vector3(0f, 0.45f, 1.45f);
        ParticleSystem mistPS = mistObj.AddComponent<ParticleSystem>();
        var mMain = mistPS.main;
        mMain.startLifetime = new ParticleSystem.MinMaxCurve(1.8f, 2.8f);
        mMain.startSpeed = new ParticleSystem.MinMaxCurve(0.7f, 1.7f);
        mMain.startSize = new ParticleSystem.MinMaxCurve(1.6f, 3.2f);
        mMain.startColor = new Color(0.88f, 0.96f, 1.0f, 0.50f);
        mMain.gravityModifier = -0.05f;
        mMain.maxParticles = 90;
        var mEm = mistPS.emission;
        mEm.rateOverTime = 26f;
        var mShape = mistPS.shape;
        mShape.shapeType = ParticleSystemShapeType.Box;
        mShape.scale = new Vector3(4.2f, 0.6f, 1.5f);
        var mCol = mistPS.colorOverLifetime;
        mCol.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(new Color(0.85f, 0.96f, 1f), 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.45f, 0.25f), new GradientAlphaKey(0f, 1f) }
        );
        mCol.color = g;
        mistObj.GetComponent<ParticleSystemRenderer>().sharedMaterial = mistMat;

        GameObject foamObj = new GameObject("WaterfallFoam_Particles");
        foamObj.transform.SetParent(wf.transform, false);
        foamObj.transform.localPosition = new Vector3(0f, 8.2f, 0.5f);
        ParticleSystem foamPS = foamObj.AddComponent<ParticleSystem>();
        var fMain = foamPS.main;
        fMain.startLifetime = new ParticleSystem.MinMaxCurve(1.0f, 1.5f);
        fMain.startSpeed = new ParticleSystem.MinMaxCurve(1.4f, 2.6f);
        fMain.startSize = new ParticleSystem.MinMaxCurve(0.30f, 0.60f);
        fMain.startColor = new Color(0.95f, 0.99f, 1.0f, 0.72f);
        fMain.gravityModifier = 0.85f;
        fMain.maxParticles = 120;
        var fEm = foamPS.emission;
        fEm.rateOverTime = 45f;
        var fShape = foamPS.shape;
        fShape.shapeType = ParticleSystemShapeType.Box;
        fShape.scale = new Vector3(3.6f, 2.4f, 0.4f);
        foamObj.GetComponent<ParticleSystemRenderer>().sharedMaterial = mistMat;

        return wf;
    }

    public static GameObject CreateJungleFern(
        Vector3 worldPos,
        float scale,
        int seed,
        Func<Mesh, string, Mesh> persistMesh = null,
        Func<Material, string, Material> persistMat = null)
    {
        GameObject fern = new GameObject("JungleFern_" + seed);
        fern.transform.position = worldPos;
        fern.transform.rotation = Quaternion.Euler(0f, (seed * 53f) % 360f, 0f);
        fern.transform.localScale = Vector3.one * scale;

        Material fernMatA = MakePBRMat("Fern_MatA", new Color(0.14f, 0.46f, 0.16f), 0.22f, 0f, persistMat);
        Material fernMatB = MakePBRMat("Fern_MatB", new Color(0.22f, 0.56f, 0.18f), 0.24f, 0f, persistMat);
        Mesh frondMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Fern_Frond", new Vector3(0.13f, 0.025f, 0.46f), 8, 6), persistMesh);

        int count = 7;
        for (int i = 0; i < count; i++)
        {
            float yaw = (360f / count) * i + (seed % 15);
            GameObject frond = CreateMeshPart("Frond_" + i, fern.transform, frondMesh,
                (i % 2 == 0) ? fernMatA : fernMatB, Vector3.zero);
            Quaternion rot = Quaternion.Euler(-28f - (i % 2) * 10f, yaw, 0f);
            frond.transform.localRotation = rot;
            frond.transform.localPosition = rot * new Vector3(0f, 0.08f, 0.34f);
        }

        return fern;
    }

    public static GameObject CreateJungleFlower(
        Vector3 worldPos,
        Color petalColor,
        float scale,
        int seed,
        Func<Mesh, string, Mesh> persistMesh = null,
        Func<Material, string, Material> persistMat = null)
    {
        GameObject clump = new GameObject("JungleFlower_" + seed);
        clump.transform.position = worldPos;
        clump.transform.rotation = Quaternion.Euler(0f, (seed * 41f) % 360f, 0f);
        clump.transform.localScale = Vector3.one * scale;

        Material stemMat = MakePBRMat("Flower_Stem", new Color(0.14f, 0.44f, 0.15f), 0.20f, 0f, persistMat);
        Material centerMat = MakePBRMat("Flower_Center", new Color(0.98f, 0.82f, 0.16f), 0.35f, 0f, persistMat);
        string petalName = "Flower_Petal_" + ColorUtility.ToHtmlStringRGB(petalColor);
        Material petalMat = MakePBRMat(petalName, petalColor, 0.30f, 0f, persistMat);

        Mesh leafMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Flower_Leaf", new Vector3(0.08f, 0.018f, 0.18f), 6, 4), persistMesh);
        Mesh stemMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Flower_StemMesh", 0.018f, 0.012f, 0.38f, 6, 1), persistMesh);
        Mesh petalMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Flower_PetalMesh", new Vector3(0.055f, 0.014f, 0.105f), 6, 4), persistMesh);
        Mesh centerMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Flower_CenterMesh", new Vector3(0.042f, 0.026f, 0.042f), 8, 6), persistMesh);

        for (int l = 0; l < 4; l++)
        {
            GameObject leaf = CreateMeshPart("Leaf_" + l, clump.transform, leafMesh, stemMat, Vector3.zero);
            Quaternion r = Quaternion.Euler(-18f, l * 90f, 0f);
            leaf.transform.localRotation = r;
            leaf.transform.localPosition = r * new Vector3(0f, 0.04f, 0.14f);
        }

        for (int f = 0; f < 2; f++)
        {
            Vector3 stemBase = new Vector3((f == 0 ? -0.05f : 0.06f), 0.02f, (f == 0 ? 0.04f : -0.04f));
            GameObject stem = CreateMeshPart("Stem_" + f, clump.transform, stemMesh, stemMat, stemBase);
            stem.transform.localRotation = Quaternion.Euler(f == 0 ? 10f : -12f, f * 60f, f == 0 ? -8f : 10f);

            GameObject head = new GameObject("Blossom_" + f);
            head.transform.SetParent(stem.transform, false);
            head.transform.localPosition = new Vector3(0f, 0.38f, 0f);
            CreateMeshPart("Center", head.transform, centerMesh, centerMat, Vector3.zero);

            for (int p = 0; p < 5; p++)
            {
                float yaw = p * 72f;
                GameObject petal = CreateMeshPart("Petal_" + p, head.transform, petalMesh, petalMat, Vector3.zero);
                Quaternion pr = Quaternion.Euler(-16f, yaw, 0f);
                petal.transform.localRotation = pr;
                petal.transform.localPosition = pr * new Vector3(0f, 0f, 0.09f);
            }
        }

        return clump;
    }

    public static GameObject CreateWoodenSignpost(
        Vector3 worldPos,
        float pointYawDeg,
        string name = "WoodenSignpost",
        Func<Mesh, string, Mesh> persistMesh = null,
        Func<Material, string, Material> persistMat = null)
    {
        GameObject sign = new GameObject(name);
        sign.transform.position = worldPos;
        sign.transform.rotation = Quaternion.Euler(0f, pointYawDeg, 0f);

        Material postMat = MakePBRMat("Sign_PostMat", new Color(0.32f, 0.20f, 0.10f), 0.16f, 0f, persistMat);
        Material boardMat = MakePBRMat("Sign_BoardMat", new Color(0.52f, 0.34f, 0.17f), 0.22f, 0f, persistMat);
        Material arrowTipMat = MakePBRMat("Sign_PaintMat", new Color(0.88f, 0.72f, 0.22f), 0.28f, 0f, persistMat);

        Mesh postMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Sign_Post", 0.10f, 0.085f, 1.45f, 8, 1), persistMesh);
        Mesh capMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Sign_Cap", 0.115f, 0.02f, 0.12f, 8, 1), persistMesh);
        Mesh arrowTipMesh = SaveMesh(ProceduralMeshUtils.CreateFacetedCrystal("Sign_ArrowTip", 0.13f, 0.04f, 0.18f, 4), persistMesh);

        CreateMeshPart("Post", sign.transform, postMesh, postMat, Vector3.zero);
        CreateMeshPart("PostCap", sign.transform, capMesh, postMat, new Vector3(0f, 1.45f, 0f));

        GameObject plank = new GameObject("SignPlank");
        plank.transform.SetParent(sign.transform, false);
        plank.transform.localPosition = new Vector3(0f, 1.15f, 0.16f);
        plank.transform.localScale = new Vector3(0.12f, 0.26f, 0.78f);
        plank.AddComponent<MeshFilter>().sharedMesh = GetCubeMesh();
        plank.AddComponent<MeshRenderer>().sharedMaterial = boardMat;

        GameObject tip = CreateMeshPart("ArrowTip", sign.transform, arrowTipMesh, arrowTipMat, new Vector3(0f, 1.15f, 0.62f));
        tip.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        CapsuleCollider cc = sign.AddComponent<CapsuleCollider>();
        cc.center = new Vector3(0f, 0.75f, 0f);
        cc.radius = 0.18f;
        cc.height = 1.5f;

        return sign;
    }

    private static void CylinderColliderProxy(GameObject go, float radius, float height)
    {
        CapsuleCollider cc = go.AddComponent<CapsuleCollider>();
        cc.center = new Vector3(0f, height * 0.5f, 0f);
        cc.radius = radius;
        cc.height = height;
    }

    private static GameObject CreateMeshPart(string name, Transform parent, Mesh mesh, Material mat, Vector3 localPos)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        return go;
    }

    private static Mesh cachedCubeMesh;
    private static Mesh GetCubeMesh()
    {
        if (cachedCubeMesh == null)
        {
            GameObject tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cachedCubeMesh = tmp.GetComponent<MeshFilter>().sharedMesh;
            UnityEngine.Object.DestroyImmediate(tmp);
        }
        return cachedCubeMesh;
    }

    private static Mesh SaveMesh(Mesh mesh, Func<Mesh, string, Mesh> persistMesh)
    {
        return persistMesh != null ? persistMesh(mesh, mesh.name) : mesh;
    }

    private static Material MakePBRMat(string name, Color color, float smoothness, float metallic, Func<Material, string, Material> persistMat)
    {
        Material m = new Material(Shader.Find("Standard"));
        m.name = name;
        m.color = color;
        m.SetFloat("_Glossiness", smoothness);
        m.SetFloat("_Metallic", metallic);
        return persistMat != null ? persistMat(m, name) : m;
    }

    private static Material MakeEmissiveMat(string name, Color color, Color emission, Func<Material, string, Material> persistMat)
    {
        Material m = new Material(Shader.Find("Standard"));
        m.name = name;
        m.color = color;
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", emission);
        return persistMat != null ? persistMat(m, name) : m;
    }

    private static Material MakeTransparentMat(string name, Color color, float smoothness, Func<Material, string, Material> persistMat)
    {
        Material m = new Material(Shader.Find("Standard"));
        m.name = name;
        m.color = color;
        m.SetFloat("_Mode", 3f);
        m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.SetInt("_ZWrite", 0);
        m.DisableKeyword("_ALPHATEST_ON");
        m.EnableKeyword("_ALPHABLEND_ON");
        m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        m.renderQueue = 3000;
        m.SetFloat("_Glossiness", smoothness);
        return persistMat != null ? persistMat(m, name) : m;
    }
}
