[English](README.md) | **Português (Brasil)**

# House In A Click

Mod de tModLoader (1.4.4) com itens de construção instantânea. Você segura a planta,
clica num ponto do mundo e a estrutura nasce ali.

## Sumário

- [Pré-requisitos](#pré-requisitos)
- [Instalação](#instalação)
- [Caixa de Plantas](#caixa-de-plantas) e [Os itens](#os-itens)
- [Como funciona](#como-funciona)
- [Configuração](#configuração)
- [Idioma](#idioma)
- [Multiplayer](#multiplayer)
- [Estrutura do repositório](#estrutura-do-repositório)
- [Desenvolvimento](#desenvolvimento)

## Pré-requisitos

- Terraria com o [tModLoader](https://github.com/tModLoader/tModLoader) 1.4.4.
- Opcional: o mod Magic Storage, necessário apenas para a Planta: Oficina Mágica.
- Para compilar: .NET SDK 8 (`net8.0`) e o tModLoader instalado (o projeto importa o `tMLMod.targets` dele).

## Instalação

Compile o mod (veja [Desenvolvimento](#desenvolvimento)): o `dotnet build` gera o
`HouseInAClick.tmod` na pasta `Mods` do tModLoader, e o mod aparece em *Workshop > Gerenciar Mods*.
Ele é marcado como `side = Both`, então vale para cliente e servidor.

## Caixa de Plantas

Feita com **1 bloco de terra**, em qualquer lugar. Clique direito para abrir: sai uma de cada
planta do mod (a da Oficina Mágica só se o Magic Storage estiver ativo). Todas as plantas
também têm receita própria.

## Os itens

| Planta | O que constrói | Onde clicar |
| --- | --- | --- |
| Casa Aconchegante | Casa de mármore habitável | Onde quiser |
| Casa do Bioma | Casa habitável no tema de 15 biomas | Onde quiser |
| Oficina Completa | 35 bancadas, cada uma com baú | Chão livre |
| Oficina Mágica | 35 bancadas + rede do Magic Storage | Chão livre |
| Terreno Plano | Faixa enorme de terreno aplainado | Na altura do chão desejado |
| Arena de Chefe | Plataformas e todos os buffs de ambiente | Chão livre |
| Mansão Subterrânea | 12 quartos de NPC em 3 andares | Subsolo |
| Estação Espacial | Módulo habitável flutuante com painéis solares | Céu |
| Ponte da Parede de Carne | Túnel de batalha de 600 tiles | Submundo |
| Oásis | Lago, palmeiras, píer | Deserto |
| Caverna de Shimmer | Cúpula de aetherium com lago de shimmer | Subsolo |
| Santuário da Espada | Caverna com a espada encantada verdadeira | Subsolo |
| Arsenal de Testes | Baús com todas as armas e ferramentas, por categoria | Chão livre |
| Fazendas | Mobs AFK, ervas, estátuas, cristais ou cogumelos | Chão livre |

### Planta: Arsenal de Testes (`ArmoryBlueprint`)

**Clique direito alterna entre três arsenais** (tudo do jogo, Artes da Guerra e plano temático).

#### Modo 1: tudo do jogo

Prédio de granito com **baús contendo todas as armas, ferramentas e munições do jogo**,
separados por categoria. Cada baú leva o **nome da categoria** (aparece ao passar o mouse) e
cada categoria usa um **tipo de baú diferente**. O térreo é um estande com **bonecos de treino**
para testar dano na hora.

A classificação sai das propriedades do próprio item, não de uma lista fixa: poder de picareta,
machado, martelo e pesca; munição usada; projétil de gancho; e o tipo de dano. Com os números
do teste, num mundo sem outros mods:

| Categoria | Itens | Categoria | Itens |
| --- | --- | --- | --- |
| Corpo a corpo | 146 | Arremessáveis | 24 |
| Magia | 75 | Machados | 28 |
| Munição | 60 | Martelos | 23 |
| Picaretas e brocas | 44 | Ioiôs | 21 |
| Arcos | 40 | Lacaios | 21 |
| Ganchos | 27 | Lanças | 20 |
| Armas de fogo | 24 | Sentinelas | 17 |
| Longo alcance | 21 | Varas de pesca | 11 |
| Chicotes | 9 | Martelo-machados | 9 |
| Lançadores | 7 | | |

Total: **627 itens em 25 baús**, munição já com o estoque cheio. Na configuração dá para
**incluir itens de outros mods** (desligado por padrão, porque com mods grandes isso vira
centenas de baús).

#### Modo 2: Artes da Guerra

Baús nas categorias do documento de cobertura do mod Artes da Guerra (Dynamics Improvements),
na mesma ordem do texto, com prefixo no nome do baú:

- **G** — as 23 classes das artes genéricas, preenchidas pela mesma condição que a arte usa
  (lista de lanças, estilo de uso, ioiô, `aiStyle` do projétil para mangual e bumerangue, munição,
  poder de picareta/machado/martelo, canalização, e por aí);
- **X** — as 6 listas de artes exclusivas, item a item;
- **F** — as 4 lacunas de cobertura: bala lenta, magia canalizada, magia com `noUseGraphic` e sentinelas;
- **S** — as 10 listas de exclusivas sugeridas;
- **Emblemas** — Emblema de Guerra e Medalhão de Debug, procurados em todos os mods carregados.

**Munição ao lado da arma.** Depois de cada baú de armas vem um baú `Mun ...` com o que aquelas
armas consomem: areia para a arma de areia, estrelas para o canhão de estrelas, dardos, gel,
pregos, estacas, solução, balas, flechas, foguetes, e isca para as varas de pesca. O código lê a
munição de cada arma do baú, então nada é escrito à mão. Se um par arma/munição não couber no fim
da fileira, os dois descem juntos para o andar seguinte. Munição comum aparece repetida ao lado de
cada grupo que usa, de propósito. As moedas (munição da Coin Gun) vêm com 100 de cada, não com a
pilha cheia.

Com o Dynamics Improvements ativo: **1023 itens em 59 baús, 54 categorias**, nenhum item do
documento faltando, nenhum nome sem resolver e nenhuma arma sem a munição dela.

Os itens nomeados são resolvidos por **nome interno**, que não muda com o idioma do jogo (e o
nome interno raramente é o nome exibido: Kaleidoscope é `RainbowWhip`, Eventide é
`FairyQueenRangedItem`, Blade Staff é `Smolstar`). Se algum nome não resolver, a mensagem no chat
diz quais são, em vez de sumir em silêncio.

#### Modo 3: plano temático

Um baú por **família de material**, na ordem do plano temático: pré-hardmode (madeiras, cactos,
cobre/estanho, ferro/chumbo, prata/tungstênio, ouro/platina, cajados de gema, meteorito, cristal,
demonita, carmim, hellstone, selva, abelha, osso/masmorra, gelo, deserto, céu, orbe/coração),
hardmode e almas (cobalto/paládio, mithril/oricalco, adamantite/titânio, consagrado, clorofita,
almas da luz/noite/poder, espectro, mímicos, os quatro fragmentos lunares), eventos e chefes
(duende, pirata, lua de abóbora, lua gelada, marciano, Exército Antigo, eclipse solar, lua de
sangue, chefes pré-hardmode, Plantera, Golem, Fishron, Imperatriz, Senhor da Lua), as famílias sem
lista própria (marinho, shroomite, besouro), todos os ioiôs, e as **7 famílias de ferramenta** da
seção 7 mais as varas de pesca.

Com a mesma regra de munição ao lado da arma. Verificado: **96 categorias, 97 baús**, nenhum item
do plano faltando, nenhum nome sem resolver e nenhuma arma sem munição.

### Planta: Fazendas (`FarmBlueprint`)

Um item só, **clique direito troca qual fazenda** será construída:

| Fazenda | O que tem |
| --- | --- |
| Mobs (AFK) | Plataformas de spawn, lava rasa que mata mas não queima o loot, velas d'água e cabine segura com cadeira |
| Ervas | As 7 ervas plantadas, cada uma no seu vaso, que faz crescer em qualquer bioma |
| Estátuas | Estátuas de slime, coração e estrela ligadas por fio a temporizadores de 1 segundo |
| Cristais | Fileiras de pedra-pérola para cristais (só nascem no Consagrado) |
| Cogumelos | Grama de cogumelo sobre lama, o bastante para formar o bioma e atrair vermes trufa |

Na farm de estátuas, os temporizadores nascem desligados: clique direito neles para começar.

### Planta: Casa do Bioma (`BiomeHouseBlueprint`)

Por padrão detecta o bioma onde você está e usa o conjunto de móveis dele: bloco, parede,
porta, mesa, cadeira, bancada, cama, tochas do bioma e lustre. **Clique direito** alterna entre
automático e um tema fixo; a escolha fica salva no item e aparece na dica.

| Tema | Conjunto | Tocha |
| --- | --- | --- |
| Floresta | Madeira viva | Tocha |
| Neve | Madeira boreal | Tocha de gelo |
| Deserto | Arenito | Tocha do deserto |
| Selva | Mogno | Tocha da selva |
| Oceano | Coral, parede de palmeira | Tocha de coral |
| Cogumelo | Cogumelo brilhante | Tocha de cogumelo |
| Corrupção | Ébano | Tocha corrompida |
| Carmesim | Madeira sombria | Tocha carmesim |
| Consagrado | Pérola | Tocha consagrada |
| Submundo | Obsidiana | Tocha demoníaca |
| Céu | Skyware, placa solar | Tocha |
| Granito | Granito | Tocha |
| Mármore | Mármore | Tocha |
| Masmorra | Masmorra azul | Tocha de osso |
| Aether | Cristal, tijolo de aetherium | Tocha de aether |

Todos os 15 temas passam na checagem de moradia de NPC.

### Planta: Mansão Subterrânea (`MansionBlueprint`)

Andares de quartos no estilo da Dinastia, espelhados em volta de um **salão central** cujos
pisos intermediários são plataformas para subir e descer. Cada quarto tem mesa, cadeira,
bancada, cama e lustre, e é uma **moradia de NPC independente**, com portas ligando quartos
vizinhos e o salão. Um **poço com corda** sobe do telhado até a superfície. Padrão: 3 andares
com 2 quartos de cada lado, ou seja, 12 quartos (configurável).

### Planta: Estação Espacial (`SpaceStationBlueprint`)

Módulo central habitável de meteorito com faixa de janelas de vidro, portas nos dois lados e
passarelas marcianas saindo delas; braços com **painéis solares de gemspark de safira** que
brilham, antena com luz na ponta e motor com propulsores de gemspark de rubi. Nada precisa de
chão, então ela flutua onde você clicar; fica melhor na camada do espaço.

### Planta: Ponte da Parede de Carne (`HellBridgeBlueprint`)

Túnel de 600 tiles (configurável até 2000) com **chão de asfalto**, **teto de obsidiana** e
**laterais fechadas** para a lava não entrar, uma segunda faixa de plataformas na metade da
altura para desviar, e fogueiras, lanternas de coração e estrelas na garrafa em todo o
comprimento. Os **baús sombrios** das casas em ruína do submundo são **preservados**: a ponte
passa em volta deles.

### Planta: Oásis (`OasisBlueprint`)

A linha clicada vira areia sobre areia endurecida (que não cai), com um **lago em forma de
tigela**, seis **palmeiras** crescidas pela rotina do próprio jogo, um píer de palmeira sobre a
água e uma fogueira na margem.

### Planta: Caverna de Shimmer (`ShimmerCaveBlueprint`)

Cúpula com casca e parede de **aetherium**, **lago de shimmer** no centro entre duas bordas de
pedra, **ponte de plataformas de cristal** rente às bordas para atravessar sem cair, tochas e
fogueiras de aether, shimmerflies penduradas e um poço com corda até a superfície. O shimmer
transforma itens e faz o jogador atravessar o chão, como no jogo.

### Planta: Santuário da Espada (`SwordShrineBlueprint`)

Reproduz o gerador original do jogo: caverna contornada de grama, parede de flores, trepadeiras
floridas no teto, água na metade de baixo e um monte de grama no centro com a **espada
encantada verdadeira** na pedra (tile 187, estilo 17 — o 186 estilo 15 é a falsa). É o mesmo
tile que o gerador usa para a espada verdadeira. Poço com corda até a superfície.

### Planta: Casa Aconchegante (`HouseBlueprint`)

Constrói uma casa fechada de **mármore** (bloco e parede de mármore), com **porta nos dois
lados**, duas tochas, lustre e mobília de mármore: mesa, cadeira, bancada e cama. O
interior padrão é 16x8 (128 tiles), bem acima dos 60 exigidos pelo jogo, então o cômodo
**passa na checagem de moradia de NPC** — o mod roda essa checagem depois de construir e
avisa no chat se por algum motivo falhar.

Receita: 200 Madeira + 50 Pedra + 10 Tocha, na Bancada de Trabalho.

### Planta: Oficina Completa (`WorkshopBlueprint`)

Constrói um galpão de vários andares com **35 estações de criação e processamento**, cada
uma com um **baú de madeira ao lado**. Inclui desde a bancada e a fornalha até o Manipulador
Antigo, o Autohammer, a Fornalha Lihzahrd e o Extratinador, mais a pia (fonte de água para
receitas) e uma garrafa em cima da mesa.

A estrutura é de **placa de conduíte marciano** (bloco e parede), com porta marciana em cada
ponta do térreo e um poço de plataformas marcianas na esquerda ligando os andares. Com a
largura padrão (60 tiles por andar) o prédio sai com 5 andares.

Blocos, paredes, portas e plataformas são resolvidos a partir do **item** correspondente
(`ContentSamples`), não de IDs fixos — assim o estilo certo é sempre usado e a parede é
sempre a versão fabricada, que é a que conta como moradia.

Receita: 1 Planta: Casa Aconchegante + 300 Madeira + 30 Barras de Ferro/Chumbo + 10 Baús,
na Bigorna.

### Planta: Oficina Mágica (`MagicWorkshopBlueprint`) — requer Magic Storage

Só existe quando o mod [Magic Storage](https://steamcommunity.com/sharedfiles/filedetails/?id=2563309347)
está ativo; sem ele, o item não é carregado e o resto do mod funciona normalmente.

É a mesma oficina marciana com as 35 estações, mas **sem baús**. No lugar deles, o térreo
recebe uma rede completa do Magic Storage, montada como uma faixa contínua de componentes
encostados, que por isso já nascem conectados sem precisar de conectores:

- Storage Heart, Storage Access, Crafting Access, Decrafting Access e Environment Access;
- Storage Units no tier escolhido (padrão: 20 unidades de Pedra Infernal), numa segunda
  fileira empilhada se não couberem na primeira;
- a **Crafting Access já vem carregada** com as bancadas em forma de item (34 estações, todas
  menos a cadeira, mais a garrafa para alquimia). No Magic Storage, as bancadas colocadas no
  mundo não contam para a Crafting Access, só as que estão nos slots dela.

Cada componente é colocado como um jogador colocaria: o mod roda o hook de pós-colocação do
próprio tile, que cria a tile entity e a liga à rede. A integração não referencia o assembly do
Magic Storage — acha o conteúdo pelo nome e usa reflexão só para chamar `TryDepositStation`.

Receita: 1 Planta: Oficina Completa + 1 Storage Heart + 1 Crafting Access, na Bigorna.

### Planta: Terreno Plano (`FlatlandBlueprint`)

A linha clicada vira uma **superfície de grama** com 200 tiles de largura (configurável até
600). Tudo acima dela, 40 tiles por padrão, é removido: blocos, árvores, paredes de fundo e
líquidos. Abaixo, cada buraco é **aterrado com terra** até encontrar chão sólido (até 25
tiles), então vales e bocas de caverna somem. Clicar um pouco acima do chão sobe o nível
do terreno inteiro.

Os blocos removidos **não viram item**: numa área desse tamanho, isso estouraria o limite de
itens soltos no mundo.

Receita: 100 Terra + 10 Bombas + 1 Semente de Grama, na Bancada de Trabalho.

### Planta: Arena de Chefe (`ArenaBlueprint`)

Campo aberto de 200 tiles com **chão de asfalto** (bônus de velocidade) e **5 camadas de
plataforma de madeira** a cada 10 tiles (largura, camadas e espaçamento configuráveis). Todas
as fontes de buff fixas do jogo estão espalhadas por ela:

- **fogueiras** no chão e em todas as camadas, a cada 30 tiles (Fogo Aconchegante);
- **lanternas de coração** (Lâmpada de Coração) e **estrelas na garrafa** (regeneração de
  mana) penduradas embaixo de todas as camadas;
- **piscina de mel** no centro do chão (Mel);
- no chão, ao lado da piscina: girassol (num pedacinho de grama, que é onde ele cresce),
  bola de cristal, caixa de munição, mesa enfeitiçada, pedra de amolar, mesa de guerra,
  fatia de bolo, estátua de Bast e gnomo de jardim.

Receita: 200 Plataformas de Madeira + 5 Fogueiras + 2 Lanternas de Coração + 1 Balde de
Mel, na Bigorna.

## Como funciona

- Enquanto a planta está na mão, um retângulo translúcido na cor da planta mostra exatamente
  a área que será ocupada.
- O tile clicado vira o **piso** da estrutura, no centro dela: a construção cresce para cima
  a partir do cursor.
- A área é limpa antes de construir. Na casa e nas oficinas os blocos removidos caem como
  item por padrão (desligável na configuração); nas construções grandes eles somem.
- Baús, cômodas, altares demoníacos e peças do Magic Storage **nunca são destruídos**:
  - terreno plano, arena e ponte do submundo constroem **em volta** deles e avisam quantos
    tiles foram preservados;
  - as outras construções **se recusam** e pedem outro lugar, porque um baú no meio quebraria
    o cômodo ou a caverna.
- Mansão, caverna de shimmer e santuário, feitos para o subsolo, abrem um **poço com corda**
  até a superfície.

## Configuração

No menu de mods, em *Configurações*:

| Opção | Padrão | O que faz |
| --- | --- | --- |
| Largura/Altura interna da casa | 16 x 8 | Tamanho do cômodo |
| Largura de cada andar da oficina | 60 | Mais largo = prédio mais baixo |
| Baú ao lado de cada bancada | ligado | Desligue para só as estações |
| Tier das unidades do Magic Storage | Pedra Infernal | Básica até Terra |
| Quantidade de unidades do Magic Storage | 20 | Limitada a duas fileiras no térreo |
| Largura / altura livre / aterro do terreno | 200 / 40 / 25 | Tamanho da área aplainada |
| Largura / camadas / espaçamento da arena | 200 / 5 / 10 | Tamanho da arena |
| Andares / quartos por lado da mansão | 3 / 2 | Tamanho da mansão |
| Largura da ponte do submundo | 600 | Comprimento do túnel |
| Baús por andar do arsenal | 20 | Largura do prédio |
| Incluir itens de outros mods no arsenal | desligado | Com mods grandes vira centenas de baús |
| Soltar os blocos removidos | ligado | Desligue para apagar o terreno sem virar item |
| Distância máxima (multiplayer) | 200 | Limite entre jogador e ponto de construção |

## Idioma

O inglês (`en-US`) é o padrão. O português (`pt-BR`) está incluído: troque em *Settings > Language* do
Terraria e nomes de itens, tooltips, mensagens de construção, nomes de baús e rótulos da configuração acompanham.
Todos os textos, inclusive os que o código mostra no jogo, ficam em `Localization/*.hjson` (lidos por
`Common/Loc.cs`); para adicionar um idioma, copie `en-US_Mods.HouseInAClick.hjson` e traduza os valores.

## Multiplayer

O cliente só envia um pedido; **quem constrói é o servidor**, que valida a distância e
sincroniza os tiles de volta. Assim os baús e o framing ficam consistentes para todo mundo.

## Estrutura do repositório

| Caminho | Conteúdo |
| --- | --- |
| `HouseInAClick.cs` | Classe do mod; recebe o pacote de pedido de construção (`BuildRequest`) |
| `Content/Items/` | Os itens de planta (código e ícone `.png`), a base `BlueprintItem` e a `BlueprintCrate` |
| `Common/` | Construtores de cada estrutura (`*Builder.cs`), catálogos do arsenal, temas, utilitários, configuração, ponte com o Magic Storage, prévia da área e autoteste |
| `Localization/` | Textos em `en-US` (padrão) e `pt-BR` (`.hjson`) |
| `build.txt` | Metadados do mod (autor, versão, nome, lado) |
| `description.txt` | Descrição do mod |

## Desenvolvimento

O `HouseInAClick.csproj` mira `net8.0` e importa o `tMLMod.targets` do tModLoader a partir do
caminho padrão da Steam (`C:\Program Files (x86)\Steam\steamapps\common\tModLoader`). Se o seu
tModLoader estiver em outro lugar, ajuste esse caminho no `.csproj`. Para desenvolver, deixe a
pasta do projeto em `Documents\My Games\Terraria\tModLoader\ModSources\HouseInAClick` (ou crie uma
junção para ela).

```bash
dotnet build
```

Isso compila e empacota o `.tmod` direto na pasta `Mods`.

### Autoteste headless

`Common/BuildSelfTest.cs` constrói todas as estruturas durante o worldgen, cada uma num lugar
coerente (céu, superfície, subsolo, submundo), e registra no log o que realmente foi colocado:
moradias válidas, rede do Magic Storage ligada ao Heart, lava dentro do túnel, a espada
verdadeira e tiles que ficaram sem enquadramento. A oficina mágica só entra se o Magic Storage
estiver carregado. Só roda com a variável de ambiente
`HIAC_SELFTEST=1`:

```bash
cd "/c/Program Files (x86)/Steam/steamapps/common/tModLoader" && HIAC_SELFTEST=1 ./dotnet/dotnet.exe tModLoader.dll -server -nosteam -noupnp -autocreate 1 -worldname Teste -world /tmp/Teste.wld -players 1 -port 7790
```

Depois procure por `SELFTEST` em `tModLoader-Logs/server.log`.
