using System.Collections.Generic;
using UnityEngine;
using static NotMyBody.Art;

namespace NotMyBody
{
    public class LevelScene
    {
        public GameObject root;
        public Color bg = Color.black;
        public readonly Dictionary<string, Character> chars = new Dictionary<string, Character>();
        public readonly Dictionary<string, Transform> props = new Dictionary<string, Transform>();
        public readonly Dictionary<string, TextMesh> labels = new Dictionary<string, TextMesh>();
        public readonly Dictionary<string, string> names = new Dictionary<string, string>();

        public Transform T => root.transform;
        public Character player => Get("tu");

        public Character Get(string key) => key != null && chars.TryGetValue(key, out var c) ? c : null;

        public string NameOf(string key)
        {
            if (key == null) return null;
            var c = Get(key);
            if (c != null) return c.displayName;
            return names.TryGetValue(key, out var n) ? n : key;
        }

        public Character Add(string key, string display, float x, Look look, bool faceLeft, float scale = 1f, int order = 10)
        {
            var c = Character.Create(T, display, x, Scenes.FloorY, look, faceLeft, scale, order);
            chars[key] = c;
            return c;
        }
    }

    public static class Looks
    {
        public static Look Player => new Look();
        public static Look Teacher => new Look { skin = Hex("#e0ac69"), shirt = Hex("#9b5de5"), pants = Hex("#444455"), hair = Hex("#8a8a8a"), hairStyle = HairStyle.Bun, glasses = true };
        public static Look Ana => new Look { skin = Hex("#ffdbac"), shirt = Hex("#f4a261"), pants = Hex("#3a5a80"), hair = Hex("#e9c46a"), hairStyle = HairStyle.Long };
        public static Look Rui => new Look { skin = Hex("#8d5524"), shirt = Hex("#e63946"), pants = Hex("#333333"), hair = Hex("#111111"), hairStyle = HairStyle.Spiky };
        public static Look Interviewer => new Look { shirt = Hex("#ffffff"), pants = Hex("#2b2d42"), hair = Hex("#555555"), tie = true, glasses = true };
        public static Look Stranger => new Look { skin = Hex("#c68642"), shirt = Hex("#8ecae6"), pants = Hex("#023047"), hair = Hex("#222222"), hairStyle = HairStyle.Long };
        public static Look Waver => new Look { skin = Hex("#ffdbac"), shirt = Hex("#ffb703"), pants = Hex("#6d597a"), hair = Hex("#b5651d"), hairStyle = HairStyle.Bun };
        public static Look Cafe1 => new Look { skin = Hex("#e0ac69"), shirt = Hex("#6a994e"), hair = Hex("#333333") };
        public static Look Cafe2 => new Look { shirt = Hex("#bc6c25"), hairStyle = HairStyle.Bald };
        public static Look Boss => new Look { skin = Hex("#ffdbac"), shirt = Hex("#1d3557"), pants = Hex("#1d3557"), hair = Hex("#888888"), tie = true, accent = Hex("#e63946") };
        public static Look Coworker => new Look { skin = Hex("#8d5524"), shirt = Hex("#a8dadc"), hair = Hex("#2b2b2b"), hairStyle = HairStyle.Long, headset = true };
        public static Look Groom => new Look { skin = Hex("#e0ac69"), shirt = Hex("#151515"), pants = Hex("#151515"), hair = Hex("#222222"), tie = true, accent = Hex("#f5f5f5") };
        public static Look Bride => new Look { shirt = Hex("#fdfdfd"), hair = Hex("#d4a373"), hairStyle = HairStyle.Bun, dress = true, veil = true, skin = Hex("#ffdbac") };
        public static Look Guest1 => new Look { skin = Hex("#c68642"), shirt = Hex("#ff006e"), hair = Hex("#111111"), hairStyle = HairStyle.Long, dress = true };
        public static Look Guest2 => new Look { shirt = Hex("#3a86ff"), hair = Hex("#6b4226") };
    }

    // Constroi os ambientes 2D de cada nivel.
    public static class Scenes
    {
        public const float FloorY = -1.5f;

        static LevelScene New(string name, Color bg)
        {
            var s = new LevelScene { root = new GameObject("Scene_" + name), bg = bg };
            return s;
        }

