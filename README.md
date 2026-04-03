# Batalha Naval 2024

## Grupo de Trabalho
- **David Bação** – 20230331  
- **Diogo Soares** – 20201031  
- **Francisco Lourinho** – 202301001

---

## Descrição e Estratégias de Implementação

Neste projeto foi implementado o jogo da **Batalha Naval** em **C#** seguindo a arquitetura **MVC (Model-View-Controller)** para facilitar a organização, manutenção e legibilidade do código.

- **Models:** Contem a lógica dos dados (ex.: `Board`, `Player`, `Ship`, `ShipType`, `GameSession`).  
- **Controllers:** Coordenam a lógica do jogo e processam os comandos (`Game`, `CommandHandler`).  
- **View:** Responsável por apresentar as instruções e ajudar o utilizador (`Help.cs`).  
- **Interfaces:** Definem a forma como as classes principais se comportam (`IBoard`, `IGame`, etc.).

---

## Estrutura final do projeto

```
/src
  /Models         - Lógica dos dados (Board, Player, Ship, GameSession, ShipType)
  /Controllers    - Lógica do jogo (Game, CommandHandler)
  /View           - Interface com utilizador (Help)
  /Interfaces     - Comportamento (IBoard, IGame, etc.)
  Program.cs      - Ponto de entrada
  README.md       - Este ficheiro
```

---

## Estruturas de dados utilizadas e porquê

* **`List<T>`**: Usada para guardar listas de navios e as suas posições. Permite percorrer a lista de forma ordenada e facilita o acesso pelos índices.
  **Exemplo:** `Ship.Positions` (lista de coordenadas ocupadas por um navio).
  **Classes:** `Board`, `Ship`.

* **`Dictionary<TKey, TValue>`**: Utilizada para mapear tipos de navios para contadores e jogadores para estatísticas (tiros, acertos, navios afundados). Acesso rápido e claro para associar chaves a valores.
  **Exemplo:** `Player.ShipsPlaced` (quantidade de navios de cada tipo).
  **Classes:** `Player`, `GameSession`.

* **`char[,]` e `bool[,]`**: Matrizes bidimensionais para representar o tabuleiro e registar os disparos. Simples e eficientes para verificar posições e atualizar o estado do jogo.
  **Exemplo:** `Board.grid` (estado do tabuleiro).
  **Classes:** `Board`.

* **`StringBuilder`**: Utilizada para construir mensagens e views do jogo, com desempenho superior ao concatenar `string` diretamente.
  **Exemplo:** `GameSession.GenerateVisualization()`.
  **Classes:** `Board`, `GameSession`.

---

## Divisão de Tarefas - Apesar de cada um dos membros ter tido um maior foco nas classes referidas, todo o projeto foi feito em colaboração
- **David Bação**        - Player, GameSession, IPlayer
- **Diogo Soares**       - Board, Ship, ShipType, IBoard, IShip
- **Francisco Lourinho** - Game, CommandHandler, Help, Program, IGame, ICommandHandler

---

## Como utilizar o programa

###  **1** Iniciar o programa
Compile e execute o projeto executando no terminal o comando "dotnet build" seguido de "dotnet run". 
De seguida o programa vai aguardar por **comandos** associados ao jogo que deve escrever também terminal.

###  **2** Comandos principais e ordem de utilização

#### Registar jogadores
Registe os jogadores que vão participar no jogo.  
Formato:
```
RJ <Nome>
```
Exemplo:
```
RJ Diogo
RJ David
```

#### Listar jogadores
Mostrar todos os jogadores registados:
```
LJ
```

#### Iniciar um novo jogo
Escolha dois jogadores para o jogo:
```
IJ <Nome1> <Nome2>
```
Exemplo:
```
IJ Diogo David
```
**Nota:** Ao iniciar um jogo, os tabuleiros dos dois jogadores são limpos automaticamente e impressos no terminal.

#### Colocar navios
Cada jogador coloca os seus navios.  
Formato:
```
CN <Nome> <Tipo> <Linha> <Coluna> <Orientação>
```
- `<Nome>`: nome do jogador  
- `<Tipo>`: tipo de navio (`P`, `C`, `F`, `S`, `L`)  
- `<Linha>`: 1-10  
- `<Coluna>`: A-J  
- `<Orientação>`: `N`, `S`, `E`, `O` (Norte, Sul, Este, Oeste (não é preciso para lancha: `L`))  

**Nota:** Tamanho de cada navio (`P`- Porta-Aviões - 5 unidades, `C` - Cruzador - 4 unidades, `F` - Fragata - 3 unidades, 
`S` - Submarino - 2 unidades, `L` - Lancha - 1 unidade )

Exemplo:
```
CN Diogo P 1 A E
CN David C 2 I S

```

Ou:
```
CN DIOGO L 1 A
CN DAVID L 5 E
```

#### Remover navios
Permite que o jogador remova um navio possivelmente mal colocado antes de iniciar o combate:
```
RN <Nome> <Linha> <Coluna>
```
Exemplo:
```
RN Diogo 1 A
```

#### Iniciar combate sem colocar todos os navios:

É impressa uma mensagem de erro a informar que navios falta colocar

Exemplo de output da consola:
```
IC
Navios não colocados.
DIOGO: 4 Lanchas, 3 Submarinos, 2 Fragatas, 1 Cruzador, 1 Porta-Aviões
DAVID: 4 Lanchas, 3 Submarinos, 2 Fragatas, 1 Cruzador, 1 Porta-Aviões
```

#### Iniciar combate
Quando todos os navios estão colocados:
```
IC
```

#### Atacar
Cada jogador ataca alternadamente:
```
T <Nome> <Linha> <Coluna>
```
Exemplo:
```
T Diogo 5 C
T David 3 D
```

#### Visualizar estado dos tabuleiros
Durante o combate:
```
V
```

#### Desistir
Um ou ambos jogadores podem desistir.  
Formato:
```
D <Nome1> [<Nome2>]
```
Exemplo:
```
D Diogo
```
ou
```
D Diogo David
```
Quando o jogo termina (por vitória ou desistência), os tabuleiros são **reiniciados** automaticamente e é somada a pontuação a cada jogador

---

## Exemplo passo a passo para jogar

**1** Registar os jogadores:  
```
RJ Diogo  
RJ David  
```

**2** Iniciar o jogo:  
```
IJ Diogo David
```

**3** Colocar os navios de cada jogador (repetir até todos estarem colocados):  
```
CN Diogo P 1 A E  
CN Diogo C 2 B S  
...  
CN David P 1 J N  
...  
```

**4** Iniciar combate:  
```
IC
```

**5** Alternar ataques:  
```
T Diogo 1 A  
T David 1 B  
...  
```

**6** Visualizar o jogo:  
```
V
```

**7** Se um jogador quiser desistir:  
```
D Diogo
```

**8** Para começar novo jogo o jogo anterior deve terminar, por desistência ou vitória, e depois repetir a partir de `IJ`.


