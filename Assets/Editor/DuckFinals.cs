using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine.SceneManagement;
using System.IO;
using System.Collections.Generic;
using System.IO.Compression;

public static class DuckFinals
{
    const string Menu = "Duck Finals/";
    static string Root => Directory.GetParent(Application.dataPath).FullName;
    static string Stamp => System.DateTime.Now.ToString("yyyyMMdd-HHmmss");
    static string Output => Path.Combine(Directory.GetParent(Root).FullName,"Duck Deliveries");

    [MenuItem(Menu+"1  Check scene")]
    static void Check() => Validate(true);

    static bool Validate(bool report)
    {
        var errors = new List<string>();
        var scene = SceneManager.GetActiveScene();
        if (EditorApplication.isPlayingOrWillChangePlaymode) errors.Add("Exit Play Mode.");
        if (scene.name != "DuckAdventure" || scene.isDirty || SceneManager.sceneCount != 1)
            errors.Add("Open only DuckAdventure and save it with Ctrl+S.");
        var managers = Object.FindObjectsByType<TrailRound>();
        if (managers.Length != 1) errors.Add("Use one active GameManager with TrailRound.");
        else
        {
            var m = managers[0];
            if (!m.player || !m.player.GetComponent<PlayerMovement>() ||
                !m.player.GetComponent<PlayerRespawn>() || !m.player.GetComponent<CharacterController>())
                errors.Add("Assign the Player with movement, respawn and CharacterController.");
            if (!m.GetComponent<GameAudio>() || !m.GetComponent<AudioSource>())
                errors.Add("Check GameAudio and AudioSource on GameManager.");
        }
        if (!Object.FindAnyObjectByType<BackgroundMusic>()) errors.Add("Check MusicManager.");
        if (Object.FindObjectsByType<AudioListener>().Length != 1) errors.Add("Check for one Audio Listener.");
        var coins = Object.FindObjectsByType<TrailCoin>();
        if (coins.Length < 7) errors.Add("At least seven active TrailCoin objects required.");
        foreach (var c in coins)
        {
            if (!c.coinSparkle || !c.GetComponent<Rigidbody>() ||
                !c.GetComponent<SphereCollider>() || c.transform.childCount == 0)
                errors.Add("Check pickup settings on "+c.name);
        }
        foreach (var obj in scene.GetRootGameObjects())
            foreach (var t in obj.GetComponentsInChildren<Transform>(true))
                if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)
                    errors.Add("Missing script on "+t.name);
        if (report || errors.Count>0) EditorUtility.DisplayDialog("Duck Adventure",
            errors.Count==0 ? "Scene references passed. "+coins.Length+" coins found. Test gameplay separately."
            : string.Join("\n",errors), "OK");
        return errors.Count==0;
    }

    // The instructor's Head, Beak and eyes are scaled spheres. Render a close-up
    // directly from those local transforms with a custom light and a gold rim.
    struct Part
    {
        public Matrix4x4 inverse;
        public Color color;
    }

    [MenuItem(Menu+"2  Create and apply duck icon")]
    static void Icon()
    {
        if (EditorApplication.isPlaying) return;
        if (File.Exists(Path.Combine(Root,"Assets/DuckFinalsIcon.png")))
        {
            ApplyIcon("Assets/DuckFinalsIcon.png");
            return;
        }
        var duck = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SET A/Prefabs/Duck Model.prefab");
        Transform head = duck ? duck.transform.Find("Head") : null;
        if (!head) { EditorUtility.DisplayDialog("Icon","Check Assets/SET A/Prefabs/Duck Model.prefab and its Head child.","OK"); return; }
        var parts = new List<Part>();
        foreach (var t in head.GetComponentsInChildren<Transform>(true))
        {
            if (!t.GetComponent<MeshFilter>()) continue;
            var matrix = head.worldToLocalMatrix * t.localToWorldMatrix;
            parts.Add(new Part {inverse=matrix.inverse, color=t.name.StartsWith("Eye") ?
                new Color(.065f,.095f,.15f) : t.name=="Beak" ?
                new Color(1f,.46f,.045f) : new Color(1f,.86f,.11f)});
        }
        if (parts.Count < 4) { Debug.LogError("Duck head meshes are incomplete."); return; }
        const int n = 512;
        var texture = new Texture2D(n,n,TextureFormat.RGBA32,false);
        var pix = new Color32[n*n];
        var light = new Vector3(.52f,.72f,.65f).normalized;
        Vector3 ray = Vector3.back;
        for (int j=0;j<n;j++) for (int i=0;i<n;i++)
        {
            float x=(2*i+1f)/n-1, y=(2*j+1f)/n-1;
            float r=Mathf.Sqrt(x*x+y*y);
            if (r>.995f) continue;
            Color color = r>.955f ? new Color(.04f,.11f,.18f) :
                r>.904f ? new Color(1f,.73f,.12f) :
                Color.Lerp(new Color(.02f,.20f,.36f),new Color(.06f,.64f,.71f),(y+1)/2);
            Vector3 origin = new Vector3(-x*.625f,y*.625f,2);
            float closest=100;
            foreach (var p in parts)
            {
                Vector3 o=p.inverse.MultiplyPoint3x4(origin);
                Vector3 d=p.inverse.MultiplyVector(ray);
                float a=d.sqrMagnitude,b=Vector3.Dot(o,d);
                float disc=b*b-a*(o.sqrMagnitude-.25f);
                if (disc<0) continue;
                float depth=(-b-Mathf.Sqrt(disc))/a;
                if (depth>=closest) continue;
                closest=depth;
                Vector3 normal=p.inverse.transpose.MultiplyVector(o+d*depth).normalized;
                float diffuse=Mathf.Clamp01(.52f+.54f*Vector3.Dot(normal,light));
                float shine=Mathf.Pow(Mathf.Clamp01(Vector3.Dot(normal,(light-ray).normalized)),55);
                color=p.color*(.61f+.47f*diffuse)+Color.white*(.76f*shine);
            }
            color.a=1;
            pix[j*n+i]=color;
        }
        texture.SetPixels32(pix);
        texture.Apply();
        string path=AssetDatabase.GenerateUniqueAssetPath("Assets/DuckFinalsIcon.png");
        File.WriteAllBytes(Path.Combine(Root,path),texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        ApplyIcon(path);
    }
    static void ApplyIcon(string path)
    {
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        importer.alphaIsTransparency=true;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled=false;
        importer.SaveAndReimport();
        var icon=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        EditorGUIUtility.PingObject(icon);
        var target=NamedBuildTarget.Standalone;
        int count=PlayerSettings.GetIconSizes(target,IconKind.Any).Length;
        if (count>0)
        {
            var slots=new Texture2D[count];
            for(int i=0;i<count;i++) slots[i]=icon;
            PlayerSettings.SetIcons(target,slots,IconKind.Any);
            AssetDatabase.SaveAssets();
        }
        EditorUtility.DisplayDialog("Icon created",path+(count>0 ?
            "\nStandalone icons assigned. Check the built EXE." :
            "\nDrag the PNG to Edit > Project Settings > Player > Default Icon."),"OK");
    }

    [MenuItem(Menu+"3  Build Windows game and ZIP")]
    static void Build()
    {
        if (!Validate(false)) return;
        const BuildTarget target=BuildTarget.StandaloneWindows64;
        if (EditorUserBuildSettings.activeBuildTarget!=target ||
            !BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,target))
        {
            EditorUtility.DisplayDialog("Windows build","File > Build Profiles > Windows. Switch to Windows x86-64, then run this command again.","OK");
            return;
        }
        string folder=Path.Combine(Output,"DuckAdventure-Windows-"+Stamp);
        Directory.CreateDirectory(folder);
        string exe=Path.Combine(folder,"DuckAdventure.exe");
        var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=new[]{SceneManager.GetActiveScene().path}, target=target,
            locationPathName=exe, options=BuildOptions.None
        });
        if (result.summary.result!=BuildResult.Succeeded || !File.Exists(exe))
        { Debug.LogError("Windows build failed. Read the first red Console message."); return; }
        string zip=folder+".zip";
        using(var archive=ZipFile.Open(zip,ZipArchiveMode.Create))
        foreach(var file in Directory.GetFiles(folder,"*",SearchOption.AllDirectories))
        {
            string name=file.Substring(folder.Length+1).Replace('\\','/');
            if (!name.Contains("DoNotShip") && !name.Contains("BackUpThisFolder"))
                archive.CreateEntryFromFile(file,name);
        }
        EditorUtility.RevealInFinder(exe);
        Debug.Log("Windows build ZIP: "+zip);
    }

    [MenuItem(Menu+"4  Save local source backup")]
    static void Backup()
    {
        if (EditorApplication.isPlaying || SceneManager.GetActiveScene().isDirty)
        { EditorUtility.DisplayDialog("Backup","Stop Play Mode and save your scene first.","OK"); return; }
        AssetDatabase.SaveAssets();
        Directory.CreateDirectory(Output);
        string zip=Path.Combine(Output,"DuckAdventure-Source-"+Stamp+".zip");
        using(var archive=ZipFile.Open(zip,ZipArchiveMode.Create))
        foreach(string name in new[]{"Assets","Packages","ProjectSettings"})
        foreach(string file in Directory.GetFiles(Path.Combine(Root,name),"*",SearchOption.AllDirectories))
            archive.CreateEntryFromFile(file,file.Substring(Root.Length+1).Replace('\\','/'));
        EditorUtility.RevealInFinder(zip);
    }
}
