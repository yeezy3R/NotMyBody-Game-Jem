# NOT MY BODY

Jogo 2D de comédia para Game Jam, feito em Unity (6000.6.12f1).

## A ideia

Um dia normal. Cinco momentos de vergonha (ou raiva) que toda a gente já viveu.
Quando a barra de **VERGONHA** / **RAIVA** chega a 100%, queres desaparecer: fazes **RESET** (morres de vergonha, literalmente).
Em cada reset **escolhes como morres**, entre 3 opções de desenho animado. Depois o ambiente muda e o dia continua.

**Máximo: 5 resets = 5 níveis.** No fim acordas na cama: foi tudo um sonho.

## Os 5 níveis

| # | Hora | Ambiente | O que acontece | Resets à escolha |
|---|------|----------|----------------|------------------|
| 1 | 08:15 | Sala de aula | Perguntas 3 vezes à stôra, ela diz sempre "já te respondo". No fim responde a todos menos a ti. | Pó de giz · Chão engole-te · Explodir de vergonha |
| 2 | 10:00 | Entrevista de emprego | Corre tudo bem... até chamares **"pai"** ao entrevistador (que tem 29 anos). | Derreter em suor · OVNI · Piano em cima |
| 3 | 13:00 | Rua | Acenas de volta a alguém que estava a acenar para quem estava **atrás** de ti. Depois bates num poste. | Raio · Tampa de esgoto · Pombo gigante |
| 4 | 15:30 | Escritório (RAIVA) | A impressora encrava, pede magenta, atualiza 47 min e imprime 400 folhas em branco. | Explodir de raiva · Impressora come-te · Panela de pressão |
| 5 | 21:00 | Casamento do melhor amigo | No discurso de padrinho dizes o nome da **ex** em vez do da noiva. | Bolo de casamento · Fogo de artifício · Confettis |

Em cada nível há escolhas de diálogo (1/2/3). Umas dão mais vergonha que outras, mas o desastre acontece sempre.

## Como jogar

1. Abrir o projeto no Unity Hub (versão 6000.6.12f1).
2. Abrir `Assets/Scenes/SampleScene.unity`.
3. Carregar **Play**. O jogo cria-se sozinho por código (não é preciso arrastar nada para a cena).

Controlos:
- **Espaço / Enter / Clique**: avançar o diálogo
- **1 / 2 / 3** ou clicar: escolher
- **R** no ecrã final: jogar outra vez

## Como está feito

Tudo é gerado em código: formas (quadrados, círculos, triângulos), personagens, cenários, sons sintéticos e UI. Não há imagens nem áudio importados.

```
Assets/Scripts/NotMyBody/
  GameManager.cs  - arranque automático, fluxo do jogo, barra, UI (IMGUI), câmara
  Levels.cs       - os 5 níveis: falas, escolhas, vergonha e opções de reset
  Scenes.cs       - cenários 2D de cada nível + aspeto das personagens
  Character.cs    - boneco 2D (andar, acenar, falar, corar, tremer)
  Deaths.cs       - as 15 animações de reset
  Art.cs          - sprites gerados, texto, partículas e sons
```

Para mudar textos ou criar níveis novos: editar `Levels.cs`.

## O que já fizemos

- [x] Ideia e plano dos 5 níveis
- [x] Jogo completo jogável do início ao fim (título → 5 níveis → final)
- [x] 5 cenários 2D (sala, entrevista, rua, escritório, casamento) + quarto
- [x] Barra de vergonha/raiva; a personagem cora e treme
- [x] Escolhas de diálogo em todos os níveis
- [x] 15 animações de reset diferentes (3 por nível, à escolha)
- [x] Sons gerados em código

## Próximos passos (ideias)

- Arte desenhada à mão em vez de formas
- Música de fundo
- Mais níveis / finais diferentes conforme as escolhas
- Testar e afinar tempos e posições dentro do Unity
