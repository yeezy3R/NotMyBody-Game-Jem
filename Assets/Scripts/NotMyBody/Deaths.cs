using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static NotMyBody.Art;
using Random = UnityEngine.Random;

namespace NotMyBody
{
    public enum DeathKind { Chalk, Hole, Explode, Melt, Ufo, Piano, Lightning, Pigeon, ExplodeRage, Printer, Rocket, Cake, Firework, Confetti }

    // Animacoes de "reset" (morrer de vergonha), todas em estilo desenho animado.
    public static class Deaths
    {
        static GameManager G => GameManager.I;

        static readonly Color[] Party = { Hex("#ff006e"), Hex("#fb5607"), Hex("#ffbe0b"), Hex("#3a86ff"), Hex("#8338ec"), Hex("#06d6a0") };

        public static IEnumerator Play(DeathKind k, LevelScene s)
        {
            var p = s.player;
            p.animLocked = true;
            p.talking = false;
            p.tremble = 0;
            p.visual.localPosition = Vector3.zero;
            p.visual.localScale = p.BaseScale;
            p.CacheColors();
            bool ghost = true;
            switch (k)
            {
                case DeathKind.Chalk: yield return Dust(s, new[] { Color.white, Hex("#eeeeee"), Hex("#cfd8dc") }, -0.4f, false); break;
                case DeathKind.Hole: yield return Hole(s); break;
                case DeathKind.Explode: yield return Explode(s, Hex("#ff7aa2")); break;
                case DeathKind.Melt: yield return Melt(s); break;
                case DeathKind.Ufo: ghost = false; yield return Ufo(s); break;
                case DeathKind.Piano: yield return Crush(s, BuildPiano(s.T), -1.3f, "Plooonnnk!"); break;
                case DeathKind.Lightning: yield return Lightning(s); break;
                case DeathKind.Pigeon: ghost = false; yield return Pigeon(s); break;
                case DeathKind.ExplodeRage: yield return Steam(s, 1.0f); yield return Explode(s, Hex("#ff2a2a")); break;
                case DeathKind.Printer: ghost = false; yield return Printer(s); break;
                case DeathKind.Rocket: ghost = false; yield return Rocket(s, false); break;
                case DeathKind.Cake: yield return Crush(s, BuildCake(s.T), -1.1f, null); break;
                case DeathKind.Firework: ghost = false; yield return Rocket(s, true); break;
                case DeathKind.Confetti: yield return Dust(s, Party, 3f, true); break;
            }
            if (ghost) yield return Ghost(s, p.transform.position + Vector3.up * 0.6f);
            else yield return new WaitForSeconds(0.6f);
        }

        // ---------- utilitarios ----------
        static IEnumerator Over(float dur, Action<float> f)
        {
            float e = 0;
            while (e < dur)
            {
                e += Time.deltaTime;
                f(Mathf.Clamp01(e / dur));
                yield return null;
            }
            f(1f);
        }

        static Vector3 RandomOnBody(Character p) =>
            p.transform.position + new Vector3(Random.Range(-0.45f, 0.45f), Random.Range(0.05f, 2.45f), 0) * p.scale;

        static void Smoke(LevelScene s, Vector3 at, int n, Color c)
        {
            for (int i = 0; i < n; i++)
            {
                var pt = SpawnParticle(s.T, Circle, at + (Vector3)(Random.insideUnitCircle * 0.5f), Random.Range(0.4f, 0.9f), c,
                    new Vector2(Random.Range(-1f, 1f), Random.Range(0.3f, 1.5f)), -0.3f, Random.Range(1f, 2f), 0, 58);
                pt.drag = 1f;
            }
        }