        static void Room(LevelScene s, Color wall, Color floor, Color board)
        {
            Box(s.T, 0, 1.75f, 26, 6.5f, wall, -20, "wall");
            Box(s.T, 0, -3.25f, 26, 3.5f, floor, -20, "floor");
            Box(s.T, 0, FloorY + 0.05f, 26, 0.18f, board, -19, "baseboard");
        }

        static void Window(Transform t, float x, float y, float w, float h, Color sky, bool sun = true)
        {
            Box(t, x, y, w + 0.3f, h + 0.3f, Hex("#f5f5f5"), -17);
            Box(t, x, y, w, h, sky, -16);
            if (sun) Ellipse(t, x - w * 0.2f, y + h * 0.2f, 0.7f, 0.7f, Hex("#ffe066"), -15);
            Ellipse(t, x + w * 0.2f, y + h * 0.25f, 0.9f, 0.35f, Color.white, -15);
            Box(t, x, y, 0.08f, h, Hex("#f5f5f5"), -14);
            Box(t, x, y, w, 0.08f, Hex("#f5f5f5"), -14);
        }

        // ---------- 1: SALA DE AULA ----------
        public static LevelScene Classroom()
        {
            var s = New("Sala", Hex("#cfe3c6"));
            var t = s.T;
            Room(s, Hex("#cfe3c6"), Hex("#a0703f"), Hex("#6b4423"));
            for (float x = -12; x < 13; x += 1.6f) Box(t, x, -3.25f, 0.04f, 3.5f, Hex("#8a5e33"), -18);

            Window(t, -6.2f, 2.1f, 2.4f, 2.4f, Hex("#8ecae6"));
            // quadro
            Box(t, 1.4f, 2.0f, 6.4f, 3.0f, Hex("#6b4423"), -17);
            Box(t, 1.4f, 2.0f, 6.0f, 2.6f, Hex("#2f5d3a"), -16);
            Label(t, "x² + 3x − 7 = ?", 1.4f, 2.4f, 0.5f, Hex("#f1f1f1"), -15);
            Label(t, "TPC: pag. 47 (todos!)", 1.4f, 1.4f, 0.28f, Hex("#dfe7df"), -15);
            Box(t, 1.4f, 0.55f, 6.2f, 0.12f, Hex("#8a5e33"), -15);
            Box(t, 0.2f, 0.65f, 0.3f, 0.1f, Color.white, -14);
            // relogio
            Ellipse(t, 5.8f, 3.6f, 1.0f, 1.0f, Hex("#333333"), -17);
            Ellipse(t, 5.8f, 3.6f, 0.85f, 0.85f, Color.white, -16);
            var h1 = Box(t, 5.8f, 3.75f, 0.06f, 0.3f, Hex("#333333"), -15); h1.transform.localRotation = Quaternion.Euler(0, 0, 0);
            var h2 = Box(t, 5.92f, 3.6f, 0.25f, 0.05f, Hex("#333333"), -15);
            // porta
            Box(t, 7.8f, 0.3f, 1.7f, 3.6f, Hex("#7b4b2a"), -17);
            Ellipse(t, 7.25f, 0.2f, 0.18f, 0.18f, Hex("#e9c46a"), -16);
            Label(t, "SALA 12", 7.8f, 2.4f, 0.3f, Hex("#333333"), -16);

            s.Add("ana", "Ana", -6.4f, Looks.Ana, false);
            s.Add("tu", "Tu", -3.2f, Looks.Player, false);
            s.Add("rui", "Rui", -0.4f, Looks.Rui, false);
            s.Add("prof", "Stôra", 4.9f, Looks.Teacher, true);

            // mesas (a frente das pernas)
            foreach (var x in new[] { -6.4f, -3.2f, -0.4f })
            {
                Box(t, x + 0.2f, -1.0f, 1.6f, 0.9f, Hex("#c9a16b"), 20);
                Box(t, x + 0.2f, -0.52f, 1.75f, 0.1f, Hex("#8a5e33"), 21);
            }
            Box(t, 4.2f, -0.95f, 2.4f, 1.0f, Hex("#8a5e33"), 20);
            Box(t, 4.2f, -0.42f, 2.6f, 0.12f, Hex("#6b4423"), 21);
            Box(t, 3.6f, -0.25f, 0.5f, 0.25f, Hex("#e63946"), 22); // maça/livro
            return s;
        }

