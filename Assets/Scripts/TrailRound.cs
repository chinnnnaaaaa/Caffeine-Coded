using UnityEngine;
using UnityEngine.InputSystem;

public class TrailRound : MonoBehaviour
{
    public Transform player;
    [HideInInspector] public float seconds = 60f;
    enum Page { Menu, Difficulty, Help, Playing, Paused, Won, Lost }
    Page page = Page.Menu;
    readonly string[] modes = { "EASY", "NORMAL", "HARD" };
    readonly int[] limits = { 60, 30, 15 };
    const string OldKey = "DucksGoldenAdventure_BestTime";
    string Key(int i) => OldKey + "_" + modes[i];
    int mode, score;
    double started, elapsed;
    float record;
    bool newBest, muted;
    TrailCoin[] coins;
    PlayerMovement movement;
    PlayerRespawn spawn;
    GameAudio sounds;
    AudioSource fx;
    BackgroundMusic music;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        sounds = GetComponent<GameAudio>();
        fx = GetComponent<AudioSource>();
        music = FindAnyObjectByType<BackgroundMusic>();
        coins = FindObjectsByType<TrailCoin>();
        if (player != null)
        {
            movement = player.GetComponent<PlayerMovement>();
            spawn = player.GetComponent<PlayerRespawn>();
        }
        if (!movement || !spawn || coins.Length < 7)
            Debug.LogError("Check GameManager Player, PlayerMovement, PlayerRespawn and seven active coins.");
        // The original course had only the 60-second timer.
        if (!PlayerPrefs.HasKey(Key(0)) && PlayerPrefs.HasKey(OldKey))
        {
            float old = PlayerPrefs.GetFloat(OldKey);
            if (old > 0 && old <= 60)
            {
                PlayerPrefs.SetFloat(Key(0), old);
                PlayerPrefs.Save();
            }
        }
        Show(Page.Menu);
    }

    void Show(Page next)
    {
        page = next;
        Time.timeScale = next == Page.Paused ? 0f : 1f;
        if (movement) movement.enabled = next == Page.Playing;
    }

    void ResetCourse()
    {
        if (sounds) sounds.StopSounds();
        score = 0;
        newBest = false;
        elapsed = 0;
        foreach (var coin in coins)
        {
            if (!coin) continue;
            coin.ResetCoin();
            if (coin.coinSparkle) coin.coinSparkle.Clear();
        }
        if (spawn) spawn.Respawn();
    }

    void Begin(int index)
    {
        if (!movement || !spawn || coins.Length < 7) return;
        mode = index;
        seconds = limits[mode];
        record = PlayerPrefs.GetFloat(Key(mode), float.MaxValue);
        ResetCourse();
        Show(Page.Playing);
        started = Time.timeAsDouble;
    }

    void Home()
    {
        ResetCourse();
        Show(Page.Menu);
    }

    // Time.timeAsDouble follows timeScale. Pause time is excluded.
    bool CheckClock()
    {
        if (page != Page.Playing) return false;
        elapsed = System.Math.Max(elapsed, Time.timeAsDouble - started);
        if (elapsed < seconds) return true;
        elapsed = seconds;
        Show(Page.Lost);
        if (sounds) sounds.PlayLose();
        return false;
    }

    void Update()
    {
        if (page == Page.Playing) CheckClock();
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
        switch (page)
        {
            case Page.Playing: Show(Page.Paused); break;
            case Page.Paused: Show(Page.Playing); break;
            case Page.Help:
            case Page.Difficulty: Show(Page.Menu); break;
        }
    }

    public bool CollectCoin(Transform other)
    {
        if (!player || !other || !other.IsChildOf(player) || !CheckClock()) return false;
        score++;
        if (score < coins.Length)
        {
            if (sounds) sounds.PlayCoin();
            return true;
        }
        Show(Page.Won);
        if (elapsed < record)
        {
            newBest = true;
            record = (float)elapsed;
            PlayerPrefs.SetFloat(Key(mode), record);
            PlayerPrefs.Save();
        }
        if (sounds) sounds.PlayWin();
        return true;
    }

    void OnDestroy() { Time.timeScale = 1f; }

    void Quit()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    readonly Color navy = new Color32(12,30,44,246);
    readonly Color gold = new Color32(255,210,33,255);
    readonly Color sky = new Color32(147,218,255,255);
    readonly Color green = new Color32(22,134,75,255);
    readonly Color blue = new Color32(25,100,180,255);
    readonly Color red = new Color32(184,46,58,255);
    readonly Color amber = new Color32(171,88,8,255);
    readonly Color purple = new Color32(111,62,169,255);
    const string Credit = "Developed by: Ma. Regina Dionisio";
    float width, height, x, y;
    int Remaining => Mathf.CeilToInt((float)(seconds - elapsed));

    void Box(Rect r, Color color)
    {
        var was = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = was;
    }

    void TextAt(Rect r, string text, int size, Color color)
    {
        var style = new GUIStyle(GUI.skin.label);
        style.fontSize = size;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = color;
        style.padding = new RectOffset();
        GUI.Label(r, text, style);
    }

    void Line(float top, string text, int size, Color color)
    {
        TextAt(new Rect(x-292, y+top, 584, size+16), text, size, color);
    }

    bool Button(float top, string text, Color color)
    {
        Rect r = new Rect(x-190, y+top, 380, 55);
        Box(new Rect(r.x,r.y+4,r.width,r.height), new Color(0,0,0,.35f));
        Box(r, r.Contains(Event.current.mousePosition) ? Color.Lerp(color, Color.white,.14f) : color);
        TextAt(r, text, 20, Color.white);
        return GUI.Button(r, "", GUIStyle.none);
    }

    void Panel(Color accent)
    {
        Box(new Rect(0,0,width,height), new Color(0,0,0,.49f));
        Box(new Rect(x-300,y-295,600,590), navy);
        Box(new Rect(x-300,y-295,600,7), accent);
    }

    string Best(int index)
    {
        return PlayerPrefs.HasKey(Key(index))
            ? PlayerPrefs.GetFloat(Key(index)).ToString("F2") + "s" : "No record";
    }

    void OnGUI()
    {
        if (coins == null) return;
        float scale = Mathf.Min(Screen.width/1280f, Screen.height/720f);
        if (scale <= 0) return;
        Matrix4x4 previous = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale,scale,1));
        width = Screen.width/scale;
        height = Screen.height/scale;
        x = width/2;
        y = height/2;
        switch (page)
        {
            case Page.Menu:
                Panel(gold);
                Line(-265,"CAFFEINE CODED PRESENTS",17,sky);
                Line(-217,"DUCK'S GOLDEN",54,gold);
                Line(-154,"ADVENTURE",48,Color.white);
                Line(-80,"Collect the coins. Beat the clock!",20,Color.white);
                if (Button(-20,"PLAY GAME",green)) Show(Page.Difficulty);
                if (Button(60,"HOW TO PLAY",blue)) Show(Page.Help);
                if (Button(140,"QUIT GAME",red)) Quit();
                Line(230,Credit,19,gold);
                break;
            case Page.Difficulty:
                Panel(gold);
                Line(-264,"CHOOSE DIFFICULTY",39,gold);
                Line(-193,"Same course. Three time limits.",20,sky);
                for (int i=0;i<3;i++)
                {
                    int top = -137 + i*108;
                    if (Button(top, modes[i]+"     "+limits[i]+" SECONDS",
                        i == 0 ? green : i == 1 ? amber : red)) Begin(i);
                    Line(top+58,"Best time  "+Best(i),17,Color.white);
                }
                if (Button(205,"BACK TO MENU",blue)) Show(Page.Menu);
                break;
            case Page.Help:
                Panel(gold);
                Line(-259,"HOW TO PLAY",41,gold);
                Line(-172,"W A S D  /  Arrow keys    Move",22,Color.white);
                Line(-118,"Space    Jump",22,Color.white);
                Line(-64,"Esc    Pause or resume",22,Color.white);
                Line(8,"Collect all "+coins.Length+" coins before time runs out.",21,sky);
                Line(58,"Easy 60s     Normal 30s     Hard 15s",20,gold);
                Line(111,"Falling off the island costs time. Keep going!",18,Color.white);
                if (Button(197,"BACK TO MENU",blue)) Show(Page.Menu);
                break;
            case Page.Playing: HUD(); break;
            case Page.Paused:
                HUD();
                Panel(gold);
                Line(-264,"GAME PAUSED",43,gold);
                Line(-198,modes[mode]+"   /   "+Remaining+"s left",20,sky);
                if (Button(-137,"RESUME GAME",green)) Show(Page.Playing);
                if (Button(-67,"RESTART GAME",blue)) Begin(mode);
                if (Button(3, music ? (music.IsMuted ? "MUSIC OFF" : "MUSIC ON")
                    : "MUSIC UNAVAILABLE",amber) && music) music.ToggleMusic();
                if (Button(73, muted ? "SOUND FX OFF" : "SOUND FX ON",purple))
                {
                    muted = !muted;
                    if (fx) fx.mute = muted;
                }
                if (Button(143,"MAIN MENU",red)) Home();
                Line(229,"Press Esc to resume",17,sky);
                break;
            default: HUD(); Results(); break;
        }
        GUI.matrix = previous;
    }

    void HUD()
    {
        Color timer = Remaining <= 10 ? new Color(1,.38f,.33f) : Color.white;
        Box(new Rect(25,25,250,75),navy);
        Box(new Rect(25,25,7,75),gold);
        TextAt(new Rect(32,25,243,75),"COINS  "+score+" / "+coins.Length,28,gold);
        Box(new Rect(width-275,25,250,75),navy);
        Box(new Rect(width-32,25,7,75),timer);
        TextAt(new Rect(width-275,25,243,75),"TIME  "+Remaining+"s",28,timer);
        if (page != Page.Playing) return;
        Box(new Rect(x-132,25,264,46),navy);
        TextAt(new Rect(x-132,25,264,46),modes[mode]+"   /   ESC TO PAUSE",16,sky);
    }

    void Results()
    {
        bool won = page == Page.Won;
        Color accent = won ? new Color(.30f,1,.50f) : new Color(1,.38f,.35f);
        Panel(accent);
        Line(-270,won ? "YOU WIN!" : "GAME OVER!",48,accent);
        Line(-198,won ? (newBest ? "NEW BEST TIME!" : "Amazing work!")
            : "Better luck next time!",22,gold);
        Line(-147,"Coins Collected: "+score+" / "+coins.Length,22,Color.white);
        Line(-102,won ? "Completion Time: "+elapsed.ToString("F2")+"s"
            : "Coins Missed: "+(coins.Length-score),22,Color.white);
        Line(-57,"Time Remaining: "+Remaining+"s",22,Color.white);
        Box(new Rect(x-238,y+2,476,55),new Color(.12f,.20f,.28f));
        Line(10,modes[mode]+" BEST TIME: "+Best(mode),22,gold);
        if (Button(82,won ? "PLAY AGAIN" : "TRY AGAIN",green)) Begin(mode);
        if (Button(153,"MAIN MENU",blue)) Home();
        Line(230,Credit,17,gold);
    }
}