        static IEnumerator Ghost(LevelScene s, Vector3 from)
        {
            var g = new GameObject("ghost").transform;
            g.SetParent(s.T, false);
            g.position = from;
            var rs = new List<SpriteRenderer>
            {
                Ellipse(g, 0, 0, 0.8f, 1.0f, new Color(1, 1, 1, 0.85f), 80),
                Tri(g, 0, -0.6f, 0.8f, 0.5f, new Color(1, 1, 1, 0.85f), 80, 180f),
                Ellipse(g, -0.15f, 0.1f, 0.12f, 0.18f, Color.black, 81),
                Ellipse(g, 0.15f, 0.1f, 0.12f, 0.18f, Color.black, 81),
                Ellipse(g, 0f, -0.15f, 0.15f, 0.12f, Color.black, 81),
            };
            var baseA = new List<float>();
            foreach (var r in rs) baseA.Add(r.color.a);
            Sfx.Play("ding", 0.5f);
            yield return Over(2.2f, k =>
            {
                g.position = from + new Vector3(Mathf.Sin(k * 9f) * 0.25f, k * 2.8f, 0);
                for (int i = 0; i < rs.Count; i++) { var c = rs[i].color; c.a = baseA[i] * (1f - k); rs[i].color = c; }
            });
            UnityEngine.Object.Destroy(g.gameObject);
        }

        static IEnumerator Swell(Character p, float dur, Color tint, float amount)
        {
            yield return Over(dur, k =>
            {
                p.LerpTint(tint, k * 0.8f, 1f);
                p.visual.localScale = p.BaseScale * (1f + k * amount);
                p.visual.localPosition = (Vector3)(Random.insideUnitCircle * 0.12f * k);
            });
        }

        // ---------- mortes ----------
        static IEnumerator Dust(LevelScene s, Color[] cols, float gravity, bool burst)
        {
            var p = s.player;
            if (burst) { Sfx.Play("whistle", 0.6f); yield return Swell(p, 0.7f, Hex("#ffd6e0"), 0.3f); Sfx.Play("pop"); G.Flash(0.4f); }
            else Sfx.Play("whoosh");
            float dur = burst ? 0.3f : 1.6f;
            float e = 0;
            while (e < dur)
            {
                e += Time.deltaTime;
                float k = Mathf.Clamp01(e / dur);
                p.LerpTint(Color.white, burst ? 0f : k * 0.6f, 1f - k);
                int n = burst ? 18 : 4;
                for (int i = 0; i < n; i++)
                {
                    Vector2 vel = burst
                        ? Random.insideUnitCircle.normalized * Random.Range(2f, 7f) + Vector2.up * 2f
                        : new Vector2(Random.Range(-0.6f, 0.6f), Random.Range(0.2f, 1.4f));
                    SpawnParticle(s.T, Random.value < 0.5f ? Square : Circle, RandomOnBody(p), Random.Range(0.06f, 0.16f),
                        cols[Random.Range(0, cols.Length)], vel, gravity, Random.Range(1.2f, 2.4f), Random.Range(-360f, 360f));
                }
                yield return null;
            }
            p.Hide();
            yield return new WaitForSeconds(1.2f);
        }

        static IEnumerator Hole(LevelScene s)
        {
            var p = s.player;
            float hx = p.transform.position.x, hy = p.transform.position.y;
            var hole = Ellipse(s.T, hx, hy, 0.01f, 0.01f, Hex("#0b0b0b"), 5, "hole");
            Sfx.Play("whoosh");
            yield return Over(0.45f, k => hole.transform.localScale = new Vector3(2.4f * k, 0.6f * k, 1));

            // mascara: so mostra o jogador acima da linha do chao
            var mgo = new GameObject("mask");
            mgo.transform.SetParent(s.T, false);
            mgo.transform.localPosition = new Vector3(hx, hy + 10f, 0);
            mgo.transform.localScale = new Vector3(40f, 20f, 1f);
            var m = mgo.AddComponent<SpriteMask>();
            m.sprite = Square;
            foreach (var r in p.parts) r.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;

            p.Arms(160f, -160f);
            Sfx.Play("fall");
            float v = 0;
            var start = p.visual.localPosition;
            float drop = 0;
            while (drop < 3.2f)
            {
                v += 14f * Time.deltaTime;
                drop += v * Time.deltaTime;
                p.visual.localPosition = start + Vector3.down * drop / Mathf.Max(0.01f, p.scale);
                yield return null;
            }
            p.Hide();
            yield return new WaitForSeconds(0.3f);
            yield return Over(0.4f, k => hole.transform.localScale = new Vector3(2.4f * (1 - k), 0.6f * (1 - k), 1));
            Sfx.Play("bonk", 0.4f);
            UnityEngine.Object.Destroy(mgo);
        }

