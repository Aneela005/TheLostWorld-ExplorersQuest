using System;
using UnityEngine;

/// <summary>
/// Procedural 3D articulated character factory for Alex (stylized 12-14yo kid explorer),
/// Explorer Guide (tall adult ranger NPC), and the 8-legged Jungle Spider Enemy.
/// </summary>
public static class CharacterFactory
{
    public struct ExplorerAppearance
    {
        public string name;
        public bool isKid;
        public Color skinColor;
        public Color hairColor;
        public Color irisColor;
        public Color shirtColor;
        public Color jacketColor;
        public Color pantsColor;
        public Color bootsColor;
        public Color sneakerAccentColor;
        public Color hatColor;
        public Color hatBandColor;
        public Color backpackColor;
        public Color bedrollColor;
        public bool hasBeard;
        public float scale;

        public static ExplorerAppearance Alex => new ExplorerAppearance
        {
            name = "Alex_Player",
            isKid = true,
            skinColor = new Color(0.93f, 0.74f, 0.60f),
            hairColor = new Color(0.28f, 0.16f, 0.08f),
            irisColor = new Color(0.16f, 0.44f, 0.72f),
            shirtColor = new Color(0.95f, 0.56f, 0.18f),     // Vibrant adventure tee
            jacketColor = new Color(0.20f, 0.42f, 0.75f),    // Cobalt explorer vest
            pantsColor = new Color(0.58f, 0.48f, 0.32f),     // Khaki cargo shorts
            bootsColor = new Color(0.84f, 0.22f, 0.18f),     // Sporty red sneakers
            sneakerAccentColor = new Color(0.96f, 0.96f, 0.94f),
            hatColor = new Color(0.68f, 0.54f, 0.34f),       // Explorer cap khaki
            hatBandColor = new Color(0.22f, 0.46f, 0.26f),   // Forest green cap visor/patch
            backpackColor = new Color(0.46f, 0.33f, 0.19f),
            bedrollColor = new Color(0.92f, 0.86f, 0.68f),   // Rolled parchment map
            hasBeard = false,
            scale = 1.0f
        };

        public static ExplorerAppearance Guide => new ExplorerAppearance
        {
            name = "ExplorerGuide_Leo",
            isKid = false,
            skinColor = new Color(0.84f, 0.65f, 0.50f),
            hairColor = new Color(0.32f, 0.24f, 0.16f),
            irisColor = new Color(0.18f, 0.34f, 0.20f),
            shirtColor = new Color(0.88f, 0.85f, 0.72f),
            jacketColor = new Color(0.24f, 0.44f, 0.24f),    // Forest ranger green jacket
            pantsColor = new Color(0.56f, 0.48f, 0.32f),     // Khaki ranger pants
            bootsColor = new Color(0.24f, 0.14f, 0.08f),
            sneakerAccentColor = new Color(0.30f, 0.20f, 0.12f),
            hatColor = new Color(0.52f, 0.42f, 0.26f),       // Khaki ranger hat
            hatBandColor = new Color(0.18f, 0.38f, 0.20f),
            backpackColor = new Color(0.38f, 0.30f, 0.18f),
            bedrollColor = new Color(0.58f, 0.32f, 0.16f),
            hasBeard = true,
            scale = 1.06f
        };

        public static ExplorerAppearance Maya => new ExplorerAppearance
        {
            name = "Scholar_Maya",
            isKid = false,
            skinColor = new Color(0.86f, 0.67f, 0.54f),
            hairColor = new Color(0.14f, 0.10f, 0.09f),
            irisColor = new Color(0.16f, 0.38f, 0.62f),
            shirtColor = new Color(0.95f, 0.92f, 0.84f),
            jacketColor = new Color(0.14f, 0.32f, 0.66f),    // Scholar royal blue coat
            pantsColor = new Color(0.22f, 0.25f, 0.36f),     // Deep navy trousers
            bootsColor = new Color(0.28f, 0.16f, 0.10f),
            sneakerAccentColor = new Color(0.85f, 0.68f, 0.22f),
            hatColor = new Color(0.18f, 0.32f, 0.56f),       // Blue expedition hat
            hatBandColor = new Color(0.88f, 0.70f, 0.22f),   // Gold scholar trim
            backpackColor = new Color(0.22f, 0.34f, 0.56f),
            bedrollColor = new Color(0.88f, 0.70f, 0.24f),   // Gold-bound scroll
            hasBeard = false,
            scale = 1.00f
        };
    }

    public static GameObject CreateExplorerCharacter(
        ExplorerAppearance style,
        Func<Mesh, string, Mesh> persistMesh = null,
        Func<Material, string, Material> persistMat = null)
    {
        if (style.isKid)
            return CreateKidExplorer(style, persistMesh, persistMat);
        return CreateAdultExplorer(style, persistMesh, persistMat);
    }