        // ---------- 2: ENTREVISTA ----------
        public static LevelScene Interview()
        {
            var s = New("Entrevista", Hex("#b8c4d6"));
            var t = s.T;
            Room(s, Hex("#b8c4d6"), Hex("#5a6478"), Hex("#3d4455"));

            // janela com cidade
            float wx = -4.8f, wy = 2.2f, ww = 4.4f, wh = 2.7f;
            Box(t, wx, wy, ww + 0.3f, wh + 0.3f, Hex("#eeeeee"), -17);
            Box(t, wx, wy, ww, wh, Hex("#9fd3ff"), -16);
            float bottom = wy - wh / 2f;
            float bx = wx - ww / 2f + 0.3f;
            int i = 0;
            while (bx < wx + ww / 2f - 0.3f)
            {
                float bw = 0.5f + (i * 37 % 4) * 0.1f;
                float bh = 0.8f + (i * 53 % 7) * 0.25f;
                Box(t, bx, bottom + bh / 2f, bw, bh, Color.Lerp(Hex("#6c7a89"), Hex("#4a5568"), (i % 3) / 2f), -15);
                for (float wy2 = bottom + 0.25f; wy2 < bottom + bh - 0.15f; wy2 += 0.3f)
                    Box(t, bx, wy2, bw * 0.5f, 0.08f, Hex("#ffe8a3"), -14);
                bx += bw + 0.08f; i++;
            }
            Box(t, wx, wy, 0.08f, wh, Hex("#eeeeee"), -13);

            // quadro "funcionario do mes"
            Box(t, 2.6f, 2.6f, 2.2f, 1.9f, Hex("#c9a227"), -17);
            Box(t, 2.6f, 2.6f, 1.9f, 1.6f, Hex("#fff8e1"), -16);
            Ellipse(t, 2.6f, 2.8f, 0.6f, 0.65f, Hex("#f1c27d"), -15);
            Ellipse(t, 2.6f, 2.98f, 0.62f, 0.35f, Hex("#555555"), -14);
            Label(t, "FUNCIONÁRIO DO MÊS", 2.6f, 2.1f, 0.16f, Hex("#333333"), -14);

            // planta
            Box(t, 7.0f, -0.9f, 0.8f, 1.0f, Hex("#b5651d"), 5);
            Ellipse(t, 7.0f, 0.0f, 1.1f, 1.0f, Hex("#2d6a4f"), 4);
            Ellipse(t, 6.7f, 0.5f, 0.7f, 0.8f, Hex("#40916c"), 4);
            Ellipse(t, 7.3f, 0.6f, 0.7f, 0.9f, Hex("#52b788"), 4);

            // cadeira do entrevistador
            Box(t, 3.5f, 0.4f, 1.2f, 2.0f, Hex("#222222"), 5);
            s.Add("ent", "Sr. Matos (RH)", 3.5f, Looks.Interviewer, true);
            s.Add("tu", "Tu", -1.3f, Looks.Player, false);
            // cadeira do jogador
            Box(t, -1.75f, -0.4f, 0.25f, 2.2f, Hex("#7f5539"), 4);

            // secretaria
            Box(t, 2.3f, -0.9f, 4.0f, 1.2f, Hex("#8b5a2b"), 20);
            Box(t, 2.3f, -0.25f, 4.3f, 0.15f, Hex("#6f4518"), 21);
            Box(t, 1.2f, 0.12f, 0.9f, 0.55f, Hex("#2b2d42"), 22);
            Box(t, 1.2f, -0.13f, 1.1f, 0.06f, Hex("#8d99ae"), 22);
            Box(t, 3.0f, -0.07f, 1.4f, 0.25f, Hex("#c9a227"), 22);
            Label(t, "RH - Sr. Matos", 3.0f, -0.07f, 0.13f, Hex("#222222"), 23);
            return s;
        }

