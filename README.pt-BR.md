# Tobacco Expansion: mod para Probably Stolen (versão 0.46D)

*Read in English: [README.md](README.md)*

Plante tabaco e milho na hidroponia, cure e fermente as folhas, e faça cigarros, cigarros cubanos, paieiros e charutos para vender ou fumar. O milho também dá espigas para alimentar os animais e fazer pipoca. Sementes, sedas e ferramentas vêm dos vendedores do próprio jogo.

## O que o mod adiciona

### Tabaco
| Item | Valor | Como funciona |
|---|---|---|
| Semente de tabaco (`tbx_tobacco_seed`) | 30 | Vai no Sistema Hidropônico. Cresce em ~4 noites, bebe bastante água (traço *Thirsty*) e devolve 1–2 sementes (traço *Fertile*). |
| Folha de tabaco verde (`tbx_tobacco_leaf`) | 9 | A colheita dá 8 folhas (menos se a planta estiver fraca; mais com módulos de qualidade). Cura sozinha depois de **2 noites** na loja. |
| Folha curada (mesmo item, marcado como curado) | 16 | Muda nome, sprite e valor. Serve para tudo: seda, palha de milho e molde de charuto. |
| Folha fermentada (mesmo item, marcado como fermentado) | 24 | Tabaco escuro. Só se faz no **AgeWell**: 3 dias de envelhecimento com a máquina ligada (1 por noite; módulos de *Quality* dão +1 a cada 125, a mesma regra do vinho). |

### O AgeWell (a máquina de envelhecer vinho)
Folhas e charutos podem ir na prateleira do AgeWell. Numa noite em que a máquina tem energia:
- folhas verdes curam de uma vez (**1 noite em vez de 2**);
- folhas curadas fermentam (ganham os dias de envelhecimento da máquina até chegar a 3);
- charutos envelhecem mais rápido (os dias da máquina, além do dia normal).

Se já tem vinho dentro, usa o mesmo ciclo de energia; só com tabaco, gasta um ciclo. Folhas já fermentadas não gastam nada. Sem energia, nada acontece (as folhas verdes ainda curam sozinhas em 2 noites). Na prateleira, as folhas aparecem como maços e os charutos como pontas empilhadas.

### Cigarros
| Item | Valor | Como funciona |
|---|---|---|
| Seda (`tbx_rolling_papers`) | 20 | Livrinho com 8 sedas. Arraste uma folha curada para cima dele (ou selecione o livrinho e clique na folha). |
| Cigarros enrolados à mão (`tbx_hand_rolled_cigarettes`) | 35 | Seda + folha curada. Nicotina 2. |
| Cigarros cubanos (`tbx_cuban_cigarettes`) | 55 | Seda + folha **fermentada**. Tabaco escuro sem filtro, nicotina 3. |
| Semente de milho (`tbx_corn_seed`) | 20 | Vai na hidroponia. Cresce em ~3 noites, resistente (traços *Hardy* e *Bountiful*). A colheita dá ~3 espigas, ~3 maços de palha e 1–2 sementes. |
| Palha de milho seca (`tbx_corn_husks`) | 12 | Maço com 4 palhas. Arraste uma folha curada ou fermentada para cima do maço (ou selecione o maço e clique na folha). |
| Paieiros (`tbx_husk_cigarettes`) | 45 | Palha + folha. Nicotina 3. |

Os cigarros são do tipo `SUBSTANCE`: os clientes que compram substâncias (os mesmos dos maços do jogo) compram. Dá para fumar pelo menu do item (*Consume*), mas, como no jogo base, só com o perk *Nicotine Addiction*. Fumar zera a abstinência por mais noites quanto maior a nicotina (o Hemingway do jogo tem 3).