    private static GameObject CreateKidExplorer(
        ExplorerAppearance style,
        Func<Mesh, string, Mesh> persistMesh,
        Func<Material, string, Material> persistMat)
    {
        GameObject root = new GameObject(style.name);
        root.transform.localScale = Vector3.one * style.scale;

        GameObject visualRoot = new GameObject("CharacterVisual");
        visualRoot.transform.SetParent(root.transform, false);

        string p = style.name + "_";
        Material skinMat = MakeMat(p + "Skin", style.skinColor, 0.18f, 0f, persistMat);
        Material hairMat = MakeMat(p + "Hair", style.hairColor, 0.22f, 0f, persistMat);
        Material shirtMat = MakeMat(p + "Shirt", style.shirtColor, 0.16f, 0f, persistMat);
        Material vestMat = MakeMat(p + "Vest", style.jacketColor, 0.22f, 0f, persistMat);
        Material shortsMat = MakeMat(p + "Shorts", style.pantsColor, 0.18f, 0f, persistMat);
        Material sockMat = MakeMat(p + "Sock", new Color(0.95f, 0.95f, 0.93f), 0.12f, 0f, persistMat);
        Material sneakerMat = MakeMat(p + "Sneaker", style.bootsColor, 0.32f, 0f, persistMat);
        Material soleMat = MakeMat(p + "Sole", style.sneakerAccentColor, 0.25f, 0f, persistMat);
        Material capMat = MakeMat(p + "Cap", style.hatColor, 0.20f, 0f, persistMat);
        Material capVisorMat = MakeMat(p + "CapVisor", style.hatBandColor, 0.26f, 0f, persistMat);
        Material packMat = MakeMat(p + "Backpack", style.backpackColor, 0.22f, 0f, persistMat);
        Material strapMat = MakeMat(p + "Strap", new Color(0.28f, 0.17f, 0.09f), 0.28f, 0f, persistMat);
        Material mapMat = MakeMat(p + "MapPaper", style.bedrollColor, 0.15f, 0f, persistMat);
        Material brassMat = MakeMat(p + "Brass", new Color(0.88f, 0.70f, 0.24f), 0.80f, 0.85f, persistMat);
        Material scleraMat = MakeMat(p + "Sclera", new Color(0.98f, 0.98f, 0.99f), 0.75f, 0f, persistMat);
        Material irisMat = MakeMat(p + "Iris", style.irisColor, 0.88f, 0f, persistMat);
        Material pupilMat = MakeMat(p + "Pupil", new Color(0.04f, 0.05f, 0.07f), 0.92f, 0f, persistMat);
        Material mouthMat = MakeMat(p + "Mouth", new Color(0.68f, 0.36f, 0.30f), 0.25f, 0f, persistMat);
        Material compassGlowMat = MakeEmissiveMat(p + "CompassGlow",
            new Color(0.25f, 0.95f, 1.0f), new Color(0.20f, 0.90f, 1.0f) * 2.2f, persistMat);

        // Kid meshes (~1.42m total height, slightly larger expressive head)
        Mesh pelvisMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_Pelvis", new Vector3(0.135f, 0.075f, 0.105f), 14, 10), persistMesh);
        Mesh torsoMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Kid_Torso", 0.125f, 0.145f, 0.35f, 16, 2), persistMesh);
        Mesh vestPanelMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_VestPanel", new Vector3(0.058f, 0.165f, 0.048f), 10, 8), persistMesh);
        Mesh vestPocketMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_VestPocket", new Vector3(0.035f, 0.032f, 0.018f), 8, 6), persistMesh);
        Mesh beltMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Kid_Belt", 0.132f, 0.134f, 0.042f, 16, 1), persistMesh);
        Mesh buckleMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_Buckle", new Vector3(0.034f, 0.026f, 0.016f), 8, 6), persistMesh);

        Mesh neckMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Kid_Neck", 0.052f, 0.048f, 0.085f, 12, 1), persistMesh);
        Mesh headMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_Head", new Vector3(0.148f, 0.162f, 0.150f), 20, 16), persistMesh);
        Mesh earMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_Ear", new Vector3(0.022f, 0.036f, 0.024f), 8, 6), persistMesh);
        Mesh noseMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_Nose", new Vector3(0.022f, 0.020f, 0.026f), 8, 6), persistMesh);
        Mesh smileMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_Smile", new Vector3(0.038f, 0.010f, 0.012f), 8, 6), persistMesh);

        Mesh eyeMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_Eye", new Vector3(0.032f, 0.037f, 0.018f), 12, 10), persistMesh);
        Mesh irisMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_Iris", new Vector3(0.020f, 0.024f, 0.014f), 10, 8), persistMesh);
        Mesh pupilMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_Pupil", new Vector3(0.011f, 0.013f, 0.010f), 8, 6), persistMesh);
        Mesh catchlightMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_Catchlight", new Vector3(0.0055f, 0.0055f, 0.005f), 6, 4), persistMesh);
        Mesh browMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_Brow", new Vector3(0.034f, 0.010f, 0.012f), 8, 4), persistMesh);

        Mesh hairBackMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_HairBack", new Vector3(0.154f, 0.115f, 0.154f), 16, 10), persistMesh);
        Mesh hairTuftMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Kid_HairTuft", 0.034f, 0.006f, 0.085f, 8, 1), persistMesh);

        Mesh capDomeMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_CapDome", new Vector3(0.156f, 0.105f, 0.160f), 18, 12), persistMesh);
        Mesh capVisorMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_CapVisor", new Vector3(0.125f, 0.014f, 0.115f), 14, 6), persistMesh);
        Mesh capBadgeMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_CapBadge", new Vector3(0.036f, 0.028f, 0.014f), 10, 6), persistMesh);

        Mesh packBodyMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_PackBody", new Vector3(0.145f, 0.180f, 0.098f), 14, 10), persistMesh);
        Mesh packPocketMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_PackPocket", new Vector3(0.110f, 0.085f, 0.055f), 12, 8), persistMesh);
        Mesh packFlapMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_PackFlap", new Vector3(0.135f, 0.048f, 0.098f), 12, 8), persistMesh);
        Mesh mapTubeMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Kid_MapRoll", 0.038f, 0.038f, 0.30f, 12, 1), persistMesh);
        Mesh mapRibbonMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Kid_MapRibbon", 0.041f, 0.041f, 0.03f, 12, 1), persistMesh);
        Mesh strapMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Kid_Strap", 0.020f, 0.020f, 0.31f, 8, 1), persistMesh);

        Mesh upperArmMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Kid_UpperArm", 0.044f, 0.056f, 0.19f, 12, 1), persistMesh);
        Mesh forearmMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Kid_Forearm", 0.036f, 0.043f, 0.18f, 12, 1), persistMesh);
        Mesh handMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_Hand", new Vector3(0.036f, 0.044f, 0.030f), 10, 8), persistMesh);

        Mesh compassBodyMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Kid_CompassBody", 0.052f, 0.052f, 0.022f, 16, 1), persistMesh);
        Mesh compassFaceMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Kid_CompassFace", 0.042f, 0.042f, 0.010f, 16, 1), persistMesh);

        Mesh shortsLegMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Kid_ShortsLeg", 0.088f, 0.084f, 0.25f, 12, 1), persistMesh);
        Mesh calfMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Kid_Calf", 0.048f, 0.060f, 0.24f, 12, 1), persistMesh);
        Mesh sockCuffMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Kid_Sock", 0.052f, 0.054f, 0.065f, 12, 1), persistMesh);
        Mesh sneakerUpperMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_SneakerUpper", new Vector3(0.068f, 0.054f, 0.118f), 12, 8), persistMesh);
        Mesh sneakerSoleMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Kid_SneakerSole", new Vector3(0.072f, 0.024f, 0.124f), 12, 6), persistMesh);

        // Pelvis at y = 0.62m (kid hip height)
        GameObject pelvis = CreatePart("Pelvis", visualRoot.transform, pelvisMesh, shortsMat, new Vector3(0f, 0.62f, 0f));
        GameObject belt = CreatePart("Belt", pelvis.transform, beltMesh, strapMat, new Vector3(0f, 0.025f, 0f));
        belt.transform.localScale = new Vector3(1.06f, 1f, 0.80f);
        CreatePart("BeltBuckle", belt.transform, buckleMesh, brassMat, new Vector3(0f, 0.020f, 0.135f));

        // Torso pivot
        GameObject torsoPivot = new GameObject("TorsoPivot");
        torsoPivot.transform.SetParent(pelvis.transform, false);
        torsoPivot.transform.localPosition = new Vector3(0f, 0.04f, 0f);

        GameObject shirtTorso = CreatePart("AdventureTShirt", torsoPivot.transform, torsoMesh, shirtMat, Vector3.zero);
        shirtTorso.transform.localScale = new Vector3(1.06f, 1f, 0.74f);

        // Open Explorer Vest panels & pockets
        for (int side = -1; side <= 1; side += 2)
        {
            string tag = side < 0 ? "L" : "R";
            GameObject vestPanel = CreatePart("VestPanel_" + tag, torsoPivot.transform, vestPanelMesh, vestMat,
                new Vector3(side * 0.088f, 0.175f, 0.022f));
            vestPanel.transform.localRotation = Quaternion.Euler(0f, side * -12f, 0f);
            CreatePart("VestPocket_" + tag, vestPanel.transform, vestPocketMesh, capMat, new Vector3(0f, -0.055f, 0.045f));
        }

        // Detailed Backpack with shoulder straps, pocket & rolled map
        GameObject pack = new GameObject("ExplorerBackpack");
        pack.transform.SetParent(torsoPivot.transform, false);
        pack.transform.localPosition = new Vector3(0f, 0.19f, -0.145f);
        CreatePart("PackBody", pack.transform, packBodyMesh, packMat, Vector3.zero);
        CreatePart("PackPocket", pack.transform, packPocketMesh, vestMat, new Vector3(0f, -0.04f, -0.082f));
        CreatePart("PackFlap", pack.transform, packFlapMesh, strapMat, new Vector3(0f, 0.135f, -0.01f));
        CreatePart("PackBuckle", pack.transform, buckleMesh, brassMat, new Vector3(0f, 0.095f, -0.105f));

        GameObject mapTube = CreatePart("RolledMap", pack.transform, mapTubeMesh, mapMat, new Vector3(-0.15f, 0.18f, 0f));
        mapTube.transform.localRotation = Quaternion.Euler(8f, 0f, -86f);
        CreatePart("MapRibbon", mapTube.transform, mapRibbonMesh, capVisorMat, new Vector3(0f, 0.135f, 0f));

        CreatePart("PackStrap_L", torsoPivot.transform, strapMesh, strapMat, new Vector3(-0.095f, 0.04f, 0.095f));
        CreatePart("PackStrap_R", torsoPivot.transform, strapMesh, strapMat, new Vector3(0.095f, 0.04f, 0.095f));

        // Neck & Stylized Expressive Head
        CreatePart("Neck", torsoPivot.transform, neckMesh, skinMat, new Vector3(0f, 0.32f, 0f));
        GameObject headPivot = new GameObject("HeadPivot");
        headPivot.transform.SetParent(torsoPivot.transform, false);
        headPivot.transform.localPosition = new Vector3(0f, 0.40f, 0f);

        CreatePart("Head", headPivot.transform, headMesh, skinMat, new Vector3(0f, 0.125f, 0f));
        CreatePart("HairBack", headPivot.transform, hairBackMesh, hairMat, new Vector3(0f, 0.165f, -0.018f));
        CreatePart("Ear_L", headPivot.transform, earMesh, skinMat, new Vector3(-0.146f, 0.115f, 0f));
        CreatePart("Ear_R", headPivot.transform, earMesh, skinMat, new Vector3(0.146f, 0.115f, 0f));
        CreatePart("Nose", headPivot.transform, noseMesh, skinMat, new Vector3(0f, 0.102f, 0.150f));
        GameObject smile = CreatePart("Smile", headPivot.transform, smileMesh, mouthMat, new Vector3(0f, 0.056f, 0.136f));
        smile.transform.localRotation = Quaternion.Euler(14f, 0f, 0f);

        // Large Expressive Pixar/Nintendo-style Eyes
        for (int side = -1; side <= 1; side += 2)
        {
            string tag = side < 0 ? "L" : "R";
            GameObject eye = CreatePart("Eye_" + tag, headPivot.transform, eyeMesh, scleraMat, new Vector3(side * 0.056f, 0.132f, 0.136f));
            eye.transform.localRotation = Quaternion.Euler(-3f, side * 14f, 0f);
            CreatePart("Iris_" + tag, eye.transform, irisMesh, irisMat, new Vector3(0f, 0f, 0.010f));
            CreatePart("Pupil_" + tag, eye.transform, pupilMesh, pupilMat, new Vector3(0f, 0f, 0.017f));
            CreatePart("Catchlight_" + tag, eye.transform, catchlightMesh, scleraMat, new Vector3(0.008f, 0.010f, 0.022f));

            GameObject brow = CreatePart("Brow_" + tag, headPivot.transform, browMesh, hairMat, new Vector3(side * 0.058f, 0.178f, 0.136f));
            brow.transform.localRotation = Quaternion.Euler(0f, side * 12f, side * -8f);
        }

        // Messy Hair Tufts peeking under the cap
        Vector3[] tuftPos = {
            new Vector3(-0.065f, 0.205f, 0.125f),
            new Vector3(-0.010f, 0.212f, 0.136f),
            new Vector3( 0.052f, 0.204f, 0.128f),
            new Vector3(-0.125f, 0.170f, 0.072f),
            new Vector3( 0.125f, 0.170f, 0.072f)
        };
        Vector3[] tuftRot = {
            new Vector3(115f, -18f, 15f),
            new Vector3(118f,  6f, -8f),
            new Vector3(112f,  22f, -18f),
            new Vector3(125f, -72f, 0f),
            new Vector3(125f,  72f, 0f)
        };
        for (int i = 0; i < tuftPos.Length; i++)
        {
            GameObject tuft = CreatePart("HairTuft_" + i, headPivot.transform, hairTuftMesh, hairMat, tuftPos[i]);
            tuft.transform.localRotation = Quaternion.Euler(tuftRot[i]);
        }

        // Explorer Cap with visor & patch
        GameObject cap = new GameObject("ExplorerCap");
        cap.transform.SetParent(headPivot.transform, false);
        cap.transform.localPosition = new Vector3(0f, 0.215f, -0.008f);
        cap.transform.localRotation = Quaternion.Euler(-7f, 0f, 0f);
        CreatePart("CapDome", cap.transform, capDomeMesh, capMat, Vector3.zero);
        GameObject visor = CreatePart("CapVisor", cap.transform, capVisorMesh, capVisorMat, new Vector3(0f, -0.025f, 0.145f));
        visor.transform.localRotation = Quaternion.Euler(8f, 0f, 0f);
        CreatePart("CapBadge", cap.transform, capBadgeMesh, brassMat, new Vector3(0f, 0.032f, 0.155f));

        // Articulated Kid Arms + Glowing Compass in Right Hand
        BuildKidArm("Left", -1f, torsoPivot.transform, upperArmMesh, forearmMesh, handMesh, shirtMat, skinMat,
            out Transform leftArmPivot, out Transform leftForearmPivot, out _);
        BuildKidArm("Right", 1f, torsoPivot.transform, upperArmMesh, forearmMesh, handMesh, shirtMat, skinMat,
            out Transform rightArmPivot, out Transform rightForearmPivot, out Transform rightHand);

        GameObject compass = new GameObject("GlowingCompass");
        compass.transform.SetParent(rightHand, false);
        compass.transform.localPosition = new Vector3(0f, -0.02f, 0.045f);
        compass.transform.localRotation = Quaternion.Euler(22f, 0f, 0f);
        CreatePart("CompassCase", compass.transform, compassBodyMesh, brassMat, Vector3.zero);
        CreatePart("CompassDial", compass.transform, compassFaceMesh, compassGlowMat, new Vector3(0f, 0.017f, 0f));
        Light compassLight = compass.AddComponent<Light>();
        compassLight.type = LightType.Point;
        compassLight.color = new Color(0.25f, 0.95f, 1.0f);
        compassLight.range = 2.0f;
        compassLight.intensity = 0.85f;

        // Articulated Kid Legs (Cargo shorts + calves + socks + sneakers)
        BuildKidLeg("Left", -1f, visualRoot.transform, shortsLegMesh, calfMesh, sockCuffMesh, sneakerUpperMesh, sneakerSoleMesh,
            shortsMat, skinMat, sockMat, sneakerMat, soleMat, out Transform leftLegPivot, out Transform leftKneePivot);
        BuildKidLeg("Right", 1f, visualRoot.transform, shortsLegMesh, calfMesh, sockCuffMesh, sneakerUpperMesh, sneakerSoleMesh,
            shortsMat, skinMat, sockMat, sneakerMat, soleMat, out Transform rightLegPivot, out Transform rightKneePivot);

        ProceduralAnimator anim = root.AddComponent<ProceduralAnimator>();
        anim.rigType = ProceduralAnimator.RigType.Humanoid;
        anim.visualRoot = visualRoot.transform;
        anim.torso = torsoPivot.transform;
        anim.head = headPivot.transform;
        anim.leftArm = leftArmPivot;
        anim.rightArm = rightArmPivot;
        anim.leftForearm = leftForearmPivot;
        anim.rightForearm = rightForearmPivot;
        anim.leftLeg = leftLegPivot;
        anim.rightLeg = rightLegPivot;
        anim.leftKnee = leftKneePivot;
        anim.rightKnee = rightKneePivot;
        anim.strideFrequency = 2.5f;

        return root;
    }

