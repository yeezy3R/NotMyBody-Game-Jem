using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NotMyBody
{
    public class Beat
    {
        public string who;                       // null = narrador
        public string text;
        public int shame;
        public Func<LevelScene, IEnumerator> act; // corre antes da fala
        public Opt[] options;                    // != null => escolha
    }

    public class Opt
    {
        public string text;
        public int shame;
        public Func<LevelScene, IEnumerator> act;
        public Beat[] then;
    }

    public class ResetOpt
    {
        public string label;
        public DeathKind kind;
    }

    public class Level
    {
        public string place, time, meter, epitaph;
        public Color meterColor;
        public Func<LevelScene> build;
        public List<Beat> beats;
        public ResetOpt[] resets;
    }

    public static class Levels
    {
        // ---------- helpers ----------
        static Beat N(string text, int shame = 0, Func<LevelScene, IEnumerator> act = null) => new Beat { text = text, shame = shame, act = act };
        static Beat S(string who, string text, int shame = 0, Func<LevelScene, IEnumerator> act = null) => new Beat { who = who, text = text, shame = shame, act = act };
        static Beat Ask(string prompt, params Opt[] o) => new Beat { text = prompt, options = o };
        static Opt O(string text, int shame, params Beat[] then) => new Opt { text = text, shame = shame, then = then };
        static Opt OA(string text, int shame, Func<LevelScene, IEnumerator> act, params Beat[] then) => new Opt { text = text, shame = shame, act = act, then = then };
        static ResetOpt R(string label, DeathKind k) => new ResetOpt { label = label, kind = k };

        static Func<LevelScene, IEnumerator> Walk(string k, float x, float speed = 3f) => s => s.Get(k).WalkTo(x, speed);
        static Func<LevelScene, IEnumerator> Wait(float t) => s => WaitCo(t);
        static IEnumerator WaitCo(float t) { yield return new WaitForSeconds(t); }
        static Func<LevelScene, IEnumerator> Do(Action<LevelScene> a) => s => DoCo(s, a);
        static IEnumerator DoCo(LevelScene s, Action<LevelScene> a) { a(s); yield break; }
        static Func<LevelScene, IEnumerator> Seq(params Func<LevelScene, IEnumerator>[] fs) => s => SeqCo(s, fs);
        static IEnumerator SeqCo(LevelScene s, Func<LevelScene, IEnumerator>[] fs) { foreach (var f in fs) yield return f(s); }
        static Func<LevelScene, IEnumerator> Par(params Func<LevelScene, IEnumerator>[] fs) => s => ParCo(s, fs);
        static IEnumerator ParCo(LevelScene s, Func<LevelScene, IEnumerator>[] fs)
        {
            var list = new List<Coroutine>();
            foreach (var f in fs) list.Add(GameManager.I.StartCoroutine(f(s)));
            foreach (var c in list) yield return c;
        }
        static Func<LevelScene, IEnumerator> Sound(string n) => Do(s => Sfx.Play(n));
        static Func<LevelScene, IEnumerator> Face(string k, bool left) => Do(s => s.Get(k).Face(left));
        static Func<LevelScene, IEnumerator> Wave(string k, float d, bool both = false) => s => s.Get(k).Wave(d, both);
        static Func<LevelScene, IEnumerator> Hop(string k) => s => s.Get(k).Hop();
        static Func<LevelScene, IEnumerator> Shake(float a, float d) => Do(s => GameManager.I.Shake(a, d));
        static Func<LevelScene, IEnumerator> Display(string txt) => Do(s => s.labels["display"].text = txt);
        static Func<LevelScene, IEnumerator> Tremble(string k, float v) => Do(s => s.Get(k).tremble = v);

        public static List<Level> All() => new List<Level> { Classroom(), Interview(), Street(), Office(), Wedding() };

        // ---------- 1 ----------
        static Level Classroom() => new Level
        {
            place = "Sala de Aula", time = "08:15", meter = "VERGONHA", meterColor = Art.Hex("#ff5d8f"),
            epitaph = "Aqui jaz alguém que só queria perceber a equação.",
            build = Scenes.Classroom,
            beats = new List<Beat>
            {
                N("Aula de Matemática. Não percebes NADA daquela equação."),
                Ask("Tens uma dúvida.",
                    OA("Levantar a mão: \"Stôra, pode explicar outra vez?\"", 5, Wave("tu", 0.8f)),
                    O("Espreitar o caderno do Rui", 10,
                        S("rui", "Tira os olhos do meu caderno!"),
                        N("Ok. Vais mesmo ter de perguntar. Levantas a mão."))),
                S("prof", "Já te respondo.", 10),
                N("Passam dez minutos. A stôra responde à Ana. Depois ao Rui. Depois a si própria.", 0,
                    Seq(Walk("prof", -5.2f, 4f), Wait(0.5f), Walk("prof", -1.4f, 4f), Wait(0.5f), Walk("prof", 4.9f, 4f), Face("prof", true))),
                Ask("A tua dúvida continua lá. A olhar para ti.",
                    O("\"Stôra...? A minha dúvida...\"", 10),
                    OA("Abanar a mão como se estivesses a afogar-te", 15, Wave("tu", 1.4f, true))),
                S("prof", "Já te respondo!", 10),
                Ask("Terceira tentativa. Sê firme.",
                    O("\"STÔRA!\"", 10, S("ana", "Hahaha!", 0, Sound("laugh"))),
                    O("Tossir muito alto, várias vezes", 15, S("rui", "Vai ao médico, pá."))),
                S("prof", "JÁ. TE. RESPONDO.", 15, Seq(Tremble("prof", 1f), Shake(0.15f, 0.3f))),
                N("TRRRRIIIM! Toca a campainha. Fim da aula.", 0, Seq(Tremble("prof", 0f), Sound("bell"))),
                S("prof", "Então, mais dúvidas? A Ana já está. O Rui já está. Ótimo, respondi a TODOS!", 5),
                S("prof", "Bom fim de semana, turma!", 0, null),
                N("A stôra sai da sala.", 0, Walk("prof", 11f, 4f)),
                S("tu", "...e eu?", 30),
                N("Silêncio. A Ana e o Rui olham para ti com pena.", 15, Seq(Face("ana", false), Face("rui", true))),
            },
            resets = new[]
            {
                R("Desfazer-me em pó de giz", DeathKind.Chalk),
                R("Ser engolido pelo chão da sala", DeathKind.Hole),
                R("Explodir de vergonha", DeathKind.Explode),
            }
        };

        // ---------- 2 ----------
        static Level Interview() => new Level
        {
            place = "Entrevista de Emprego", time = "10:00", meter = "VERGONHA", meterColor = Art.Hex("#ff5d8f"),
            epitaph = "Aqui jaz alguém que chamou \"pai\" a um senhor de 29 anos.",
            build = Scenes.Interview,
            beats = new List<Beat>
            {
                N("Entrevista de emprego. Vestiste a tua melhor camisa. (Está do avesso.)"),
                S("ent", "Bom dia. Sente-se. Então... fale-me um pouco de si."),
                Ask("Primeira impressão. Não estragues isto.",
                    O("\"Sou proativo, dinâmico e resiliente.\"", 5, S("ent", "Original. Nunca ouvi isso.")),
                    O("\"Gosto muito de dormir.\"", 15, S("ent", "...Honesto. Pelo menos."))),
                S("ent", "Qual diria que é o seu maior defeito?"),
                Ask("Pensa bem.",
                    O("\"Sou demasiado perfeccionista.\"", 5, S("ent", "Toda a gente diz isso.")),
                    O("\"Às vezes digo coisas sem pensar.\"", 10, S("ent", "Vamos ver se é verdade."))),
                S("ent", "Muito bem. Gostei de si. Tem alguma pergunta para mim?"),
                Ask("Está a correr bem! Última pergunta.",
                    O("\"Sim! Qual é o salário, pai?\"", 0),
                    O("\"Não, obrigado, pai. Está tudo claro.\"", 0)),
                N("...", 0, Wait(0.8f)),
                S("ent", "...Pai?", 25, Shake(0.1f, 0.3f)),
                Ask("Recupera. RECUPERA.",
                    O("\"Quer dizer... SENHOR! Senhor pai. Não! Senhor.\"", 15),
                    O("\"É uma expressão... da minha terra...\"", 15)),
                S("ent", "Eu tenho 29 anos.", 15),
                S("ent", "Nós depois ligamos-lhe. Filho.", 25),
            },
            resets = new[]
            {
                R("Derreter numa poça de suor", DeathKind.Melt),
                R("Ser abduzido por um OVNI", DeathKind.Ufo),
                R("Levar com um piano em cima", DeathKind.Piano),
            }
        };

        // ---------- 3 ----------
        static IEnumerator TaxiArrive(LevelScene s)
        {
            var car = Scenes.Taxi(s.T);
            car.localPosition = new Vector3(14f, -3.1f, 0);
            s.props["taxi"] = car;
            Sfx.Play("whoosh");
            while (car.localPosition.x > 1.2f)
            {
                var p = car.localPosition;
                p.x = Mathf.Lerp(p.x, 1.0f, Time.deltaTime * 3f);
                car.localPosition = p;
                yield return null;
            }
        }

        static IEnumerator Hug(LevelScene s)
        {
            var a = s.Get("acena"); var b = s.Get("estranha");
            yield return a.WalkTo(-1.05f, 2f);
            a.Face(true); b.Face(false);
            a.Arms(80f, -80f); b.Arms(80f, -80f);
            Sfx.Play("pop");
            yield return new WaitForSeconds(0.3f);
        }

        static IEnumerator Bonk(LevelScene s)
        {
            var p = s.player;
            Sfx.Play("bonk");
            GameManager.I.Shake(0.3f, 0.3f);
            for (int i = 0; i < 6; i++)
                Art.SpawnParticle(s.T, Art.Circle, p.HeadPos + Vector3.up * 0.4f, 0.18f, Art.Hex("#ffd60a"),
                    UnityEngine.Random.insideUnitCircle * 1.5f + Vector2.up, 0f, 1.2f, 0f, 70);
            var start = p.transform.localPosition;
            float e = 0;
            while (e < 0.35f)
            {
                e += Time.deltaTime;
                p.transform.localPosition = start + new Vector3(-0.5f * (e / 0.35f), Mathf.Sin(e / 0.35f * Mathf.PI) * 0.3f, 0);
                yield return null;
            }
        }

        static Level Street() => new Level
        {
            place = "Rua", time = "13:00", meter = "VERGONHA", meterColor = Art.Hex("#ff5d8f"),
            epitaph = "Aqui jaz alguém que acenou para quem não devia.",
            build = Scenes.Street,
            beats = new List<Beat>
            {
                N("Hora de almoço. Sol, passarinhos, tudo bem."),
                N("Do outro lado da rua, alguém sorri e acena para ti com MUITO entusiasmo!", 0, Wave("acena", 1.5f)),
                Ask("Alguém se lembra de ti!",
                    OA("Acenar de volta com os dois braços", 10, Wave("tu", 1.4f, true)),
                    OA("Acenar timidamente e sorrir", 5, Wave("tu", 1.2f))),
                N("A pessoa vem a correr na tua direção...", 0, Par(Walk("acena", 0.6f, 5f), Wave("tu", 1.0f))),
                S("acena", "AMIGAAA! Há quanto tempo!", 0),
                N("...e abraça quem estava ATRÁS de ti.", 30, Seq(Hug, s => { s.player.Arms(150f, 0f); return WaitCo(0.1f); })),
                Ask("A tua mão continua no ar.",
                    O("Fingir que estavas a chamar um táxi", 15,
                        N("Um táxi trava mesmo à tua frente.", 0, TaxiArrive),
                        S("taxi", "Então? Vai para onde?"),
                        N("Não tens dinheiro. Nem destino. O taxista vai-se embora a abanar a cabeça.")),
                    O("Transformar o aceno num alongamento", 15,
                        N("Fazes alongamentos no meio da rua.", 0, Wave("tu", 1.2f, true)),
                        S("esp2", "Está tudo bem consigo?"))),
                N("Decides ir embora com dignidade. Viras-te e começas a andar...", 0,
                    Seq(Do(s => s.player.Arms(0, 0)), Walk("tu", 2.25f, 2.5f))),
                N("BONK!", 10, Bonk),
                S("esp1", "UUUUUUUUHHH!", 0, Sound("laugh")),
                S("esp2", "Filmei tudo!", 25),
            },
            resets = new[]
            {
                R("Ser atingido por um raio", DeathKind.Lightning),
                R("Cair por uma tampa de esgoto", DeathKind.Hole),
                R("Ser levado por um pombo gigante", DeathKind.Pigeon),
            }
        };

        // ---------- 4 ----------
        static IEnumerator ShakeProp(LevelScene s, string key, float dur, float amt)
        {
            var t = s.props[key];
            var basePos = t.localPosition;
            float e = 0;
            while (e < dur)
            {
                e += Time.deltaTime;
                t.localPosition = basePos + (Vector3)(UnityEngine.Random.insideUnitCircle * amt);
                yield return null;
            }
            t.localPosition = basePos;
        }

        static IEnumerator PrintPages(LevelScene s, float dur)
        {
            Sfx.Play("brrr");
            var pr = s.props["printer"];
            float e = 0;
            while (e < dur)
            {
                e += Time.deltaTime;
                if (UnityEngine.Random.value < 0.6f)
                {
                    var p = Art.SpawnParticle(s.T, Art.Square, pr.position + new Vector3(1.3f, 0.25f, 0), 0.5f, Color.white,
                        new Vector2(UnityEngine.Random.Range(1.5f, 5f), UnityEngine.Random.Range(1f, 5f)), 6f, 3f,
                        UnityEngine.Random.Range(-300f, 300f), 26);
                    p.transform.localScale = new Vector3(0.4f, 0.55f, 1);
                }
                yield return null;
            }
        }

        static Level Office() => new Level
        {
            place = "Escritório", time = "15:30", meter = "RAIVA", meterColor = Art.Hex("#ff3b30"),
            epitaph = "Aqui jaz alguém que perdeu contra uma impressora.",
            build = Scenes.Office,
            beats = new List<Beat>
            {
                S("chefe", "Preciso do relatório impresso. Em cinco minutos. Para a reunião."),
                N("Carregas em IMPRIMIR. A impressora acorda... e pensa.", 0,
                    Seq(Display("A PENSAR..."), Wait(1.2f), Display("ERRO 404"), s => ShakeProp(s, "printer", 0.4f, 0.05f))),
                S("imp", "ERRO: Papel encravado.", 15),
                Ask("Respira fundo.",
                    O("Abrir a tampa com cuidado", 10,
                        S("imp", "ERRO: Tampa aberta. Feche a tampa.", 0, Display("TAMPA ABERTA")),
                        N("Fechas a tampa."),
                        S("imp", "ERRO: Papel encravado.", 5, Display("ENCRAVADO"))),
                    OA("Dar-lhe uma palmada", 15, Seq(Sound("bonk"), s => ShakeProp(s, "printer", 0.3f, 0.12f)),
                        S("imp", "ERRO: Sem tinta magenta.", 0, Display("SEM MAGENTA")),
                        N("Estás a imprimir a preto e branco."))),
                Ask("A veia da tua testa começa a pulsar.",
                    O("Desligar e voltar a ligar", 15,
                        S("imp", "A instalar atualizações... 1%... Tempo restante: 47 minutos.", 0, Display("UPDATE 1%"))),
                    O("Gritar com ela", 15,
                        S("tu", "IMPRIME, SUA CAIXA DE PLÁSTICO INÚTIL!", 0, Shake(0.15f, 0.3f)),
                        S("colega", "Chiu! Estou numa chamada com um cliente!"))),
                N("De repente...", 0, Display("A IMPRIMIR")),
                S("imp", "*BRRRRRRRRRRRRRR*", 5, s => PrintPages(s, 2.2f)),
                N("400 páginas. Todas em branco.", 20),
                S("chefe", "Ah, esquece. A reunião foi cancelada.", 20),
                S("imp", "Pronta! :)", 20, Display("PRONTA :)")),
            },
            resets = new[]
            {
                R("Explodir de raiva", DeathKind.ExplodeRage),
                R("Ser engolido pela impressora", DeathKind.Printer),
                R("Apitar como uma panela de pressão e descolar", DeathKind.Rocket),
            }
        };

        // ---------- 5 ----------
        static IEnumerator Tears(LevelScene s, string key, float dur)
        {
            var c = s.Get(key);
            float e = 0;
            while (e < dur)
            {
                e += Time.deltaTime;
                if (UnityEngine.Random.value < 0.3f)
                {
                    float side = UnityEngine.Random.value < 0.5f ? -0.15f : 0.15f;
                    Art.SpawnParticle(s.T, Art.Circle, c.HeadPos + new Vector3(side, 0f, 0), 0.12f, Art.Hex("#8ecae6"),
                        new Vector2(side * 6f, 1.5f), 6f, 1f, 0, 30);
                }
                yield return null;
            }
        }

        static Level Wedding() => new Level
        {
            place = "Casamento do Teu Melhor Amigo", time = "21:00", meter = "VERGONHA", meterColor = Art.Hex("#ff5d8f"),
            epitaph = "Aqui jaz o pior padrinho da história.",
            build = Scenes.Wedding,
            beats = new List<Beat>
            {
                N("Casamento do Miguel, o teu melhor amigo. Tu és o padrinho."),
                N("O DJ desliga a música. Passam-te o microfone. Hora do discurso.", 0, Sound("squeal")),
                Ask("Duzentas pessoas a olhar para ti.",
                    O("Começar com uma piada", 10,
                        S("tu", "Porque é que o esqueleto não veio ao casamento? ...Não tinha CORPO para isso!"),
                        N("Silêncio. Um copo parte-se lá ao fundo.")),
                    O("Começar emocionado", 10,
                        S("tu", "Miguel... *voz em falsete* ...MIGUEEEL..."),
                        N("A tua voz sai três oitavas acima."))),
                S("tu", "Eu lembro-me do dia em que o Miguel conheceu o amor da vida dele..."),
                Ask("Diz o nome da noiva. É simples.",
                    O("\"...a JOANA!\"", 0),
                    O("\"Um brinde ao amor da tua vida: a JOANA!\"", 0)),
                N("A noiva chama-se Sofia.", 15, Wait(0.6f)),
                N("A Joana é a ex dele.", 20, Seq(Sound("gasp"), Shake(0.1f, 0.3f))),
                S("noiva", "...JOANA?!", 10),
                Ask("Salva o casamento.",
                    O("\"A Joana é... a TIA! A tia Joana!\"", 15, S("noivo", "Eu não tenho nenhuma tia Joana.")),
                    O("\"Quer dizer, SOFIA! A Joana é passado! Já quase nem falam!\"", 15,
                        S("noiva", "\"QUASE\"?!"))),
                N("A noiva desata a chorar. O microfone apita.", 20, Par(s => Tears(s, "noiva", 2.5f), Sound("squeal"))),
            },
            resets = new[]
            {
                R("Ser esmagado pelo bolo de casamento", DeathKind.Cake),
                R("Ir para o espaço num fogo de artifício", DeathKind.Firework),
                R("Evaporar em confettis", DeathKind.Confetti),
            }
        };
    }
}