### Milho e pipoca
| Item | Valor | Como funciona |
|---|---|---|
| Espiga de milho (`tbx_corn_ear`) | 8 | Comida com 180 kcal: os animais comem da jaula ou do *Livestock Feed Dispenser*, e os clientes de comida compram. **Activate** no menu dela debulha o milho. |
| Grãos de milho (`tbx_corn_kernels`) | 7 | Também é comida para os animais (160 kcal). Arraste os grãos para cima de uma garrafa vazia: a *Empty Beer Bottle* ou uma garrafa de água sem água (*Micro*, *Small*, *Standard*, *Large* ou *Spring Water*). |
| Garrafa de grãos (`tbx_kernel_bottle`) | 12 | Coloque no slot de recipiente da **Heating Plate** e ligue a placa: em ~20 s (fogo baixo) ou ~7 s (alto) os grãos estouram e ela vira uma garrafa de pipoca, ali mesmo no slot. Deixada ligada à noite, amanhece pronta. Não gasta energia, como a placa do jogo. |
| Garrafa de pipoca (`tbx_popcorn_bottle`) | 26 | Petisco (`TREAT` + `FOOD`, 300 kcal) para vender como está, ou **Activate** para despejar numa caixa de pipoca e receber a mesma garrafa de volta. |
| Pipoca (`tbx_popcorn`) | 22 | A caixa que sai da garrafa. `TREAT` + `FOOD`, 300 kcal. |

### Charutos
| Item | Valor | Como funciona |
|---|---|---|
| Molde de charuto (`tbx_cigar_mold`) | 120 | Funciona como a garrafa de vinho do jogo: abre uma janela com espaço para 3 folhas curadas e o botão **Roll Cigar**. Coloque as folhas (ou arraste-as para cima do molde fechado) e aperte o botão: as 3 folhas viram um charuto, que aparece dentro do próprio molde. A dica do molde mostra quantas folhas ele tem. |
| Charuto (`tbx_cigar`) | 110 | 3 folhas quaisquer (com pelo menos uma não fermentada). Nicotina 4. Envelhece: **+3 de valor por dia**. |
| Charuto cubano (`tbx_cuban_cigar`) | 190 | 3 folhas **fermentadas**. Nicotina 5. Envelhece: **+5 de valor por dia**. |

Os charutos são `SUBSTANCE` e `LUXURY_ITEM`, então quem compra artigos de luxo também se interessa. O envelhecimento é o mesmo sistema do vinho do jogo (`AgableHelper`): todo charuto do jogador ganha 1 dia por noite, e o AgeWell ligado acrescenta mais. A dica mostra *Age: N Days*.

### Falsificação
| Item | Valor | Como funciona |
|---|---|---|
| Caixa Hemingway impressa (`tbx_counterfeit_box`) | 6 | Caixa vazia e falsa. Arraste um maço de cigarros enrolados ou cubanos para cima dela (ou selecione a caixa e clique no maço): os dois viram um *Pack of Hemingway Cigarettes (Counterfeit)*, o maço falsificado do próprio jogo (o mesmo que alguns vendedores trazem). Aparece como falsificado, vale 50 e tem os defeitos visuais de um falso; como não finge ser genuíno, não há risco de ser pego. |
| Chip da impressora 3D (`tbx_printer_chip_box`) | 250 | Chip normal da Impressora 3D do jogo: imprime 4 caixas falsas por filamento, em uma noite. |

### Onde comprar
Nada é comprado pelo telefone: os vendedores do próprio jogo trazem os itens do mod junto com o estoque deles.

| Vendedor | Quando aparece | O que traz do mod |
|---|---|---|
| **Retired Farmer** (*Agricultor jubilado*) | 1 vez por semana (começo como Farmer ou contato desbloqueado no jogo base) | Sempre: 2 sementes de tabaco, 1 de milho e 2 sedas |
| **Hydroponic Farmer** (*Especialista en hidroponía*) | Vendedor aleatório | Chances: sementes de tabaco (60%) e de milho (40%), seda (50%), palha de milho (35%), 2–3 folhas verdes (35%), 2–3 espigas (35%), molde de charuto (15%) |
| **Farmer** dos eventos e o fazendeiro das caixas de nutrifruta | Aleatório | Chances: folhas verdes, palha de milho, espigas, semente de tabaco |
| **Shady Farmer** (*Agricultor sospechoso*) | Caminho do químico, 2 vezes por semana | Chances: folhas fermentadas (50%), folhas curadas (30%), molde de charuto (20%) |
| **Retired Gunsmith** | 1 vez por semana (começo como Gunsmith ou contato desbloqueado) | Sempre: o chip da impressora 3D das caixas Hemingway falsas |