        // ---------- 3: RUA ----------
        public static LevelScene Street()
        {
            var s = New("Rua", Hex("#87ceeb"));
            var t = s.T;
            Box(t, 0, 2.0f, 26, 7, Hex("#87ceeb"), -25);
            Ellipse(t, 6.8f, 3.9f, 1.4f, 1.4f, Hex("#ffd166"), -24);
            Ellipse(t, -5f, 3.8f, 1.8f, 0.6f, Color.white, -24);
            Ellipse(t, -4.3f, 4.0f, 1.2f, 0.6f, Color.white, -24);
            Ellipse(t, 1.5f, 4.2f, 1.5f, 0.5f, Color.white, -24);

            // predios
            var cols = new[] { "#f4a261", "#e9c46a", "#90be6d", "#f28482", "#84a59d", "#cdb4db" };
            float x = -12f; int i = 0;
            while (x < 13f)
            {
                float w = 2.2f + (i % 3) * 0.6f, h = 3.5f + (i * 7 % 4) * 0.8f;
                Box(t, x + w / 2f, FloorY + h / 2f, w, h, Hex(cols[i % cols.Length]), -22);
                for (float wy = FloorY + 1.2f; wy < FloorY + h - 0.5f; wy += 1.0f)
                for (float wx = x + 0.5f; wx < x + w - 0.3f; wx += 0.8f)
                    Box(t, wx, wy, 0.4f, 0.5f, Hex("#dff3ff"), -21);
                x += w + 0.1f; i++;
            }

            // passeio + estrada
            Box(t, 0, -2.05f, 26, 1.1f, Hex("#bdbdbd"), -20);
            Box(t, 0, -2.62f, 26, 0.12f, Hex("#8d8d8d"), -19);
            Box(t, 0, -3.9f, 26, 2.5f, Hex("#3d3d3d"), -20);
            for (float dx = -12; dx < 13; dx += 2.2f) Box(t, dx, -3.9f, 1.1f, 0.12f, Color.white, -19);

            // candeeiro
            Box(t, 2.6f, 1.0f, 0.18f, 5.0f, Hex("#2b2b2b"), 8);
            Box(t, 2.35f, 3.45f, 0.7f, 0.12f, Hex("#2b2b2b"), 8);
            Ellipse(t, 2.05f, 3.3f, 0.35f, 0.3f, Hex("#ffe066"), 8);
            s.props["lamp"] = t;

            // esplanada
            Box(t, 6.8f, 1.9f, 4.6f, 0.15f, Hex("#7a2e2e"), -12);
            for (int k = 0; k < 6; k++) Box(t, 4.85f + k * 0.78f, 1.6f, 0.39f, 0.5f, k % 2 == 0 ? Hex("#d62828") : Color.white, -11);
            Label(t, "CAFÉ", 6.8f, 2.4f, 0.4f, Hex("#7a2e2e"), -11);

            s.Add("estranha", "Desconhecida", -1.7f, Looks.Stranger, false);
            s.Add("tu", "Tu", 0f, Looks.Player, false);
            s.Add("acena", "Pessoa Simpática", 4.0f, Looks.Waver, true);
            s.Add("esp1", "Rapaz da Esplanada", 5.7f, Looks.Cafe1, true);
            s.Add("esp2", "Senhor da Esplanada", 7.9f, Looks.Cafe2, true);

            foreach (var tx in new[] { 5.2f, 7.4f })
            {
                Box(t, tx, -0.75f, 1.1f, 0.1f, Color.white, 20);
                Box(t, tx, -1.1f, 0.1f, 0.7f, Hex("#555555"), 20);
                Ellipse(t, tx + 0.2f, -0.6f, 0.25f, 0.2f, Hex("#6f4e37"), 21);
            }
            s.names["taxi"] = "Taxista";
            return s;
        }

        public static Transform Taxi(Transform parent)
        {
            var car = new GameObject("taxi").transform;
            car.SetParent(parent, false);
            Box(car, 0, 0, 3.4f, 0.9f, Hex("#ffd60a"), 30);
            Box(car, -0.2f, 0.7f, 2.0f, 0.7f, Hex("#ffd60a"), 30);
            Box(car, -0.7f, 0.7f, 0.8f, 0.5f, Hex("#bde0fe"), 31);
            Box(car, 0.3f, 0.7f, 0.8f, 0.5f, Hex("#bde0fe"), 31);
            Box(car, -0.2f, 1.17f, 0.8f, 0.25f, Hex("#222222"), 31);
            Label(car, "TÁXI", -0.2f, 1.17f, 0.16f, Hex("#ffd60a"), 32);
            Ellipse(car, -1.0f, -0.45f, 0.7f, 0.7f, Hex("#111111"), 32);
            Ellipse(car, 1.0f, -0.45f, 0.7f, 0.7f, Hex("#111111"), 32);
            Ellipse(car, -1.6f, 0.1f, 0.2f, 0.2f, Hex("#ffffff"), 31);
            return car;
        }