        static IEnumerator Explode(LevelScene s, Color tint)
        {
            var p = s.player;
            Sfx.Play("whistle");
            yield return Swell(p, 1.2f, tint, 0.45f);
            var c = p.Center;
            p.Hide();
            Sfx.Play("boom");
            G.Shake(0.6f, 0.6f);
            G.Flash(0.9f);
            for (int i = 0; i < 70; i++)
            {
                var vel = Random.insideUnitCircle.normalized * Random.Range(3f, 10f);
                SpawnParticle(s.T, Random.value < 0.5f ? Square : Circle, c, Random.Range(0.1f, 0.3f), p.RandomPartColor(),
                    vel, 9f, Random.Range(1.5f, 2.5f), Random.Range(-500f, 500f));
            }
            Smoke(s, c, 14, new Color(0.4f, 0.4f, 0.4f, 0.6f));
            yield return new WaitForSeconds(1.6f);
        }

        static IEnumerator Melt(LevelScene s)
        {
            var p = s.player;
            var sweat = Hex("#8ecae6");
            Sfx.Play("whistle", 0.4f);
            var puddle = Ellipse(s.T, p.transform.position.x, p.transform.position.y, 0.1f, 0.05f, A(Hex("#7fb3d5"), 0.85f), 9, "puddle");
            yield return Over(2.0f, k =>
            {
                p.LerpTint(sweat, k * 0.6f, 1f);
                p.visual.localScale = new Vector3(p.BaseScale.x * (1f + k * 1.2f), p.BaseScale.y * Mathf.Max(0.05f, 1f - k), 1f);
                puddle.transform.localScale = new Vector3(0.3f + k * 2.6f, 0.08f + k * 0.25f, 1f);
                if (Random.value < 0.4f)
                    SpawnParticle(s.T, Circle, p.HeadPos * (1 - k) + p.transform.position * k, 0.1f, sweat,
                        new Vector2(Random.Range(-1.5f, 1.5f), 1.5f), 6f, 0.8f, 0, 30);
            });
            p.Hide();
            Sfx.Play("pop", 0.5f);
            yield return Over(1.4f, k =>
            {
                puddle.color = A(Hex("#7fb3d5"), 0.85f * (1 - k));
                if (Random.value < 0.5f)
                    SpawnParticle(s.T, Circle, puddle.transform.position + new Vector3(Random.Range(-1.2f, 1.2f), 0, 0), 0.3f,
                        new Color(1, 1, 1, 0.5f), new Vector2(0, 1.2f), -0.2f, 1.2f, 0, 31);
            });
        }

        static IEnumerator Ufo(LevelScene s)
        {
            var p = s.player;
            float px = p.transform.position.x;
            var u = new GameObject("ufo").transform;
            u.SetParent(s.T, false);
            u.position = new Vector3(px, 7.5f, 0);
            Ellipse(u, 0, 0.3f, 1.3f, 1.0f, A(Hex("#bde0fe"), 0.8f), 61);
            Ellipse(u, 0, 0, 3.2f, 0.8f, Hex("#9aa5b1"), 62);
            Ellipse(u, 0, -0.12f, 2.6f, 0.4f, Hex("#6c7a89"), 63);
            var lights = new List<SpriteRenderer>();
            for (int i = 0; i < 5; i++) lights.Add(Ellipse(u, -1.0f + i * 0.5f, -0.05f, 0.18f, 0.18f, Party[i], 64));
            Sfx.Play("beam");
            yield return Over(1.0f, k => u.position = new Vector3(px, Mathf.Lerp(7.5f, 3.4f, 1 - (1 - k) * (1 - k)), 0));

            float floor = p.transform.position.y;
            var beam = Tri(s.T, px, (3.4f + floor) / 2f, 2.6f, 3.4f - floor, A(Hex("#fff3b0"), 0.4f), 59);
            p.Arms(160f, -160f);
            var start = p.transform.position;
            yield return Over(1.6f, k =>
            {
                p.transform.position = Vector3.Lerp(start, new Vector3(px, 3.0f, 0), k * k);
                p.visual.localRotation = Quaternion.Euler(0, 0, k * 540f);
                p.visual.localScale = p.BaseScale * (1f - k * 0.85f);
                for (int i = 0; i < lights.Count; i++) lights[i].color = Party[(i + (int)(k * 20)) % Party.Length];
            });
            p.Hide();
            UnityEngine.Object.Destroy(beam.gameObject);
            Sfx.Play("whoosh");
            var up = u.position;
            yield return Over(0.8f, k => u.position = up + new Vector3(k * k * 16f, k * k * 6f, 0));
        }