O balcão do Retired Farmer e o do Retired Gunsmith já lotam com o estoque do jogo base; os itens do mod entram primeiro (ocupam só 5 células e 1 célula) para não serem descartados por falta de espaço. As sementes também voltam da colheita (1–2 por planta).

Até a 1.3.0 os itens vinham de contatos no Wild Network; eles saíram na 1.4.0. Saves que compraram esses contatos continuam funcionando: o jogo ignora entradas que nenhum mod define.

## Ativar
- **Steam Workshop:** inscreva-se e, no jogo, abra **Mods** → selecione *Tobacco Expansion* em INACTIVE → **Activate** → reinicie o jogo.
- **Manual:** coloque a pasta do mod em `<jogo>\Mods\TobaccoExpansion` e ative do mesmo jeito.

Se desligar o mod, não salve nessa sessão: o jogo troca os itens do mod por itens provisórios.

## Testar rápido
1. Crie um arquivo vazio `dev.txt` ao lado de `Probably Stolen.exe`. Isso liga as ferramentas de dev do próprio jogo (F9 = painel, F8 = console).
2. Dentro de um save, aperte **F9** → aba **Spawn** (tudo chega no balcão de trás, já seu):
   - *Tobacco: starter kit*: 3 sementes + 2 sedas
   - *Tobacco: 4 cured leaves*: para testar a seda direto
   - *Tobacco: cure all leaves now*: pula as 2 noites de cura
   - *Tobacco: counterfeit kit*: chip, 2 filamentos, 2 caixas falsas e 2 maços de cigarros
   - *Tobacco: cigar & corn kit*: molde, 3 folhas curadas, 3 fermentadas, 1 seda, 3 sementes de milho, 1 maço de palha, 3 espigas e 1 garrafa de água vazia (para a pipoca)
   - *Tobacco: ferment all cured leaves now*: fermenta na hora todas as folhas curadas
3. Apague o `dev.txt` quando terminar.

Log: `%USERPROFILE%\AppData\LocalLow\Questing Goose Studio\Probably Stolen\Player.log`. Procure por `[Tobacco Expansion]` e `[ModLoader]`.

## Compilar
Requer o .NET SDK 6 ou mais novo. Na pasta do projeto:

```
dotnet build -c Release
```

O projeto compila contra as DLLs do jogo e copia o mod pronto para `<jogo>\Mods\TobaccoExpansion` ao final. O caminho do jogo padrão é `D:\SteamLibrary\steamapps\common\Probably Stolen`. Se ele mudar, rode:

```
dotnet build -c Release -p:GamePath="E:\Jogos\Probably Stolen"
```

Feche o jogo antes de compilar (ele trava a DLL enquanto roda). Para refazer os sprites e as imagens de preview: `python art/make_sprites.py` (precisa do Pillow).

## Estrutura

```
manifest.xml                  ID, DLL e capabilities (nenhuma)
preview.png                   imagem na tela de Mods do jogo (640x360)
src/TobaccoMod.cs             ponto de entrada (IMod): registra tudo em OnEnable
src/TobaccoIds.cs             todos os ids de itens, sprites e tags
src/TobaccoPlant.cs           a planta de tabaco (PlantRegistry) e a colheita
src/CornPlant.cs              a planta de milho e a colheita de palha
src/TobaccoItems.cs           fábricas dos 18 itens (ModItemDirectory)
src/TobaccoCuring.cs          estágios da folha: verde, curada, fermentada
src/TobaccoAgeWell.cs         cura, fermentação e envelhecimento dentro do AgeWell
src/TobaccoRolling.cs         seda e palha de milho usadas numa folha
src/TobaccoCigars.cs          molde de charuto (janela com o botão) e envelhecimento dos charutos
src/TobaccoPopcorn.cs         debulhar, encher a garrafa, pipoca na Heating Plate
src/TobaccoCounterfeit.cs     chip da impressora 3D e embalagem falsa de Hemingway
src/TobaccoSellers.cs         o que cada vendedor do jogo traz do mod
src/TobaccoTooltips.cs        linhas extras nas dicas dos itens
src/TobaccoAssets.cs          acesso aos sprites carregados de Textures/Items
src/TobaccoDebug.cs           botões do painel F9
src/Patches/AgeWellPatch.cs   liga o AgeWell ao mod
src/Patches/HydroponicPlantSpritePatch.cs   mostra o tabaco e o milho crescendo na hidroponia
src/Patches/SellerStockPatch.cs   liga os vendedores do jogo ao TobaccoSellers
src/Patches/HeatingPlatePatch.cs  liga a Heating Plate ao TobaccoPopcorn
Textures/Items/*.png          sprites (grade de 16 px)
Localization/en.csv, es.csv   textos
art/make_sprites.py           gera os sprites e as duas imagens de preview
workshop/                     página da Workshop (descrição, nota de versão, imagem, configuração do uploader)
tools/WorkshopUploader/       o uploader da Steam Workshop
```