        // ---------- 4: ESCRITORIO ----------
        public static LevelScene Office()
        {
            var s = New("Escritorio", Hex("#e8dcc0"));
            var t = s.T;
            Room(s, Hex("#e8dcc0"), Hex("#8d8577"), Hex("#5e5a52"));
            for (float x = -12; x < 13; x += 1.5f) Box(t, x, -3.25f, 0.04f, 3.5f, Hex("#7a7366"), -18);

            // janela com estores
            Box(t, -6.5f, 2.3f, 2.8f, 2.6f, Hex("#f5f5f5"), -17);
            Box(t, -6.5f, 2.3f, 2.5f, 2.3f, Hex("#a8dadc"), -16);
            for (float y = 1.3f; y < 3.5f; y += 0.25f) Box(t, -6.5f, y, 2.5f, 0.1f, Hex("#eeeeee"), -15);

            // poster
            Box(t, 0.8f, 2.6f, 2.8f, 1.4f, Hex("#ffb4a2"), -17);
            Label(t, "SEGUNDA-FEIRA:", 0.8f, 2.85f, 0.22f, Hex("#3d405b"), -16);
            Label(t, "SORRIA! :)", 0.8f, 2.4f, 0.32f, Hex("#3d405b"), -16);

            // garrafao de agua
            Box(t, 7.0f, -0.6f, 0.8f, 1.8f, Hex("#dddddd"), 5);
            Ellipse(t, 7.0f, 0.75f, 0.8f, 1.0f, Hex("#90e0ef"), 5);

            s.Add("chefe", "Chefe", -5.9f, Looks.Boss, false);
            s.Add("colega", "Colega", -2.4f, Looks.Coworker, false);
            s.Add("tu", "Tu", 1.3f, Looks.Player, false);

            // cubiculo
            Box(t, -2.2f, -0.65f, 2.8f, 1.8f, Hex("#6c8ead"), 20);
            Box(t, -2.2f, 0.27f, 2.9f, 0.12f, Hex("#4a6b8a"), 21);
            Box(t, -1.6f, 0.65f, 0.9f, 0.65f, Hex("#222222"), 19);

            // impressora
            var pr = new GameObject("printer").transform;
            pr.SetParent(t, false);
            pr.localPosition = new Vector3(3.4f, -0.6f, 0);
            Box(pr, 0, 0, 2.2f, 1.8f, Hex("#d9d9d9"), 8);
            Box(pr, 0, 0.95f, 2.3f, 0.2f, Hex("#bdbdbd"), 9);
            Box(pr, -1.0f, 0.55f, 0.1f, 0.5f, Hex("#333333"), 9); // ranhura
            Box(pr, 1.2f, 0.2f, 0.5f, 0.08f, Color.white, 9);
            Box(pr, -0.3f, 0.5f, 1.0f, 0.38f, Hex("#1d3b1d"), 9);
            s.labels["display"] = Label(pr, "PRONTA", -0.3f, 0.5f, 0.16f, Hex("#7CFC00"), 10);
            Ellipse(pr, 0.5f, 0.5f, 0.16f, 0.16f, Hex("#e63946"), 9);
            Box(pr, 0, -0.5f, 1.8f, 0.08f, Hex("#999999"), 9);
            s.props["printer"] = pr;
            s.names["imp"] = "Impressora";
            return s;
        }