        static Transform BuildPiano(Transform parent)
        {
            var t = new GameObject("piano").transform;
            t.SetParent(parent, false);
            Box(t, 0, 0, 3f, 1.4f, Hex("#151515"), 62);
            Box(t, 0, 0.8f, 3.1f, 0.2f, Hex("#2a2a2a"), 63);
            Box(t, 0, -0.35f, 2.8f, 0.35f, Color.white, 63);
            for (int i = 0; i < 9; i++) Box(t, -1.2f + i * 0.3f, -0.27f, 0.12f, 0.2f, Color.black, 64);
            Box(t, -1.3f, -1.0f, 0.15f, 0.6f, Hex("#151515"), 62);
            Box(t, 1.3f, -1.0f, 0.15f, 0.6f, Hex("#151515"), 62);
            Label(t, "PIANO", 0, 0.35f, 0.25f, Hex("#c9a227"), 64);
            return t;
        }

        static Transform BuildCake(Transform parent)
        {
            var t = new GameObject("cake").transform;
            t.SetParent(parent, false);
            Box(t, 0, -0.6f, 3.4f, 1.0f, Color.white, 62);
            Box(t, 0, 0.3f, 2.5f, 0.8f, Hex("#fff0f3"), 62);
            Box(t, 0, 1.0f, 1.6f, 0.6f, Hex("#ffe5ec"), 62);
            for (int i = 0; i < 7; i++) Ellipse(t, -1.5f + i * 0.5f, -0.1f, 0.3f, 0.2f, Hex("#ffafcc"), 63);
            for (int i = 0; i < 5; i++) Ellipse(t, -1.0f + i * 0.5f, 0.7f, 0.25f, 0.18f, Hex("#ffafcc"), 63);
            Box(t, -0.2f, 1.55f, 0.2f, 0.5f, Hex("#111111"), 63);
            Box(t, 0.2f, 1.55f, 0.25f, 0.5f, Color.white, 63);
            Ellipse(t, -0.2f, 1.9f, 0.2f, 0.2f, Hex("#e0ac69"), 64);
            Ellipse(t, 0.2f, 1.9f, 0.2f, 0.2f, Hex("#ffdbac"), 64);
            return t;
        }

        static IEnumerator Crush(LevelScene s, Transform obj, float bottomOff, string sound)
        {
            var p = s.player;
            float px = p.transform.position.x, fy = p.transform.position.y;
            obj.position = new Vector3(px, 9f, 0);
            var shadow = Ellipse(s.T, px, fy, 0.1f, 0.05f, new Color(0, 0, 0, 0.35f), 9);
            p.Arms(160f, -160f);
            Sfx.Play("fall");
            float v = 0, h = 2.45f * p.scale, rest = fy + 0.22f;
            while (true)
            {
                v += 22f * Time.deltaTime;
                var pos = obj.position;
                pos.y -= v * Time.deltaTime;
                float bottom = pos.y + bottomOff;
                if (bottom <= rest) { pos.y = rest - bottomOff; obj.position = pos; break; }
                obj.position = pos;
                float k = Mathf.InverseLerp(9f + bottomOff, fy + h, bottom);
                shadow.transform.localScale = new Vector3(Mathf.Lerp(0.3f, 3f, k), Mathf.Lerp(0.1f, 0.4f, k), 1);
                if (bottom < fy + h)
                {
                    float sy = Mathf.Max(0.09f, (bottom - fy) / h);
                    p.visual.localScale = new Vector3(p.BaseScale.x * (1f + (1f - sy) * 0.8f), p.BaseScale.y * sy, 1f);
                }
                yield return null;
            }
            p.visual.localScale = new Vector3(p.BaseScale.x * 1.7f, p.BaseScale.y * 0.09f, 1f);
            Sfx.Play("boom");
            G.Shake(0.7f, 0.5f);
            Smoke(s, new Vector3(px - 1.6f, fy + 0.2f, 0), 6, new Color(0.9f, 0.9f, 0.9f, 0.6f));
            Smoke(s, new Vector3(px + 1.6f, fy + 0.2f, 0), 6, new Color(0.9f, 0.9f, 0.9f, 0.6f));
            yield return Over(0.5f, k =>
            {
                float w = Mathf.Sin(k * Mathf.PI * 3f) * 0.07f * (1f - k);
                obj.localScale = new Vector3(1f + w, 1f - w, 1f);
            });
            UnityEngine.Object.Destroy(shadow.gameObject);
            yield return new WaitForSeconds(0.6f);
        }

