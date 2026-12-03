using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NotMyBody
{
    public enum HairStyle { Short, Bun, Long, Bald, Spiky }

    public class Look
    {
        public Color skin = Art.Hex("#f1c27d");
        public Color shirt = Art.Hex("#2a9d8f");
        public Color pants = Art.Hex("#264653");
        public Color hair = Art.Hex("#3d2b1f");
        public Color shoes = Art.Hex("#222222");
        public Color accent = Art.Hex("#c1121f");
        public HairStyle hairStyle = HairStyle.Short;
        public bool tie, glasses, dress, veil, headset;
    }

    // Boneco 2D feito de formas. Raiz = pes.
    public class Character : MonoBehaviour
    {
        public string displayName;
        public Transform visual, armL, armR;
        public SpriteRenderer head, mouth, blushL, blushR;
        public readonly List<SpriteRenderer> parts = new List<SpriteRenderer>();
        public bool talking, animLocked, facingLeft;
        public float blush, tremble, scale = 1f;

        Color skin;
        float t, offset, walkPhase, bobY;
        List<Color> cached;

        public Vector3 BaseScale => new Vector3(facingLeft ? -scale : scale, scale, 1f);
        public Vector3 Center => transform.position + Vector3.up * 1.3f * scale;
        public Vector3 HeadPos => transform.position + Vector3.up * 1.95f * scale;

        public static Character Create(Transform parent, string displayName, float x, float y, Look look, bool faceLeft, float scale = 1f, int order = 10)
        {
            var go = new GameObject(displayName);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(x, y, 0);
            var ch = go.AddComponent<Character>();
            ch.displayName = displayName;
            ch.facingLeft = faceLeft;
            ch.scale = scale;
            ch.offset = Random.value * 10f;
            ch.visual = new GameObject("Visual").transform;
            ch.visual.SetParent(go.transform, false);
            ch.visual.localScale = ch.BaseScale;
            ch.Build(look, order);
            return ch;
        }

        SpriteRenderer Add(Sprite s, Transform p, float x, float y, float w, float h, Color c, int o)
        {
            var sr = Art.Shape(s, p, x, y, w, h, c, o, "part");
            parts.Add(sr);
            return sr;
        }

        void Build(Look L, int o)
        {
            var sq = Art.Square; var ci = Art.Circle; var tr = Art.Triangle;
            skin = L.skin;
            var dark = new Color(0.12f, 0.12f, 0.14f);

            // pernas
            if (L.dress)
            {
                Add(sq, visual, -0.15f, 0.35f, 0.14f, 0.7f, L.skin, o);
                Add(sq, visual, 0.15f, 0.35f, 0.14f, 0.7f, L.skin, o);
                Add(tr, visual, 0f, 0.85f, 1.25f, 1.15f, L.shirt, o + 1);
            }
            else
            {
                Add(sq, visual, -0.17f, 0.38f, 0.24f, 0.72f, L.pants, o);
                Add(sq, visual, 0.17f, 0.38f, 0.24f, 0.72f, L.pants, o);
            }
            Add(sq, visual, -0.19f, 0.05f, 0.32f, 0.12f, L.shoes, o + 1);
            Add(sq, visual, 0.21f, 0.05f, 0.32f, 0.12f, L.shoes, o + 1);

            // tronco
            Add(sq, visual, 0f, 1.1f, 0.82f, 0.85f, L.shirt, o + 1);
            if (L.tie)
            {
                Add(sq, visual, 0.06f, 1.18f, 0.12f, 0.55f, L.accent, o + 2);
                Add(sq, visual, 0.06f, 1.47f, 0.2f, 0.1f, L.accent, o + 2);
            }

            // bracos (pivot no ombro)
            armL = new GameObject("ArmL").transform;
            armL.SetParent(visual, false);
            armL.localPosition = new Vector3(-0.48f, 1.45f, 0);
            Add(sq, armL, 0f, -0.33f, 0.17f, 0.7f, L.shirt, o);
            Add(ci, armL, 0f, -0.7f, 0.2f, 0.2f, L.skin, o);

            armR = new GameObject("ArmR").transform;
            armR.SetParent(visual, false);
            armR.localPosition = new Vector3(0.48f, 1.45f, 0);
            Add(sq, armR, 0f, -0.33f, 0.17f, 0.7f, L.shirt, o + 3);
            Add(ci, armR, 0f, -0.7f, 0.2f, 0.2f, L.skin, o + 3);

            // cabelo atras / veu
            if (L.veil) Add(tr, visual, -0.2f, 1.45f, 1.3f, 1.8f, new Color(1, 1, 1, 0.8f), o);
            if (L.hairStyle == HairStyle.Long) Add(sq, visual, -0.05f, 1.72f, 0.98f, 0.95f, L.hair, o);

            // cabeca
            head = Add(ci, visual, 0f, 1.95f, 0.9f, 0.95f, L.skin, o + 2);
            switch (L.hairStyle)
            {
                case HairStyle.Short:
                case HairStyle.Long:
                    Add(ci, visual, -0.03f, 2.22f, 0.92f, 0.55f, L.hair, o + 3);
                    break;
                case HairStyle.Bun:
                    Add(ci, visual, -0.03f, 2.22f, 0.92f, 0.55f, L.hair, o + 3);
                    Add(ci, visual, -0.28f, 2.5f, 0.42f, 0.42f, L.hair, o + 3);
                    break;
                case HairStyle.Spiky:
                    Add(ci, visual, -0.03f, 2.2f, 0.92f, 0.5f, L.hair, o + 3);
                    Add(tr, visual, -0.28f, 2.48f, 0.3f, 0.35f, L.hair, o + 3);
                    Add(tr, visual, 0.0f, 2.55f, 0.3f, 0.4f, L.hair, o + 3);
                    Add(tr, visual, 0.26f, 2.48f, 0.3f, 0.35f, L.hair, o + 3);
                    break;
            }

            // cara
            Add(ci, visual, 0.08f, 1.98f, 0.11f, 0.15f, dark, o + 4);
            Add(ci, visual, 0.3f, 1.98f, 0.11f, 0.15f, dark, o + 4);
            if (L.glasses)
            {
                Add(ci, visual, 0.08f, 1.98f, 0.26f, 0.26f, new Color(1, 1, 1, 0.35f), o + 5);
                Add(ci, visual, 0.32f, 1.98f, 0.26f, 0.26f, new Color(1, 1, 1, 0.35f), o + 5);
                Add(sq, visual, 0.2f, 2.0f, 0.1f, 0.03f, dark, o + 5);
            }
            blushL = Add(ci, visual, 0.0f, 1.8f, 0.2f, 0.12f, new Color(1, 0.35f, 0.45f, 0), o + 5);
            blushR = Add(ci, visual, 0.38f, 1.8f, 0.2f, 0.12f, new Color(1, 0.35f, 0.45f, 0), o + 5);
            mouth = Add(sq, visual, 0.22f, 1.7f, 0.2f, 0.05f, Art.Hex("#6b1d1d"), o + 5);
            if (L.headset)
            {
                Add(sq, visual, -0.32f, 1.98f, 0.12f, 0.3f, dark, o + 5);
                Add(sq, visual, -0.05f, 1.76f, 0.5f, 0.04f, dark, o + 5);
            }
        }

        void Update()
        {
            if (animLocked) return;
            t += Time.deltaTime;
            float breathe = 1f + Mathf.Sin(t * 2.3f + offset) * 0.012f;
            visual.localScale = new Vector3(BaseScale.x, scale * breathe, 1f);
            Vector3 shake = tremble > 0 ? (Vector3)(Random.insideUnitCircle * 0.045f * tremble) : Vector3.zero;
            visual.localPosition = new Vector3(0, bobY, 0) + shake;
            float h = talking ? 0.05f + Mathf.Abs(Mathf.Sin(t * 17f)) * 0.14f : 0.05f;
            mouth.transform.localScale = new Vector3(0.2f, h, 1f);
            var pink = new Color(1f, 0.35f, 0.45f, Mathf.Clamp01(blush) * 0.9f);
            blushL.color = pink;
            blushR.color = pink;
            head.color = Color.Lerp(skin, new Color(0.95f, 0.3f, 0.3f), Mathf.Clamp01(blush) * 0.45f);
        }

        public void Face(bool left) { facingLeft = left; }

        public void Hide() { visual.gameObject.SetActive(false); }

        public IEnumerator WalkTo(float x, float speed = 3f)
        {
            var p0 = transform.localPosition;
            if (Mathf.Abs(p0.x - x) > 0.01f) Face(x < p0.x);
            while (Mathf.Abs(transform.localPosition.x - x) > 0.01f)
            {
                var p = transform.localPosition;
                p.x = Mathf.MoveTowards(p.x, x, speed * Time.deltaTime);
                transform.localPosition = p;
                walkPhase += Time.deltaTime * speed * 3.5f;
                bobY = Mathf.Abs(Mathf.Sin(walkPhase)) * 0.12f;
                float sw = Mathf.Sin(walkPhase) * 25f;
                armL.localRotation = Quaternion.Euler(0, 0, sw);
                armR.localRotation = Quaternion.Euler(0, 0, -sw);
                yield return null;
            }
            bobY = 0;
            armL.localRotation = Quaternion.identity;
            armR.localRotation = Quaternion.identity;
        }

        public IEnumerator Wave(float dur, bool both)
        {
            float e = 0;
            while (e < dur)
            {
                e += Time.deltaTime;
                float a = 150f + Mathf.Sin(e * 14f) * 25f;
                armR.localRotation = Quaternion.Euler(0, 0, a);
                if (both) armL.localRotation = Quaternion.Euler(0, 0, -a);
                yield return null;
            }
            armR.localRotation = Quaternion.identity;
            armL.localRotation = Quaternion.identity;
        }

        public void Arms(float right, float left)
        {
            armR.localRotation = Quaternion.Euler(0, 0, right);
            armL.localRotation = Quaternion.Euler(0, 0, left);
        }

        public IEnumerator Hop(float height = 0.4f, float dur = 0.3f)
        {
            float e = 0;
            while (e < dur)
            {
                e += Time.deltaTime;
                bobY = Mathf.Sin(Mathf.Clamp01(e / dur) * Mathf.PI) * height;
                yield return null;
            }
            bobY = 0;
        }

        // Cores para animacoes de morte
        public void CacheColors()
        {
            cached = new List<Color>(parts.Count);
            foreach (var p in parts) cached.Add(p.color);
        }

        public void LerpTint(Color target, float k, float alpha)
        {
            if (cached == null) CacheColors();
            for (int i = 0; i < parts.Count; i++)
            {
                var c = Color.Lerp(cached[i], target, k);
                c.a = cached[i].a * alpha;
                parts[i].color = c;
            }
        }

        public Color RandomPartColor()
        {
            if (cached == null) CacheColors();
            for (int tries = 0; tries < 8; tries++)
            {
                var c = cached[Random.Range(0, cached.Count)];
                if (c.a > 0.5f) return c;
            }
            return skin;
        }
    }
}
