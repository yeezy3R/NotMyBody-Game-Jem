using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NotMyBody
{
    public enum GState { Title, Card, Dialogue, Choice, Reset, Busy, Ending }

    // Controla o jogo todo. Cria-se sozinho quando carregas Play em qualquer cena.
    public class GameManager : MonoBehaviour
    {
        public const int MaxResets = 5;
        public static GameManager I;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (I != null) return;
            new GameObject("NotMyBody_Game").AddComponent<GameManager>();
        }

        Camera cam;
        Vector3 camBase;
        float shakeAmt, shakeTime, shakeDur, flash;

        LevelScene scene;
        List<Level> levels;
        Level cur;
        int resets;
        float shame, shameShown;
        GState state = GState.Title;

        string lineName, lineText;
        bool lineNarr, advance, skip;
        float typed;
        int lastBlip;
        float blipPitch = 1f;

        Beat choiceBeat;
        int chosen = -1;

        float cardAlpha;
        string cardTitle, cardSub, cardSmall;

        GUIStyle sTitle, sSub, sText, sNarr, sName, sBtn, sSmall, sHud, sCardTitle, sCardSub, sHint;
        Texture2D texBtn, texBtnHover, texBtnActive;

        void Awake()
        {
            if (I != null && I != this) { Destroy(gameObject); return; }
            I = this;
            DontDestroyOnLoad(gameObject);

            cam = Camera.main;
            if (cam == null)
            {
                var c = new GameObject("Main Camera") { tag = "MainCamera" };
                cam = c.AddComponent<Camera>();
                c.AddComponent<AudioListener>();
            }
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.transform.SetPositionAndRotation(new Vector3(0, 0, -10f), Quaternion.identity);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            camBase = cam.transform.position;
            var vol = GameObject.Find("Global Volume");
            if (vol != null) vol.SetActive(false);
            if (FindAnyObjectByType<AudioListener>() == null) cam.gameObject.AddComponent<AudioListener>();

            Sfx.Init(gameObject);
            levels = Levels.All();
            SetScene(Scenes.Bedroom());
            state = GState.Title;
        }

        // ---------- API usada pelas cenas ----------
        public void Shake(float amt, float dur) { shakeAmt = amt; shakeDur = dur; shakeTime = dur; }
        public void Flash(float a) { flash = Mathf.Max(flash, a); }

        void SetScene(LevelScene s)
        {
            if (scene != null && scene.root != null) Destroy(scene.root);
            scene = s;
            cam.backgroundColor = s.bg;
        }

        // ---------- fluxo ----------
        void StartGame()
        {
            resets = 0;
            StopAllCoroutines();
            StartCoroutine(Run());
        }

        IEnumerator Run()
        {
            for (int i = 0; i < levels.Count && resets < MaxResets; i++)
                yield return PlayLevel(levels[i]);
            yield return Ending();
        }

        IEnumerator PlayLevel(Level L)
        {
            cur = L;
            cardTitle = L.time;
            cardSub = L.place;
            cardSmall = $"Resets: {resets}/{MaxResets}";
            state = GState.Card;
            if (cardAlpha < 1f) yield return Fade(cardAlpha, 1f, 0.5f);
            SetScene(L.build());
            shame = 0; shameShown = 0;
            yield return WaitOrSkip(2.0f);
            yield return Fade(1f, 0f, 0.6f);

            var q = new List<Beat>(L.beats);
            while (q.Count > 0)
            {
                var b = q[0];
                q.RemoveAt(0);
                if (b.act != null)
                {
                    state = GState.Busy;
                    yield return b.act(scene);
                }
                if (b.options != null)
                {
                    choiceBeat = b;
                    chosen = -1;
                    state = GState.Choice;
                    while (chosen < 0) yield return null;
                    var o = b.options[chosen];
                    choiceBeat = null;
                    Sfx.Play("pop", 0.6f);
                    AddShame(o.shame);
                    if (o.act != null) { state = GState.Busy; yield return o.act(scene); }
                    if (o.then != null) q.InsertRange(0, o.then);
                }
                else
                {
                    AddShame(b.shame);
                    if (!string.IsNullOrEmpty(b.text)) yield return ShowLine(b.who, b.text);
                }
            }

            state = GState.Busy;
            AddShame(100);
            while (shameShown < 99.5f) yield return null;
            yield return new WaitForSeconds(0.5f);

            chosen = -1;
            state = GState.Reset;
            Sfx.Play("gasp", 0.5f);
            while (chosen < 0) yield return null;
            var r = L.resets[chosen];
            state = GState.Busy;
            yield return Deaths.Play(r.kind, scene);
            resets++;

            yield return new WaitForSeconds(0.3f);
            cardTitle = $"RESET {resets}/{MaxResets}";
            cardSub = L.epitaph;
            cardSmall = r.label;
            state = GState.Card;
            yield return Fade(0f, 1f, 0.6f);
            Sfx.Play("ding");
            yield return WaitOrSkip(2.6f);
        }

        IEnumerator Ending()
        {
            cur = null;
            cardTitle = "07:00";
            cardSub = "O despertador toca.";
            cardSmall = "";
            state = GState.Card;
            if (cardAlpha < 1f) yield return Fade(cardAlpha, 1f, 0.5f);
            SetScene(Scenes.Bedroom());
            Sfx.Play("alarm");
            yield return WaitOrSkip(1.6f);
            yield return Fade(1f, 0f, 0.8f);
            state = GState.Ending;
        }

        void AddShame(int v) { shame = Mathf.Clamp(shame + v, 0f, 100f); }

        IEnumerator ShowLine(string who, string text)
        {
            lineNarr = who == null;
            lineName = scene.NameOf(who);
            lineText = text;
            typed = 0;
            lastBlip = 0;
            advance = false;
            var ch = scene.Get(who);
            blipPitch = ch == null ? 0.8f : who == "tu" ? 1.0f : 0.7f + (Mathf.Abs(who.GetHashCode()) % 7) * 0.12f;
            state = GState.Dialogue;
            if (ch != null) ch.talking = true;
            while (typed < text.Length)
            {
                typed += Time.deltaTime * 50f;
                if ((int)typed / 3 > lastBlip && !lineNarr) { lastBlip = (int)typed / 3; Sfx.Blip(blipPitch); }
                if (advance) { advance = false; typed = text.Length; }
                yield return null;
            }
            if (ch != null) ch.talking = false;
            while (!advance) yield return null;
            advance = false;
        }

        IEnumerator Fade(float from, float to, float dur)
        {
            float e = 0;
            while (e < dur)
            {
                e += Time.deltaTime;
                cardAlpha = Mathf.Lerp(from, to, e / dur);
                yield return null;
            }
            cardAlpha = to;
        }

        IEnumerator WaitOrSkip(float t)
        {
            skip = false;
            float e = 0;
            while (e < t && !skip) { e += Time.deltaTime; yield return null; }
            skip = false;
        }

        // ---------- input / update ----------
        void Update()
        {
            var kb = Keyboard.current;
            var ms = Mouse.current;
            bool press = (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame))
                         || (ms != null && ms.leftButton.wasPressedThisFrame);

            if (state == GState.Dialogue && press) advance = true;
            if (state == GState.Card && press) skip = true;
            if (state == GState.Title && kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame)) StartGame();
            if (state == GState.Ending && kb != null && kb.rKey.wasPressedThisFrame) StartGame();

            if ((state == GState.Choice || state == GState.Reset) && kb != null)
            {
                int n = state == GState.Choice ? choiceBeat.options.Length : cur.resets.Length;
                if (kb.digit1Key.wasPressedThisFrame || kb.numpad1Key.wasPressedThisFrame) Pick(0, n);
                if (kb.digit2Key.wasPressedThisFrame || kb.numpad2Key.wasPressedThisFrame) Pick(1, n);
                if (kb.digit3Key.wasPressedThisFrame || kb.numpad3Key.wasPressedThisFrame) Pick(2, n);
            }

            shameShown = Mathf.MoveTowards(shameShown, shame, 45f * Time.deltaTime);
            var p = scene?.player;
            if (p != null && !p.animLocked && cur != null)
            {
                p.blush = shameShown / 100f;
                p.tremble = shameShown > 70f ? (shameShown - 70f) / 30f : 0f;
            }
            flash = Mathf.Max(0f, flash - Time.deltaTime * 2.5f);
        }

        void Pick(int i, int n) { if (i < n && chosen < 0) chosen = i; }

        void LateUpdate()
        {
            if (shakeTime > 0)
            {
                shakeTime -= Time.deltaTime;
                float k = Mathf.Clamp01(shakeTime / Mathf.Max(0.01f, shakeDur));
                cam.transform.position = camBase + (Vector3)(Random.insideUnitCircle * shakeAmt * k);
            }
            else cam.transform.position = camBase;
        }

        // ---------- UI (IMGUI, escalado para 1080p) ----------
        static Texture2D Tex(Color c)
        {
            var t = new Texture2D(1, 1);
            t.SetPixel(0, 0, c);
            t.Apply();
            return t;
        }

        void Styles()
        {
            if (sText != null) return;
            texBtn = Tex(new Color(0.1f, 0.1f, 0.16f, 0.94f));
            texBtnHover = Tex(new Color(0.85f, 0.25f, 0.45f, 0.97f));
            texBtnActive = Tex(new Color(1f, 0.45f, 0.6f, 1f));

            sTitle = new GUIStyle(GUI.skin.label) { fontSize = 130, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            sTitle.normal.textColor = Color.white;
            sSub = new GUIStyle(sTitle) { fontSize = 40, fontStyle = FontStyle.Italic, wordWrap = true };
            sText = new GUIStyle(GUI.skin.label) { fontSize = 38, wordWrap = true, alignment = TextAnchor.UpperLeft };
            sText.normal.textColor = Color.white;
            sNarr = new GUIStyle(sText) { fontStyle = FontStyle.Italic };
            sNarr.normal.textColor = new Color(0.85f, 0.85f, 0.9f);
            sName = new GUIStyle(GUI.skin.label) { fontSize = 32, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            sName.normal.textColor = Color.white;
            sHud = new GUIStyle(sName) { fontSize = 26, alignment = TextAnchor.MiddleLeft };
            sSmall = new GUIStyle(sHud) { fontStyle = FontStyle.Normal, alignment = TextAnchor.MiddleRight };
            sHint = new GUIStyle(sSmall) { fontSize = 24 };
            sHint.normal.textColor = new Color(1, 1, 1, 0.6f);
            sCardTitle = new GUIStyle(sTitle) { fontSize = 120 };
            sCardSub = new GUIStyle(sSub) { fontSize = 46 };

            sBtn = new GUIStyle(GUI.skin.button) { fontSize = 32, alignment = TextAnchor.MiddleLeft, wordWrap = true };
            sBtn.padding = new RectOffset(30, 30, 10, 10);
            sBtn.normal.background = texBtn;
            sBtn.hover.background = texBtnHover;
            sBtn.active.background = texBtnActive;
            sBtn.focused.background = texBtn;
            sBtn.normal.textColor = sBtn.hover.textColor = sBtn.active.textColor = sBtn.focused.textColor = Color.white;
        }

        static void Rect(Rect r, Color c)
        {
            var old = GUI.color;
            GUI.color = new Color(c.r, c.g, c.b, c.a * old.a);
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = old;
        }

        static void Shadowed(Rect r, string text, GUIStyle st, float off = 4f)
        {
            var col = st.normal.textColor;
            st.normal.textColor = new Color(0, 0, 0, 0.7f);
            GUI.Label(new Rect(r.x + off, r.y + off, r.width, r.height), text, st);
            st.normal.textColor = col;
            GUI.Label(r, text, st);
        }

        void OnGUI()
        {
            Styles();
            float sc = Screen.height / 1080f;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(sc, sc, 1f));
            float W = Screen.width / sc, H = 1080f;

            switch (state)
            {
                case GState.Title: DrawTitle(W, H); break;
                case GState.Dialogue:
                    DrawHud(W);
                    DrawBox(W, H, lineName, lineText.Substring(0, Mathf.Min(lineText.Length, (int)typed)), lineNarr, typed >= lineText.Length);
                    break;
                case GState.Choice:
                    DrawHud(W);
                    DrawBox(W, H, "O QUE FAZES?", choiceBeat.text, true, false);
                    DrawChoices(W, H);
                    break;
                case GState.Busy: DrawHud(W); break;
                case GState.Reset: DrawHud(W); DrawReset(W, H); break;
                case GState.Ending: DrawEnding(W, H); break;
            }

            if (flash > 0) Rect(new Rect(0, 0, W, H), new Color(1, 1, 1, flash));
            if (cardAlpha > 0) DrawCard(W, H);
        }

        void DrawHud(float W)
        {
            if (cur == null) return;
            float jitter = shameShown > 80f ? Random.Range(-2f, 2f) : 0f;
            var bar = new Rect(40 + jitter, 36 + jitter, 560, 46);
            Rect(new Rect(bar.x - 4, bar.y - 4, bar.width + 8, bar.height + 8), new Color(0, 0, 0, 0.75f));
            Rect(new Rect(bar.x, bar.y, bar.width * shameShown / 100f, bar.height), cur.meterColor);
            Shadowed(new Rect(bar.x + 16, bar.y, bar.width, bar.height), $"{cur.meter}  {Mathf.RoundToInt(shameShown)}%", sHud, 2f);
            Shadowed(new Rect(W - 840, 30, 800, 40), $"{cur.time}  ·  {cur.place}", sSmall, 2f);
            Shadowed(new Rect(W - 840, 72, 800, 34), $"Resets: {resets}/{MaxResets}", sSmall, 2f);
        }

        void DrawBox(float W, float H, string name, string text, bool narr, bool done)
        {
            var box = new Rect(60, H - 300, W - 120, 250);
            Rect(box, new Color(0.04f, 0.04f, 0.08f, 0.88f));
            Rect(new Rect(box.x, box.y, box.width, 4), new Color(1, 1, 1, 0.25f));
            if (!string.IsNullOrEmpty(name))
            {
                float w = sName.CalcSize(new GUIContent(name)).x + 50;
                var tag = new Rect(box.x + 30, box.y - 50, w, 56);
                Rect(tag, narr ? new Color(0.3f, 0.3f, 0.4f, 0.95f) : new Color(0.85f, 0.25f, 0.45f, 0.97f));
                GUI.Label(tag, name, sName);
            }
            GUI.Label(new Rect(box.x + 40, box.y + 30, box.width - 80, box.height - 60), text, narr ? sNarr : sText);
            if (done && Mathf.Repeat(Time.time, 1f) < 0.65f)
                GUI.Label(new Rect(box.xMax - 420, box.yMax - 46, 390, 36), "ESPAÇO / CLIQUE  >>", sHint);
        }

        void DrawChoices(float W, float H)
        {
            var opts = choiceBeat.options;
            float bw = Mathf.Min(W - 200, 1300), bh = 84, gap = 16;
            float y0 = H - 330 - opts.Length * (bh + gap);
            for (int i = 0; i < opts.Length; i++)
            {
                var r = new Rect((W - bw) / 2f, y0 + i * (bh + gap), bw, bh);
                if (GUI.Button(r, $"{i + 1}.  {opts[i].text}", sBtn)) Pick(i, opts.Length);
            }
        }

        void DrawReset(float W, float H)
        {
            Rect(new Rect(0, 0, W, H), new Color(0.25f, 0f, 0.08f, 0.6f));
            Shadowed(new Rect(0, 150, W, 150), "QUERES FAZER RESET?", sTitle, 6f);
            string how = cur.meter == "RAIVA" ? "Escolhe como vais morrer de raiva:" : "Escolhe como vais morrer de vergonha:";
            Shadowed(new Rect(0, 300, W, 60), how, sSub, 3f);
            float bw = Mathf.Min(W - 200, 1000), bh = 100;
            for (int i = 0; i < cur.resets.Length; i++)
            {
                var r = new Rect((W - bw) / 2f, 420 + i * (bh + 22), bw, bh);
                if (GUI.Button(r, $"{i + 1}.  {cur.resets[i].label}", sBtn)) Pick(i, cur.resets.Length);
            }
            Shadowed(new Rect(0, 820, W, 50), $"Reset {resets + 1} de {MaxResets}", sSub, 2f);
        }

        void DrawTitle(float W, float H)
        {
            Rect(new Rect(0, 0, W, H), new Color(0, 0, 0, 0.45f));
            Shadowed(new Rect(0, 170, W, 180), "NOT MY BODY", sTitle, 8f);
            Shadowed(new Rect(W * 0.1f, 360, W * 0.8f, 120), "Um dia normal. Cinco formas de morrer de vergonha.", sSub, 3f);
            var r = new Rect((W - 600) / 2f, 560, 600, 110);
            var old = sBtn.alignment;
            sBtn.alignment = TextAnchor.MiddleCenter;
            sBtn.fontSize = 44;
            if (GUI.Button(r, "COMEÇAR O DIA", sBtn)) StartGame();
            sBtn.alignment = old;
            sBtn.fontSize = 32;
            var hint = new GUIStyle(sHint) { alignment = TextAnchor.MiddleCenter, fontSize = 28 };
            GUI.Label(new Rect(0, 720, W, 40), "ESPAÇO / CLIQUE para avançar   ·   1 2 3 para escolher", hint);
            GUI.Label(new Rect(0, H - 70, W, 40), "Game Jam · feito 100% em código no Unity", hint);
        }

        void DrawEnding(float W, float H)
        {
            Rect(new Rect(0, 0, W, H), new Color(0, 0, 0, 0.55f));
            Shadowed(new Rect(0, 120, W, 150), "FIM DO DIA", sTitle, 6f);
            Shadowed(new Rect(W * 0.12f, 300, W * 0.76f, 220),
                "Afinal foi só um sonho.\nCinco resets. Cinco vergonhas.\nToda a gente já quis desaparecer pelo menos uma vez — e no dia seguinte, a vida continua.",
                sSub, 3f);
            float bw = 640;
            var old = sBtn.alignment;
            sBtn.alignment = TextAnchor.MiddleCenter;
            if (GUI.Button(new Rect((W - bw) / 2f, 600, bw, 96), "VIVER O DIA OUTRA VEZ (R)", sBtn)) StartGame();
            if (GUI.Button(new Rect((W - bw) / 2f, 716, bw, 96), "SAIR", sBtn))
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
            sBtn.alignment = old;
        }

        void DrawCard(float W, float H)
        {
            var old = GUI.color;
            GUI.color = new Color(1, 1, 1, cardAlpha);
            Rect(new Rect(0, 0, W, H), Color.black);
            GUI.Label(new Rect(0, 330, W, 160), cardTitle, sCardTitle);
            GUI.Label(new Rect(W * 0.1f, 500, W * 0.8f, 140), cardSub, sCardSub);
            if (!string.IsNullOrEmpty(cardSmall))
            {
                var st = new GUIStyle(sHint) { alignment = TextAnchor.MiddleCenter, fontSize = 30 };
                GUI.Label(new Rect(0, 660, W, 50), cardSmall, st);
            }
            GUI.color = old;
        }
    }
}