## Como funciona por dentro
O que dá para aproveitar do sistema de mods oficial (lido do `Assembly-CSharp.dll` da versão 0.46D):

- **Loader**: carrega as DLLs listadas no manifest, aplica sozinho o `PatchAll` do Harmony (id `mod.<ID>`) e chama `Init` e `OnEnable` no menu principal, antes de carregar `Textures/` e `Localization/`. Você não cria a instância do Harmony.
- **Plantas** são só dados: `PlantRegistry.Add(new PlantDefinition(...))`. A máquina, o Plant Analyser e a genética leem tudo dali.
- **Itens**: `ModHook.OnModItemDirectoryInit` → `directory.Add(id, fábrica)`. A fábrica também roda quando o jogo carrega um save (e depois ele restaura as tags, o nome, o sprite e o valor salvos). Por isso a folha curada e a fermentada são o mesmo item com tags, e o molde guarda as folhas carregadas em duas tags.
- **Sprites**: `Textures/Items/*.png` vira `GameItem.SetSpriteAndShapeFromMod(modId, nome)`. O formato no inventário sai do alfa no centro de cada célula de 16 px; os pixels "vazios" usam alfa 3 (igual aos atlas do jogo) para o item ocupar o retângulo todo (o charuto ocupa 3×1).
- **Plantas na hidroponia**: a hidroponia desenha a planta pegando `"<id da colheita>_p"` do atlas fixo `Items/items_hydroponic_plant`. O postfix em `RenderHandler.LoadFromAtlasRaw` devolve o nosso PNG quando essa busca vem vazia.
- **Cura e envelhecimento natural**: `onCycleEndSlotItemFunc` roda para todo item do jogador no fim de cada noite.
- **AgeWell**: um postfix em `MachineWineRack.AgeWell()` (a fábrica da máquina, que também roda ao carregar um save) embrulha três delegates da máquina recém-criada: o filtro da prateleira (`mayInventoryAddItemFunc`), o ciclo noturno (`onCycleEndSlotItemFunc`) e os sprites da prateleira (`getItemSpriteModifierForItemFunc`). O código do jogo roda primeiro; o mod só acrescenta a parte do tabaco. Os dias por noite vêm de `MachineWineRack.GetAgingDays`, a mesma conta do vinho.
- **Charutos**: usam o `AgableHelper` do jogo (o mesmo do vinho): tag de idade e valor por dia. As linhas de idade na dica são as do próprio jogo.
- **Molde de charuto**: é um contêiner como a garrafa de vinho do jogo, montado com as mesmas peças (`MachineHelper.CreateMachineryWindow`, uma grade e um `MachineryButton`). O save do jogo guarda o que está dentro de qualquer janela de item, então as folhas no molde sobrevivem ao save sem código extra.
- **Milho e pipoca**: a espiga e os grãos são comida (`FoodItemHelper.InitFoodItem`): só por ter calorias, os animais comem (na jaula ou no dispensador de ração) e os clientes de comida compram. Debulhar e despejar usam o "Activate" do item (`onActivateSlotItemFunc`). Encher a garrafa é um "usar em" do lado dos grãos: as garrafas de água do jogo só têm regras de despejar quando são elas que são usadas, então soltar os grãos em cima delas funciona sem patch. A garrafa original fica guardada numa tag de texto e volta quando a pipoca é despejada. A pipoca usa um postfix em `MachineHeatingPlate.HeatingPlate()`: o slot da placa passa a aceitar a garrafa de grãos, e o tique de cada segundo da placa (que o jogo também roda 360 vezes à noite) a estoura quando a placa está ligada. Cuidado ao gravar o progresso: `GetTagReadonly` lê a cópia validada das tags, então `ModifyTag(..., skipValidate: true)` nunca é lido de volta (foi o bug da 1.5.0).
- **Seda, palha e caixa**: seguem o padrão "usar em" do jogo (`maySelect/canSelect/mayThisTarget/canThisTarget/onItemTarget`), igual às rações de água. O **Equip** do menu mantém o item na mão depois de cada uso. Arrastar também funciona: o jogo trata soltar um item em cima de outro como "o item arrastado é usado no de baixo", então a caixa, a seda, a palha e o molde também têm as checagens do lado do alvo (`mayItemTargetThis/canItemTargetThis/onItemTargetThis`), como as garrafas de vinho do jogo.
- **Falsificação**: os chips da Impressora 3D são só dados (`PRINTER_CHIP_TAG`, material exigido e item alvo), então o chip do mod roda na impressora do jogo sem patch. A embalagem chama `PreBuiltItemHelper.CounterfeitCigarette()`, a função do jogo que cria o Hemingway falsificado já identificado (nome com "(Counterfeit)", valor 50, defeitos visuais).
- **Vendedores**: cada vendedor é criado por uma função do jogo (`StoreClientListSpec.CreateRetiredFarmer` etc.) e põe o estoque no balcão na ação final do diálogo de entrada (`PlayerStore.AddDirectSellingItemToTable`). Um postfix em cada função embrulha essa ação final para acrescentar os itens do mod, antes ou depois do estoque do jogo.
- **Sem capabilities**: o scanner do jogo só pede permissão para arquivos, rede, reflexão etc. Patch Harmony em código do jogo não precisa.
- **ID do mod**: `tobacco_expansion` é definitivo. Os saves guardam os itens pelos ids `tbx_`, não pelo ID do mod, mas a ativação e a aprovação de cada jogador usam o ID; mudá-lo obrigaria todo mundo a ativar e aprovar o mod de novo.