        static IEnumerator Lightning(LevelScene s)
        {
            var p = s.player;
            var dark = Box(s.T, 0, 0, 40, 20, new Color(0, 0, 0.05f, 0), 55, "dark");
            Sfx.Play("gasp", 0.5f);
            yield return Over(0.6f, k => dark.color = new Color(0, 0, 0.05f, 0.6f * k));
            yield return new WaitForSeconds(0.3f);

            var bolt = new GameObject("bolt").transform;
            bolt.SetParent(s.T, false);
            var pts = new List<Vector3>();
            var target = p.HeadPos + Vector3.up * 0.4f;
            int segs = 7;
            for (int i = 0; i <= segs; i++)
            {
                float k = i / (float)segs;
                var pt = Vector3.Lerp(new Vector3(target.x + 1.5f, 6.5f, 0), target, k);
                if (i > 0 && i < segs) pt.x += Random.Range(-0.7f, 0.7f);
                pts.Add(pt);
            }
            for (int i = 0; i < segs; i++)
            {
                var a = pts[i]; var b = pts[i + 1];
                var mid = (a + b) / 2f; float len = Vector3.Distance(a, b);
                float ang = Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg - 90f;
                var glow = Box(bolt, mid.x, mid.y, 0.45f, len + 0.1f, A(Hex("#fff3b0"), 0.35f), 70);
                glow.transform.localRotation = Quaternion.Euler(0, 0, ang);
                var core = Box(bolt, mid.x, mid.y, 0.14f, len + 0.05f, Hex("#fffbe6"), 71);
                core.transform.localRotation = Quaternion.Euler(0, 0, ang);
            }
            Sfx.Play("zap");
            Sfx.Play("boom", 0.7f);
            G.Flash(1f);
            G.Shake(0.5f, 0.5f);
            p.LerpTint(Hex("#1a1a1a"), 0.92f, 1f);
            p.Arms(170f, -170f);
            for (int i = 0; i < 4; i++)
            {
                bolt.gameObject.SetActive(i % 2 == 0);
                yield return new WaitForSeconds(0.07f);
            }
            UnityEngine.Object.Destroy(bolt.gameObject);
            Smoke(s, p.HeadPos, 8, new Color(0.2f, 0.2f, 0.2f, 0.6f));
            yield return new WaitForSeconds(0.8f);
            yield return Dust(s, new[] { Hex("#111111"), Hex("#333333"), Hex("#555555") }, 4f, false);
            yield return Over(0.6f, k => dark.color = new Color(0, 0, 0.05f, 0.6f * (1 - k)));
            UnityEngine.Object.Destroy(dark.gameObject);
        }