    private static void BuildKidArm(
        string sideName,
        float sideSign,
        Transform torsoPivot,
        Mesh upperMesh,
        Mesh forearmMesh,
        Mesh handMesh,
        Material sleeveMat,
        Material skinMat,
        out Transform armPivot,
        out Transform forearmPivot,
        out Transform handTransform)
    {
        GameObject shoulder = new GameObject(sideName + "ArmPivot");
        shoulder.transform.SetParent(torsoPivot, false);
        shoulder.transform.localPosition = new Vector3(sideSign * 0.178f, 0.305f, 0f);

        CreatePart(sideName + "UpperArm", shoulder.transform, upperMesh, sleeveMat, new Vector3(0f, -0.19f, 0f));

        GameObject elbow = new GameObject(sideName + "ForearmPivot");
        elbow.transform.SetParent(shoulder.transform, false);
        elbow.transform.localPosition = new Vector3(0f, -0.19f, 0f);
        CreatePart(sideName + "Forearm", elbow.transform, forearmMesh, skinMat, new Vector3(0f, -0.18f, 0f));
        GameObject hand = CreatePart(sideName + "Hand", elbow.transform, handMesh, skinMat, new Vector3(0f, -0.205f, 0.01f));

        armPivot = shoulder.transform;
        forearmPivot = elbow.transform;
        handTransform = hand.transform;
    }

