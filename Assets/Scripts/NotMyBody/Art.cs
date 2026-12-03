using System;
using System.Collections.Generic;
using UnityEngine;

namespace NotMyBody
{
    // Todos os "assets" do jogo sao gerados em codigo: formas, texto e sons.
    public static class Art
    {
        static Sprite square, circle, triangle;
        static Font font;

        public static Sprite Square => square != null ? square : (square = Make(0));
        public static Sprite Circle => circle != null ? circle : (circle = Make(1));
        public static Sprite Triangle => triangle != null ? triangle : (triangle = Make(2));
        public static Font Font => font != null ? font : (font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));

        static Sprite Make(int kind)
        {
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float a = 1f;
                float fx = (x + 0.5f) / n, fy = (y + 0.5f) / n;
                if (kind == 1)
                {
                    float d = Vector2.Distance(new Vector2(fx, fy), new Vector2(0.5f, 0.5f));
                    a = Mathf.Clamp01((0.5f - d) * n);
                }
                else if (kind == 2)
                {
                    float half = 0.5f * (1f - fy);
                    a = Mathf.Clamp01((half - Mathf.Abs(fx - 0.5f)) * n);
                }
                px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255));
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n, 0, SpriteMeshType.FullRect);
        }

        public static Color Hex(string h)
        {
            ColorUtility.TryParseHtmlString(h, out var c);
            return c;
        }

        public static Color A(Color c, float a) { c.a = a; return c; }

        public static SpriteRenderer Shape(Sprite s, Transform parent, float x, float y, float w, float h, Color c, int order, string name = "shape")
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(x, y, 0f);
            go.transform.localScale = new Vector3(w, h, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = s;
            sr.color = c;
            sr.sortingOrder = order;
            return sr;
        }

        public static SpriteRenderer Box(Transform p, float x, float y, float w, float h, Color c, int order, string name = "box")
            => Shape(Square, p, x, y, w, h, c, order, name);

        public static SpriteRenderer Ellipse(Transform p, float x, float y, float w, float h, Color c, int order, string name = "ellipse")
            => Shape(Circle, p, x, y, w, h, c, order, name);

        public static SpriteRenderer Tri(Transform p, float x, float y, float w, float h, Color c, int order, float rot = 0f, string name = "tri")
        {
            var sr = Shape(Triangle, p, x, y, w, h, c, order, name);
            sr.transform.localRotation = Quaternion.Euler(0, 0, rot);
            return sr;
        }

        public static TextMesh Label(Transform parent, string text, float x, float y, float size, Color c, int order)
        {
            var go = new GameObject("label");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(x, y, 0f);
            var tm = go.AddComponent<TextMesh>();
            tm.font = Font;
            tm.text = text;
            tm.fontSize = 64;
            tm.characterSize = size * 10f / 64f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = c;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = Font.material;
            mr.sortingOrder = order;
            return tm;
        }

        public static Particle SpawnParticle(Transform parent, Sprite s, Vector3 pos, float size, Color c, Vector2 vel, float gravity, float life, float spin = 0f, int order = 60)
        {
            var sr = Shape(s, parent, pos.x, pos.y, size, size, c, order, "particle");
            var p = sr.gameObject.AddComponent<Particle>();
            p.vel = vel;
            p.gravity = gravity;
            p.life = life;
            p.spin = spin;
            return p;
        }
    }

    public class Particle : MonoBehaviour
    {
        public Vector2 vel;
        public float gravity, life, spin, drag;
        public bool fade = true, shrink;
        SpriteRenderer sr;
        Color baseColor;
        Vector3 baseScale;
        float maxLife;

        void Start()
        {
            sr = GetComponent<SpriteRenderer>();
            baseColor = sr.color;
            baseScale = transform.localScale;
            maxLife = Mathf.Max(0.01f, life);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            vel.y -= gravity * dt;
            if (drag > 0) vel *= Mathf.Clamp01(1f - drag * dt);
            transform.localPosition += (Vector3)(vel * dt);
            transform.Rotate(0, 0, spin * dt);
            life -= dt;
            float t = Mathf.Clamp01(life / maxLife);
            if (fade) { var c = baseColor; c.a = baseColor.a * Mathf.Clamp01(t * 2f); sr.color = c; }
            if (shrink) transform.localScale = baseScale * t;
            if (life <= 0) Destroy(gameObject);
        }
    }

    // Sons sinteticos (sem ficheiros de audio).
    public static class Sfx
    {
        static AudioSource src, blipSrc;
        static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        static readonly System.Random rng = new System.Random(7);
        const int SR = 44100;

        public static void Init(GameObject host)
        {
            src = host.AddComponent<AudioSource>();
            src.playOnAwake = false;
            blipSrc = host.AddComponent<AudioSource>();
            blipSrc.playOnAwake = false;
            if (clips.Count > 0) return;
            const float TAU = Mathf.PI * 2f;
            clips["blip"] = Make(0.035f, (t, k) => Sq(t * 520f) * 0.18f * (1 - k));
            clips["pop"] = Make(0.10f, (t, k) => Mathf.Sin(TAU * (300 + 600 * k) * t) * 0.5f * (1 - k));
            clips["boom"] = Make(0.9f, (t, k) => (Noise() * 0.7f + Mathf.Sin(TAU * 55 * t) * 0.6f) * Mathf.Pow(1 - k, 2.5f));
            clips["bonk"] = Make(0.2f, (t, k) => Mathf.Sin(TAU * (190 - 90 * k) * t) * 0.8f * (1 - k));
            clips["ding"] = Make(1.2f, (t, k) => (Mathf.Sin(TAU * 880 * t) + 0.5f * Mathf.Sin(TAU * 1320 * t)) * 0.28f * Mathf.Exp(-4 * k));
            clips["whoosh"] = Make(0.7f, (t, k) => Noise() * 0.35f * Mathf.Sin(Mathf.PI * k));
            clips["zap"] = Make(0.5f, (t, k) => (Noise() * 0.6f + Sq(t * 90f) * 0.3f) * (1 - k));
            clips["fall"] = Make(1.0f, (t, k) => Mathf.Sin(TAU * (900 - 500 * k) * t) * 0.22f * (1 - k * 0.5f));
            clips["whistle"] = Make(1.3f, (t, k) => Mathf.Sin(TAU * (600 + 900 * k) * t) * 0.16f + Noise() * 0.08f * k);
            clips["brrr"] = Make(1.4f, (t, k) => Sq(t * 70f) * 0.15f + Noise() * 0.08f);
            clips["squeal"] = Make(1.5f, (t, k) => Mathf.Sin(TAU * 2400 * t) * 0.15f * (0.6f + 0.4f * Mathf.Sin(t * 30)) * Mathf.Min(1, k * 4) * (1 - k));
            clips["bell"] = Make(1.6f, (t, k) => Sq(t * 1100f) * 0.12f * (Mathf.Sin(t * 70f) > 0 ? 1f : 0.2f) * (1 - k * 0.5f));
            clips["beam"] = Make(1.6f, (t, k) => Mathf.Sin(TAU * (300 + Mathf.Sin(t * 12) * 60) * t) * 0.2f * Mathf.Sin(Mathf.PI * k));
            clips["alarm"] = Make(2.0f, (t, k) => ((int)(t * 8) % 2 == 0 ? Sq(t * 1000f) : 0f) * 0.15f);
            clips["laugh"] = Make(1.2f, (t, k) => Mathf.Sin(TAU * (260 + 40 * Mathf.Sin(t * 40)) * t) * 0.25f * (Mathf.Sin(t * 28f) > 0 ? 1f : 0f) * (1 - k));
            clips["gasp"] = Make(0.6f, (t, k) => Noise() * 0.3f * Mathf.Sin(Mathf.PI * k) * (1 - k));
        }

        static float Sq(float x) => (x - Mathf.Floor(x)) < 0.5f ? 1f : -1f;
        static float Noise() => (float)(rng.NextDouble() * 2.0 - 1.0);

        static AudioClip Make(float dur, Func<float, float, float> f)
        {
            int n = Mathf.Max(1, (int)(dur * SR));
            var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SR, k = i / (float)n;
                float fadeIn = Mathf.Clamp01(i / 120f);
                d[i] = Mathf.Clamp(f(t, k), -1f, 1f) * fadeIn;
            }
            var c = AudioClip.Create("sfx", n, 1, SR, false);
            c.SetData(d, 0);
            return c;
        }

        public static void Play(string name, float vol = 1f)
        {
            if (src == null || !clips.TryGetValue(name, out var c)) return;
            src.PlayOneShot(c, vol);
        }

        public static void Blip(float pitch)
        {
            if (blipSrc == null || !clips.TryGetValue("blip", out var c)) return;
            blipSrc.pitch = pitch;
            blipSrc.PlayOneShot(c, 0.6f);
        }
    }
}