        static IEnumerator Pigeon(LevelScene s)
        {
            var p = s.player;
            var b = new GameObject("pigeon").transform;
            b.SetParent(s.T, false);
            b.localScale = Vector3.one * 1.4f;
            var gray = Hex("#8a8f99");
            Ellipse(b, 0, 0, 2.6f, 1.6f, gray, 62);
            Ellipse(b, 0.3f, -0.25f, 1.6f, 0.9f, Hex("#b8bcc4"), 63);
            Ellipse(b, 1.1f, 0.15f, 0.8f, 0.7f, Hex("#3f8f6f"), 63);
            Ellipse(b, 1.35f, 0.65f, 0.9f, 0.9f, Hex("#6f7480"), 64);
            Ellipse(b, 1.55f, 0.8f, 0.22f, 0.22f, Hex("#ff9f1c"), 65);
            Ellipse(b, 1.58f, 0.8f, 0.1f, 0.1f, Color.black, 66);
            Tri(b, 1.95f, 0.6f, 0.35f, 0.45f, Hex("#e0a060"), 65, -90f);
            Tri(b, -1.5f, 0.1f, 0.8f, 0.9f, Hex("#5d626b"), 61, 90f);
            var wing = Ellipse(b, -0.2f, 0.4f, 1.8f, 0.9f, Hex("#6f7480"), 66);
            Box(b, 0.1f, -0.95f, 0.08f, 0.4f, Hex("#ff9f1c"), 61);
            Box(b, 0.4f, -0.95f, 0.08f, 0.4f, Hex("#ff9f1c"), 61);

            var grab = p.HeadPos + new Vector3(-0.2f, 1.5f, 0);
            var from = new Vector3(-13f, 4.5f, 0);
            Sfx.Play("whoosh");
            float flap = 0;
            yield return Over(1.4f, k =>
            {
                flap += Time.deltaTime * 18f;
                wing.transform.localScale = new Vector3(1.8f, 0.9f * Mathf.Sin(flap), 1f);
                b.position = Vector3.Lerp(from, grab, k) + Vector3.up * Mathf.Sin(k * Mathf.PI * 3f) * 0.4f;
            });
            Sfx.Play("pop");
            p.Arms(170f, -170f);
            p.transform.SetParent(b, true);
            var start = b.position;
            var to = new Vector3(14f, 8f, 0);
            yield return Over(1.8f, k =>
            {
                flap += Time.deltaTime * 22f;
                wing.transform.localScale = new Vector3(1.8f, 0.9f * Mathf.Sin(flap), 1f);
                b.position = Vector3.Lerp(start, to, k * k);
                p.visual.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(k * 20f) * 15f);
            });
            p.Hide();
        }

        static IEnumerator Steam(LevelScene s, float dur)
        {
            var p = s.player;
            Sfx.Play("whistle");
            p.Arms(40f, -40f);
            yield return Over(dur, k =>
            {
                p.LerpTint(Hex("#ff2a2a"), k * 0.7f, 1f);
                p.visual.localPosition = (Vector3)(Random.insideUnitCircle * 0.08f * k);
                if (Random.value < 0.5f)
                {
                    var side = Random.value < 0.5f ? -0.45f : 0.45f;
                    SpawnParticle(s.T, Circle, p.HeadPos + new Vector3(side, 0, 0), Random.Range(0.2f, 0.4f), new Color(1, 1, 1, 0.7f),
                        new Vector2(side * 4f, Random.Range(1.5f, 3f)), -0.5f, 1f, 0, 58);
                }
            });
        }