    private static void BuildKidLeg(
        string sideName,
        float sideSign,
        Transform visualRoot,
        Mesh shortsMesh,
        Mesh calfMesh,
        Mesh sockMesh,
        Mesh sneakerUpperMesh,
        Mesh sneakerSoleMesh,
        Material shortsMat,
        Material skinMat,
        Material sockMat,
        Material sneakerMat,
        Material soleMat,
        out Transform legPivot,
        out Transform kneePivot)
    {
        GameObject hip = new GameObject(sideName + "LegPivot");
        hip.transform.SetParent(visualRoot, false);
        hip.transform.localPosition = new Vector3(sideSign * 0.088f, 0.61f, 0f);
        CreatePart(sideName + "CargoShortLeg", hip.transform, shortsMesh, shortsMat, new Vector3(0f, -0.25f, 0f));

        GameObject knee = new GameObject(sideName + "KneePivot");
        knee.transform.SetParent(hip.transform, false);
        knee.transform.localPosition = new Vector3(0f, -0.25f, 0f);
        CreatePart(sideName + "Calf", knee.transform, calfMesh, skinMat, new Vector3(0f, -0.24f, 0f));
        CreatePart(sideName + "Sock", knee.transform, sockMesh, sockMat, new Vector3(0f, -0.285f, 0f));
        CreatePart(sideName + "SneakerUpper", knee.transform, sneakerUpperMesh, sneakerMat, new Vector3(0f, -0.300f, 0.036f));
        CreatePart(sideName + "SneakerSole", knee.transform, sneakerSoleMesh, soleMat, new Vector3(0f, -0.338f, 0.038f));

        legPivot = hip.transform;
        kneePivot = knee.transform;
    }