## Publicar na Steam Workshop
O jogo não tem uploader, e o scanner de mods recusa mods que publicam na Workshop. Por isso `tools/WorkshopUploader` é um uploader separado: ele usa o app da Steam já aberto e logado, pela própria `steam_api64.dll` do jogo, e nunca mexe em senha.

1. Compile: `dotnet build -c Release tools/WorkshopUploader` (sai em `tools/WorkshopUploader/bin/TobaccoWorkshopUploader.exe`, .NET Framework 4.7.2, que já vem no Windows 10 e 11).
2. Crie uma pasta ao lado da pasta `Mods` do jogo (por exemplo `<jogo>\Tobacco Expansion Workshop`) com:
   - `TobaccoWorkshopUploader.exe` e o `.exe.config`
   - `steam_api64.dll`, copiada de `<jogo>\Probably Stolen_Data\Plugins\x86_64`
   - tudo de `workshop/`: `workshop.cfg`, `description.txt`, `changenote.txt`, `preview.png`, `READ ME.txt`
3. Rode o exe com a Steam aberta. A primeira vez cria o item (privado), guarda o id em `published_id.txt` e envia `..\Mods\TobaccoExpansion`. As próximas enviam atualizações do mesmo item. Detalhes em `workshop/READ ME.txt`.

## Ideias para a próxima versão
- Caixas de charuto (de cedro) para vender charutos em lote, com o envelhecimento acontecendo dentro.
- Pipoca com sabores (manteiga, caramelo) e um carrinho de pipoca como máquina.
- Caixas falsas melhores com módulos de qualidade na impressora (menos defeitos visuais).
- Fumo de corda: folhas fermentadas torcidas em rolo, vendidas por pedaço.
- Cenário inicial "Tabaqueiro" (`ModHelper.AddStartingScenario`).
- Traço de nicotina para o DNA Manipulator.

## Licença
[MIT](LICENSE). Probably Stolen e seus arquivos pertencem à Questing Goose Studio; este repositório não contém nenhum arquivo do jogo.