        // ---------- 5: CASAMENTO ----------
        public static LevelScene Wedding()
        {
            var s = New("Casamento", Hex("#2b1f3d"));
            var t = s.T;
            Room(s, Hex("#2b1f3d"), Hex("#5a3e2b"), Hex("#3b2a1d"));
            for (float x = -12; x < 13; x += 1.2f) Box(t, x, -3.25f, 0.04f, 3.5f, Hex("#4a3322"), -18);

            // luzes
            for (int i = 0; i < 26; i++)
            {
                float x = -10f + i * 0.8f;
                float y = 4.0f - Mathf.Abs(Mathf.Sin(i * 0.6f)) * 0.5f;
                Ellipse(t, x, y, 0.5f, 0.5f, new Color(1f, 0.85f, 0.4f, 0.18f), -15);
                Ellipse(t, x, y, 0.18f, 0.18f, Hex("#ffd97d"), -14);
            }
            // arco de flores
            Box(t, 2.4f, 0.6f, 0.2f, 4.2f, Color.white, -12);
            Box(t, 5.4f, 0.6f, 0.2f, 4.2f, Color.white, -12);
            for (int i = 0; i <= 14; i++)
            {
                float a = Mathf.PI * i / 14f;
                float fx = 3.9f + Mathf.Cos(a) * 1.5f, fy = 2.7f + Mathf.Sin(a) * 1.2f;
                Ellipse(t, fx, fy, 0.45f, 0.45f, i % 2 == 0 ? Hex("#ffafcc") : Color.white, -11);
            }
            Label(t, "M & S", 3.9f, 3.4f, 0.3f, Hex("#ffd97d"), -10);

            // bolo
            Box(t, -6.8f, -0.95f, 2.4f, 1.0f, Color.white, 6);
            Box(t, -6.8f, 0.0f, 1.3f, 0.9f, Hex("#fff0f3"), 7);
            Box(t, -6.8f, 0.7f, 0.9f, 0.6f, Hex("#ffe5ec"), 7);
            Ellipse(t, -6.8f, 1.1f, 0.2f, 0.2f, Hex("#e63946"), 8);

            s.Add("g1", "Convidada", -4.6f, Looks.Guest1, false);
            s.Add("g2", "Convidado", -3.4f, Looks.Guest2, false);
            s.Add("tu", "Tu", -1.3f, Looks.Player, false);
            s.Add("noivo", "Miguel (noivo)", 3.4f, Looks.Groom, true);
            s.Add("noiva", "Sofia (noiva)", 4.5f, Looks.Bride, true);

            Box(t, -4.0f, -1.0f, 2.6f, 0.9f, Color.white, 20);
            Ellipse(t, -4.4f, -0.45f, 0.15f, 0.35f, new Color(0.8f, 0.9f, 1f, 0.7f), 21);
            Ellipse(t, -3.6f, -0.45f, 0.15f, 0.35f, new Color(0.8f, 0.9f, 1f, 0.7f), 21);

            // microfone na mao do jogador
            var p = s.player;
            var mic = Box(p.armR, 0.05f, -0.85f, 0.12f, 0.35f, Hex("#222222"), 14);
            p.parts.Add(mic);
            p.parts.Add(Ellipse(p.armR, 0.05f, -1.05f, 0.2f, 0.2f, Hex("#555555"), 14));
            p.Arms(35f, 0f);
            return s;
        }

        // ---------- QUARTO (titulo / final) ----------
        public static LevelScene Bedroom()
        {
            var s = New("Quarto", Hex("#3b4a7a"));
            var t = s.T;
            Room(s, Hex("#3b4a7a"), Hex("#6b4f3a"), Hex("#4a3628"));
            Window(t, 4.8f, 2.0f, 2.6f, 2.4f, Hex("#ffb37a"));
            Box(t, -5.5f, 2.4f, 1.6f, 2.0f, Hex("#e76f51"), -16);
            Label(t, "NOT", -5.5f, 2.9f, 0.3f, Color.white, -15);
            Label(t, "MY", -5.5f, 2.4f, 0.3f, Color.white, -15);
            Label(t, "BODY", -5.5f, 1.9f, 0.3f, Color.white, -15);

            // cama
            Box(t, -3.3f, -0.9f, 4.4f, 0.9f, Hex("#7b4b2a"), 5);
            Box(t, -5.4f, -0.1f, 0.3f, 2.4f, Hex("#7b4b2a"), 5);
            Box(t, -3.3f, -0.4f, 4.2f, 0.45f, Color.white, 6);
            Box(t, -2.8f, -0.35f, 3.4f, 0.55f, Hex("#4361ee"), 7);
            Ellipse(t, -4.7f, -0.05f, 1.0f, 0.5f, Hex("#f1f1f1"), 7);
            // mesa de cabeceira + despertador
            Box(t, -0.3f, -0.95f, 1.0f, 1.1f, Hex("#8a5e33"), 5);
            Box(t, -0.3f, -0.15f, 0.8f, 0.5f, Hex("#d62828"), 6);
            Box(t, -0.3f, -0.15f, 0.62f, 0.32f, Hex("#111111"), 7);
            s.labels["clock"] = Label(t, "07:00", -0.3f, -0.15f, 0.2f, Hex("#ff4d4d"), 8);

            s.Add("tu", "Tu", 2.2f, Looks.Player, true);
            return s;
        }
    }
}