    private static GameObject CreateAdultExplorer(
        ExplorerAppearance style,
        Func<Mesh, string, Mesh> persistMesh,
        Func<Material, string, Material> persistMat)
    {
        GameObject root = new GameObject(style.name);
        root.transform.localScale = Vector3.one * style.scale;

        GameObject visualRoot = new GameObject("CharacterVisual");
        visualRoot.transform.SetParent(root.transform, false);

        string prefix = style.name + "_";
        Material skinMat = MakeMat(prefix + "Skin", style.skinColor, 0.15f, 0f, persistMat);
        Material hairMat = MakeMat(prefix + "Hair", style.hairColor, 0.20f, 0f, persistMat);
        Material shirtMat = MakeMat(prefix + "Shirt", style.shirtColor, 0.15f, 0f, persistMat);
        Material jacketMat = MakeMat(prefix + "Jacket", style.jacketColor, 0.25f, 0f, persistMat);
        Material pantsMat = MakeMat(prefix + "Pants", style.pantsColor, 0.18f, 0f, persistMat);
        Material bootMat = MakeMat(prefix + "Boots", style.bootsColor, 0.35f, 0.05f, persistMat);
        Material hatMat = MakeMat(prefix + "Hat", style.hatColor, 0.20f, 0f, persistMat);
        Material bandMat = MakeMat(prefix + "HatBand", style.hatBandColor, 0.35f, 0.05f, persistMat);
        Material packMat = MakeMat(prefix + "Backpack", style.backpackColor, 0.22f, 0f, persistMat);
        Material bedrollMat = MakeMat(prefix + "Bedroll", style.bedrollColor, 0.18f, 0f, persistMat);
        Material brassMat = MakeMat(prefix + "Brass", new Color(0.85f, 0.68f, 0.25f), 0.78f, 0.85f, persistMat);
        Material scleraMat = MakeMat(prefix + "Sclera", new Color(0.96f, 0.96f, 0.96f), 0.6f, 0f, persistMat);
        Material irisMat = MakeMat(prefix + "Iris", style.irisColor, 0.85f, 0f, persistMat);

        Mesh pelvisMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Char_Pelvis", new Vector3(0.165f, 0.09f, 0.125f), 14, 10), persistMesh);
        Mesh torsoMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Char_Torso", 0.15f, 0.185f, 0.48f, 16, 2), persistMesh);
        Mesh beltMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Char_Belt", 0.16f, 0.162f, 0.055f, 16, 1), persistMesh);
        Mesh buckleMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Char_Buckle", new Vector3(0.042f, 0.032f, 0.018f), 8, 6), persistMesh);
        Mesh neckMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Char_Neck", 0.062f, 0.056f, 0.11f, 12, 1), persistMesh);
        Mesh headMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Char_Head", new Vector3(0.122f, 0.142f, 0.13f), 18, 14), persistMesh);
        Mesh noseMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Char_Nose", new Vector3(0.02f, 0.024f, 0.026f), 8, 6), persistMesh);
        Mesh eyeMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Char_Eye", new Vector3(0.022f, 0.024f, 0.014f), 10, 8), persistMesh);
        Mesh irisMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Char_Iris", new Vector3(0.013f, 0.014f, 0.012f), 8, 6), persistMesh);
        Mesh browMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Char_Brow", new Vector3(0.028f, 0.008f, 0.01f), 8, 4), persistMesh);
        Mesh hairCapMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Char_HairCap", new Vector3(0.126f, 0.095f, 0.132f), 14, 10), persistMesh);
        Mesh beardMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Char_Beard", new Vector3(0.105f, 0.075f, 0.095f), 12, 8), persistMesh);

        Mesh hatBrimMesh = SaveMesh(ProceduralMeshUtils.CreateHatBrim("Char_HatBrim", 0.115f, 0.255f, 0.016f, 0.036f, 24), persistMesh);
        Mesh hatCrownMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Char_HatCrown", 0.132f, 0.102f, 0.125f, 20, 2), persistMesh);
        Mesh hatBandMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Char_HatBand", 0.135f, 0.13f, 0.028f, 20, 1), persistMesh);

        Mesh packBodyMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Char_PackBody", new Vector3(0.155f, 0.20f, 0.105f), 14, 10), persistMesh);
        Mesh packFlapMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Char_PackFlap", new Vector3(0.145f, 0.06f, 0.11f), 12, 8), persistMesh);
        Mesh bedrollMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Char_Bedroll", 0.055f, 0.055f, 0.30f, 12, 1), persistMesh);
        Mesh strapMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Char_Strap", 0.022f, 0.022f, 0.40f, 8, 1), persistMesh);

        Mesh upperArmMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Char_UpperArm", 0.052f, 0.064f, 0.26f, 12, 1), persistMesh);
        Mesh forearmMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Char_Forearm", 0.041f, 0.051f, 0.24f, 12, 1), persistMesh);
        Mesh handMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Char_Hand", new Vector3(0.038f, 0.052f, 0.032f), 10, 8), persistMesh);

        Mesh upperLegMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Char_UpperLeg", 0.082f, 0.098f, 0.39f, 12, 1), persistMesh);
        Mesh lowerLegMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Char_LowerLeg", 0.064f, 0.080f, 0.37f, 12, 1), persistMesh);
        Mesh bootMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Char_Boot", new Vector3(0.074f, 0.065f, 0.128f), 12, 8), persistMesh);
        Mesh bootCuffMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Char_BootCuff", 0.072f, 0.074f, 0.09f, 12, 1), persistMesh);

        GameObject pelvis = CreatePart("Pelvis", visualRoot.transform, pelvisMesh, pantsMat, new Vector3(0f, 0.87f, 0f));

        GameObject belt = CreatePart("Belt", pelvis.transform, beltMesh, bootMat, new Vector3(0f, 0.02f, 0f));
        belt.transform.localScale = new Vector3(1.06f, 1f, 0.78f);
        CreatePart("BeltBuckle", belt.transform, buckleMesh, brassMat, new Vector3(0f, 0.028f, 0.162f));

        GameObject torsoPivot = new GameObject("TorsoPivot");
        torsoPivot.transform.SetParent(pelvis.transform, false);
        torsoPivot.transform.localPosition = new Vector3(0f, 0.05f, 0f);

        GameObject torsoMeshObj = CreatePart("TorsoJacket", torsoPivot.transform, torsoMesh, jacketMat, Vector3.zero);
        torsoMeshObj.transform.localScale = new Vector3(1.08f, 1f, 0.72f);

        GameObject shirtFront = CreatePart("ShirtCollar", torsoPivot.transform,
            SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Char_ShirtFront", new Vector3(0.075f, 0.13f, 0.055f), 10, 8), persistMesh),
            shirtMat, new Vector3(0f, 0.34f, 0.105f));
        shirtFront.transform.localRotation = Quaternion.Euler(-12f, 0f, 0f);

        GameObject pack = new GameObject("Backpack");
        pack.transform.SetParent(torsoPivot.transform, false);
        pack.transform.localPosition = new Vector3(0f, 0.25f, -0.175f);
        CreatePart("PackBody", pack.transform, packBodyMesh, packMat, Vector3.zero);
        CreatePart("PackFlap", pack.transform, packFlapMesh, bandMat, new Vector3(0f, 0.155f, -0.01f));
        CreatePart("PackClasp", pack.transform, buckleMesh, brassMat, new Vector3(0f, 0.11f, -0.115f));
        GameObject bedroll = CreatePart("Bedroll", pack.transform, bedrollMesh, bedrollMat, new Vector3(-0.15f, 0.21f, 0f));
        bedroll.transform.localRotation = Quaternion.Euler(0f, 0f, -90f);
        CreatePart("StrapL", torsoPivot.transform, strapMesh, bandMat, new Vector3(-0.11f, 0.06f, 0.11f));
        CreatePart("StrapR", torsoPivot.transform, strapMesh, bandMat, new Vector3(0.11f, 0.06f, 0.11f));

        CreatePart("Neck", torsoPivot.transform, neckMesh, skinMat, new Vector3(0f, 0.45f, 0f));
        GameObject headPivot = new GameObject("HeadPivot");
        headPivot.transform.SetParent(torsoPivot.transform, false);
        headPivot.transform.localPosition = new Vector3(0f, 0.56f, 0f);

        CreatePart("Head", headPivot.transform, headMesh, skinMat, new Vector3(0f, 0.09f, 0f));
        CreatePart("HairBack", headPivot.transform, hairCapMesh, hairMat, new Vector3(0f, 0.14f, -0.02f));
        CreatePart("Nose", headPivot.transform, noseMesh, skinMat, new Vector3(0f, 0.075f, 0.128f));

        for (int side = -1; side <= 1; side += 2)
        {
            string tag = side < 0 ? "L" : "R";
            GameObject eye = CreatePart("Eye_" + tag, headPivot.transform, eyeMesh, scleraMat, new Vector3(side * 0.044f, 0.10f, 0.114f));
            eye.transform.localRotation = Quaternion.Euler(0f, side * 12f, 0f);
            CreatePart("Iris_" + tag, eye.transform, irisMesh, irisMat, new Vector3(0f, 0f, 0.008f));
            GameObject brow = CreatePart("Brow_" + tag, headPivot.transform, browMesh, hairMat, new Vector3(side * 0.045f, 0.132f, 0.118f));
            brow.transform.localRotation = Quaternion.Euler(0f, side * 10f, side * -6f);
        }

        if (style.hasBeard)
            CreatePart("Beard", headPivot.transform, beardMesh, hairMat, new Vector3(0f, 0.015f, 0.042f));
        else
        {
            // Ponytail / hair lock and gold historian collar brooch
            Mesh ponytailMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Char_Ponytail", 0.042f, 0.018f, 0.20f, 10, 1), persistMesh);
            GameObject pony = CreatePart("Ponytail", headPivot.transform, ponytailMesh, hairMat, new Vector3(0f, -0.02f, -0.145f));
            pony.transform.localRotation = Quaternion.Euler(22f, 0f, 0f);
            CreatePart("ScholarBrooch", torsoPivot.transform, buckleMesh, brassMat, new Vector3(0f, 0.36f, 0.142f));
        }

        GameObject hat = new GameObject("ExplorerHat");
        hat.transform.SetParent(headPivot.transform, false);
        hat.transform.localPosition = new Vector3(0f, 0.185f, -0.005f);
        hat.transform.localRotation = Quaternion.Euler(-5f, 0f, 0f);
        CreatePart("HatBrim", hat.transform, hatBrimMesh, hatMat, Vector3.zero);
        CreatePart("HatCrown", hat.transform, hatCrownMesh, hatMat, Vector3.zero);
        CreatePart("HatBand", hat.transform, hatBandMesh, bandMat, new Vector3(0f, 0.006f, 0f));

        BuildAdultArm("Left", -1f, torsoPivot.transform, upperArmMesh, forearmMesh, handMesh, jacketMat, skinMat,
            out Transform leftArmPivot, out Transform leftForearmPivot);
        BuildAdultArm("Right", 1f, torsoPivot.transform, upperArmMesh, forearmMesh, handMesh, jacketMat, skinMat,
            out Transform rightArmPivot, out Transform rightForearmPivot);

        BuildAdultLeg("Left", -1f, visualRoot.transform, upperLegMesh, lowerLegMesh, bootMesh, bootCuffMesh, pantsMat, bootMat,
            out Transform leftLegPivot, out Transform leftKneePivot);
        BuildAdultLeg("Right", 1f, visualRoot.transform, upperLegMesh, lowerLegMesh, bootMesh, bootCuffMesh, pantsMat, bootMat,
            out Transform rightLegPivot, out Transform rightKneePivot);

        ProceduralAnimator anim = root.AddComponent<ProceduralAnimator>();
        anim.rigType = ProceduralAnimator.RigType.Humanoid;
        anim.visualRoot = visualRoot.transform;
        anim.torso = torsoPivot.transform;
        anim.head = headPivot.transform;
        anim.leftArm = leftArmPivot;
        anim.rightArm = rightArmPivot;
        anim.leftForearm = leftForearmPivot;
        anim.rightForearm = rightForearmPivot;
        anim.leftLeg = leftLegPivot;
        anim.rightLeg = rightLegPivot;
        anim.leftKnee = leftKneePivot;
        anim.rightKnee = rightKneePivot;

        return root;
    }