        static IEnumerator Printer(LevelScene s)
        {
            var p = s.player;
            var pr = s.props["printer"];
            var slot = pr.position + new Vector3(-1.0f, 0.55f, 0);
            var start = p.transform.position;
            Sfx.Play("brrr");
            yield return Over(1.4f, k =>
            {
                p.transform.position = Vector3.Lerp(start, slot - Vector3.up * 0.6f, k);
                p.visual.localRotation = Quaternion.Euler(0, 0, -90f * k);
                p.visual.localScale = new Vector3(p.BaseScale.x * (1f - k * 0.95f), p.BaseScale.y * (1f - k * 0.5f), 1f);
                pr.localScale = new Vector3(1f + Mathf.Sin(k * 40f) * 0.03f, 1f - Mathf.Sin(k * 40f) * 0.03f, 1f);
            });
            p.Hide();
            pr.localScale = Vector3.one;
            s.labels["display"].text = "NHAM NHAM";
            Sfx.Play("brrr");
            for (int i = 0; i < 14; i++)
            {
                var pt = SpawnParticle(s.T, Square, pr.position + new Vector3(1.3f, 0.25f, 0), 0.5f, Color.white,
                    new Vector2(Random.Range(1.5f, 5f), Random.Range(1f, 5f)), 6f, 2.5f, Random.Range(-300f, 300f), 26);
                pt.transform.localScale = new Vector3(0.4f, 0.55f, 1);
                yield return new WaitForSeconds(0.05f);
            }
            // a ultima folha es tu
            var sheet = new GameObject("you_sheet").transform;
            sheet.SetParent(s.T, false);
            sheet.position = pr.position + new Vector3(1.3f, 0.25f, 0);
            Box(sheet, 0, 0, 0.6f, 0.8f, Color.white, 27);
            Ellipse(sheet, 0, 0.12f, 0.35f, 0.35f, Hex("#f1c27d"), 28);
            Ellipse(sheet, -0.06f, 0.14f, 0.05f, 0.07f, Color.black, 29);
            Ellipse(sheet, 0.06f, 0.14f, 0.05f, 0.07f, Color.black, 29);
            Box(sheet, 0, -0.2f, 0.4f, 0.04f, Hex("#999999"), 28);
            Box(sheet, 0, -0.28f, 0.3f, 0.04f, Hex("#999999"), 28);
            var from = sheet.position;
            yield return Over(1.0f, k =>
            {
                sheet.position = from + new Vector3(k * 2.0f, Mathf.Sin(k * Mathf.PI) * 0.8f - k * (from.y - Scenes.FloorY - 0.05f), 0);
                sheet.localRotation = Quaternion.Euler(0, 0, -90f * k);
            });
            s.labels["display"].text = "OBRIGADA :)";
            Sfx.Play("ding", 0.6f);
            yield return new WaitForSeconds(1.0f);
        }

        static IEnumerator Rocket(LevelScene s, bool firework)
        {
            var p = s.player;
            yield return Steam(s, firework ? 0.8f : 1.4f);
            p.Arms(170f, -170f);
            Sfx.Play("whoosh");
            float v = 0, topY = firework ? 3.0f : 9f;
            while (p.transform.position.y < topY)
            {
                v += 14f * Time.deltaTime;
                p.transform.position += Vector3.up * v * Time.deltaTime;
                var col = firework ? Party[Random.Range(0, Party.Length)] : (Random.value < 0.5f ? Hex("#ffb703") : Hex("#fb5607"));
                SpawnParticle(s.T, Circle, p.transform.position + new Vector3(Random.Range(-0.2f, 0.2f), 0, 0), Random.Range(0.15f, 0.35f),
                    col, new Vector2(Random.Range(-0.8f, 0.8f), -2f), 0f, 0.6f, 0, 9);
                if (!firework && Random.value < 0.3f)
                    SpawnParticle(s.T, Circle, p.transform.position, 0.5f, new Color(0.7f, 0.7f, 0.7f, 0.5f),
                        new Vector2(Random.Range(-0.5f, 0.5f), -0.5f), 0f, 1.2f, 0, 8);
                yield return null;
            }
            if (firework)
            {
                var c = p.Center;
                p.Hide();
                Sfx.Play("boom");
                G.Flash(0.6f);
                G.Shake(0.3f, 0.4f);
                for (int i = 0; i < 90; i++)
                {
                    float a = i / 90f * Mathf.PI * 2f;
                    var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    SpawnParticle(s.T, Circle, c, Random.Range(0.1f, 0.2f), Party[i % Party.Length],
                        dir * Random.Range(3f, 6f), 1.2f, Random.Range(1.6f, 2.4f), 0, 70).drag = 1.2f;
                }
                yield return new WaitForSeconds(0.25f);
                Sfx.Play("pop"); yield return new WaitForSeconds(0.15f);
                Sfx.Play("pop"); yield return new WaitForSeconds(0.15f);
                Sfx.Play("pop");
                yield return new WaitForSeconds(1.4f);
            }
            else
            {
                p.Hide();
                yield return new WaitForSeconds(0.6f);
                // estrelinha onde desapareceu
                var star = SpawnParticle(s.T, Circle, new Vector3(p.transform.position.x, 4.6f, 0), 0.3f, Hex("#fff3b0"), Vector2.zero, 0, 1.2f, 0, 70);
                star.shrink = true;
                Sfx.Play("ding", 0.7f);
                yield return new WaitForSeconds(1.0f);
            }
        }
    }
}