    private static void BuildAdultArm(
        string sideName,
        float sideSign,
        Transform torsoPivot,
        Mesh upperMesh,
        Mesh forearmMesh,
        Mesh handMesh,
        Material sleeveMat,
        Material skinMat,
        out Transform armPivot,
        out Transform forearmPivot)
    {
        GameObject shoulder = new GameObject(sideName + "ArmPivot");
        shoulder.transform.SetParent(torsoPivot, false);
        shoulder.transform.localPosition = new Vector3(sideSign * 0.225f, 0.425f, 0f);

        CreatePart(sideName + "UpperArm", shoulder.transform, upperMesh, sleeveMat, new Vector3(0f, -0.26f, 0f));

        GameObject elbow = new GameObject(sideName + "ForearmPivot");
        elbow.transform.SetParent(shoulder.transform, false);
        elbow.transform.localPosition = new Vector3(0f, -0.26f, 0f);
        CreatePart(sideName + "Forearm", elbow.transform, forearmMesh, skinMat, new Vector3(0f, -0.24f, 0f));
        CreatePart(sideName + "Hand", elbow.transform, handMesh, skinMat, new Vector3(0f, -0.265f, 0.01f));

        armPivot = shoulder.transform;
        forearmPivot = elbow.transform;
    }

    private static void BuildAdultLeg(
        string sideName,
        float sideSign,
        Transform visualRoot,
        Mesh upperMesh,
        Mesh lowerMesh,
        Mesh bootMesh,
        Mesh bootCuffMesh,
        Material pantsMat,
        Material bootMat,
        out Transform legPivot,
        out Transform kneePivot)
    {
        GameObject hip = new GameObject(sideName + "LegPivot");
        hip.transform.SetParent(visualRoot, false);
        hip.transform.localPosition = new Vector3(sideSign * 0.105f, 0.86f, 0f);
        CreatePart(sideName + "UpperLeg", hip.transform, upperMesh, pantsMat, new Vector3(0f, -0.39f, 0f));

        GameObject knee = new GameObject(sideName + "KneePivot");
        knee.transform.SetParent(hip.transform, false);
        knee.transform.localPosition = new Vector3(0f, -0.39f, 0f);
        CreatePart(sideName + "LowerLeg", knee.transform, lowerMesh, pantsMat, new Vector3(0f, -0.37f, 0f));
        CreatePart(sideName + "BootCuff", knee.transform, bootCuffMesh, bootMat, new Vector3(0f, -0.415f, 0f));
        CreatePart(sideName + "BootFoot", knee.transform, bootMesh, bootMat, new Vector3(0f, -0.415f, 0.042f));

        legPivot = hip.transform;
        kneePivot = knee.transform;
    }

    /// <summary>
    /// Creates an articulated 8-legged 3D Jungle Spider Enemy with glowing eyes, fangs, and segmented legs.
    /// </summary>
    public static GameObject CreateJungleSpider(
        string name = "JungleSpider_Enemy",
        Func<Mesh, string, Mesh> persistMesh = null,
        Func<Material, string, Material> persistMat = null)
    {
        GameObject root = new GameObject(name);

        Material chitinDarkMat = MakeMat("Spider_ChitinDark", new Color(0.11f, 0.08f, 0.09f), 0.55f, 0.2f, persistMat);
        Material abdomenMat = MakeMat("Spider_Abdomen", new Color(0.45f, 0.07f, 0.07f), 0.45f, 0.1f, persistMat);
        Material stripeMat = MakeMat("Spider_Stripe", new Color(0.85f, 0.22f, 0.08f), 0.50f, 0.1f, persistMat);
        Material legMat = MakeMat("Spider_Leg", new Color(0.18f, 0.09f, 0.09f), 0.42f, 0.1f, persistMat);
        Material eyeMat = MakeEmissiveMat("Spider_Eye", new Color(1f, 0.22f, 0.05f), new Color(1f, 0.25f, 0.05f) * 2.2f, persistMat);
        Material fangMat = MakeMat("Spider_Fang", new Color(0.85f, 0.80f, 0.72f), 0.7f, 0.1f, persistMat);

        Mesh cephaloMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Spider_Cephalo", new Vector3(0.28f, 0.19f, 0.34f), 14, 10), persistMesh);
        Mesh abdomenMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Spider_Abdomen", new Vector3(0.42f, 0.34f, 0.50f), 16, 12), persistMesh);
        Mesh stripeMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Spider_Stripe", new Vector3(0.36f, 0.06f, 0.12f), 12, 6), persistMesh);
        Mesh eyeMesh = SaveMesh(ProceduralMeshUtils.CreateEllipsoid("Spider_Eye", new Vector3(0.036f, 0.036f, 0.032f), 8, 6), persistMesh);
        Mesh fangMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Spider_Fang", 0.038f, 0.008f, 0.18f, 8, 1), persistMesh);
        Mesh femurMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Spider_Femur", 0.054f, 0.038f, 0.56f, 10, 1), persistMesh);
        Mesh tibiaMesh = SaveMesh(ProceduralMeshUtils.CreateTaperedCylinder("Spider_Tibia", 0.038f, 0.014f, 0.78f, 10, 1), persistMesh);

        GameObject bodyPivot = new GameObject("SpiderBody");
        bodyPivot.transform.SetParent(root.transform, false);
        bodyPivot.transform.localPosition = new Vector3(0f, 0.48f, 0f);

        CreatePart("Cephalothorax", bodyPivot.transform, cephaloMesh, chitinDarkMat, new Vector3(0f, 0f, 0.12f));
        GameObject abd = CreatePart("Abdomen", bodyPivot.transform, abdomenMesh, abdomenMat, new Vector3(0f, 0.08f, -0.52f));
        CreatePart("Stripe1", abd.transform, stripeMesh, stripeMat, new Vector3(0f, 0.30f, 0.14f));
        CreatePart("Stripe2", abd.transform, stripeMesh, stripeMat, new Vector3(0f, 0.31f, -0.06f));

        Vector3[] eyeOffsets = {
            new Vector3(-0.08f, 0.07f, 0.42f), new Vector3(0.08f, 0.07f, 0.42f),
            new Vector3(-0.15f, 0.04f, 0.38f), new Vector3(0.15f, 0.04f, 0.38f),
            new Vector3(-0.04f, 0.11f, 0.41f), new Vector3(0.04f, 0.11f, 0.41f)
        };
        for (int e = 0; e < eyeOffsets.Length; e++)
            CreatePart("Eye_" + e, bodyPivot.transform, eyeMesh, eyeMat, eyeOffsets[e]);

        for (int side = -1; side <= 1; side += 2)
        {
            GameObject fang = CreatePart("Fang_" + (side < 0 ? "L" : "R"), bodyPivot.transform, fangMesh, fangMat, new Vector3(side * 0.11f, -0.04f, 0.41f));
            fang.transform.localRotation = Quaternion.Euler(140f, side * 12f, 0f);
        }

        Transform[] hipPivots = new Transform[8];
        Transform[] kneePivots = new Transform[8];
        float[] zOffsets = { 0.24f, 0.12f, -0.02f, -0.16f };
        float[] yawAngles = { 40f, 15f, -15f, -40f };

        for (int i = 0; i < 8; i++)
        {
            bool isRight = i >= 4;
            int idx = isRight ? (i - 4) : i;
            float side = isRight ? 1f : -1f;
            float yaw = isRight ? -yawAngles[idx] : yawAngles[idx];

            GameObject hip = new GameObject("LegHip_" + i);
            hip.transform.SetParent(bodyPivot.transform, false);
            hip.transform.localPosition = new Vector3(side * 0.22f, -0.04f, zOffsets[idx]);
            hip.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

            GameObject femur = CreatePart("Femur_" + i, hip.transform, femurMesh, legMat, Vector3.zero);
            femur.transform.localRotation = Quaternion.Euler(0f, 0f, side * -58f);

            Vector3 kneeOffset = femur.transform.localRotation * new Vector3(0f, 0.56f, 0f);
            GameObject knee = new GameObject("LegKnee_" + i);
            knee.transform.SetParent(hip.transform, false);
            knee.transform.localPosition = kneeOffset;

            GameObject tibia = CreatePart("Tibia_" + i, knee.transform, tibiaMesh, chitinDarkMat, Vector3.zero);
            tibia.transform.localRotation = Quaternion.Euler(0f, 0f, side * -152f);

            hipPivots[i] = hip.transform;
            kneePivots[i] = knee.transform;
        }

        ProceduralAnimator anim = root.AddComponent<ProceduralAnimator>();
        anim.rigType = ProceduralAnimator.RigType.Spider;
        anim.spiderBody = bodyPivot.transform;
        anim.spiderLegHips = hipPivots;
        anim.spiderLegKnees = kneePivots;

        return root;
    }

    private static GameObject CreatePart(string name, Transform parent, Mesh mesh, Material mat, Vector3 localPos)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        MeshFilter mf = go.AddComponent<MeshFilter>();
        mf.sharedMesh = mesh;
        MeshRenderer mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        return go;
    }

    private static Mesh SaveMesh(Mesh mesh, Func<Mesh, string, Mesh> persistMesh)
    {
        return persistMesh != null ? persistMesh(mesh, mesh.name) : mesh;
    }

    private static Material MakeMat(string name, Color color, float smoothness, float metallic, Func<Material, string, Material> persistMat)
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
}
