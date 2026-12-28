## Novidades — a pasta do app só aceita administrador

**A pasta do app agora só aceita gravação de administrador.** O app abre como
administrador junto com o Windows. Instalado fora do disco do Windows (em
`E:\Program Files`, por exemplo), a pasta dele aceitava gravação de qualquer
programa. Agora o instalador fecha a pasta: só administrador grava, os outros
leem e abrem. Vale também para quem já tem o app, na próxima atualização.

**Fora do disco do Windows, a proteção ainda não é completa.** O instalador não
mexe nas pastas de cima, que têm outros programas: ali, um programa comum ainda
pode trocar a pasta inteira por outra. Para a pasta ficar protegida por
completo, desinstale e instale de novo em Arquivos de Programas do disco do
Windows (normalmente `C:`). Só atualizar não muda o app de lugar.

**O app avisa se a pasta estiver aberta.** O aviso aparece na lateral e diz o que
fazer. Ele também aparece quando a pasta do app está fechada, mas uma pasta de
cima pode ser trocada.

**A DLL da Corsair é conferida toda vez.** O app só carrega a DLL das luzes se
ela tiver a assinatura digital da Corsair. Se a conferência falhar, a página
TRANAL INTEGRAÇÃO diz o motivo e oferece baixar a oficial de novo.

**"Restaurar originais" não perde mais o valor original.** Se um ajuste do
Windows não voltar, o valor continua guardado e o app diz qual foi, para você
tentar de novo. O botão também não apaga mais a cópia dos serviços suspensos.

**O instalador do driver fica em pasta fechada.** O arquivo baixado da NVIDIA ou
da AMD não pode ser trocado entre a conferência da assinatura e a abertura.

## Novidades — atalho à sua escolha, timings na tela e o PawnIO travado

**Você escolhe o atalho do monitor.** O Ctrl + Shift + O é o mesmo atalho do
painel de métricas do AMD Software, e quem abre primeiro fica com ele. Na
página MONITOR, clique no botão do atalho e aperte a combinação que quiser
(Ctrl, Alt ou Win junto com uma letra, um número ou F1 a F24). Se outro
programa já usar a combinação, a página avisa e o atalho anterior continua.

**Os timings da memória aparecem nas informações do sistema.** A linha
"Timings" dizia "o Windows não expõe, veja no CPU-Z". O app já lia esses
números na página TRANAL MEMÓRIA, direto do controlador de memória: agora a
linha mostra o CL e os tempos principais que estão valendo.

**O PawnIO travado é reconhecido e consertado.** Quando o driver fica
instalado mas sem responder (acontece quando a desinstalação dele é
interrompida por outro programa que o usava, como o OpenRGB), o app dizia "o
driver não respondeu" ou "não está instalado". Agora ele diz que o driver
travou, e o CORRIGIR reinicia o driver sem reiniciar o PC. Se o driver voltar
sozinho, a temperatura da CPU volta sem fechar o app.

## Novidades — o monitor mostra o que você escolhe, e o instalador traz o PawnIO

**O monitor juntou de verdade o painel e o overlay.** O painel do desktop
mostrava sempre as mesmas quatro linhas (CPU, GPU, RAM e ventoinha) e ignorava
o "O que mostrar". Agora ele mostra o que você marcou, igual ao overlay do
jogo. A ventoinha do sistema virou uma opção da lista, e quem já tinha
escolhas gravadas ganha a ventoinha marcada uma vez, para ela não sumir do
painel na atualização (dá para desmarcar, e ela não volta). No desktop o FPS só
aparece quando um programa está desenhando quadros na frente; sem ele e sem
nada mais marcado, o painel diz que está aguardando um jogo. Durante um
benchmark, o monitor mostra "—" em vez de números parados.

**Tamanho e posição valem no desktop também.** O tamanho (pequeno, médio,
grande) muda o painel na hora. Clicar num canto leva o painel para lá; você
ainda pode arrastar, e clicar de novo no canto traz ele de volta. No jogo, o
overlay fica no mesmo canto.

**O atalho é Ctrl + Shift + O, com a letra O.** O zero não liga o monitor. A
página agora diz isso, e se outro programa já usar o atalho, o motivo fica no
diário.

**O instalador já instala o driver PawnIO.** Num PC sem o driver, o
`TranalSentinel-Setup.exe` instala o PawnIO junto (o instalador oficial do
autor, conferido pela assinatura), e a temperatura e o consumo da CPU já
aparecem na primeira abertura. Se o driver já estiver instalado, nada muda. Ao
desinstalar o TRANAL SENTINEL, o PawnIO fica, porque outros programas usam o
mesmo driver.

## Correção — o aviso da CPU não aparece mais na abertura

Ao abrir o app, o menu mostrava **"Sem temperatura e consumo da CPU — O driver
não respondeu"**, com a tela inteira em "—", e o aviso só sumia quando a
primeira leitura chegava. O driver não tinha falhado: a primeira leitura ainda
não tinha chegado. A espera do aviso agora começa quando a coleta é aberta, e
não quando ela termina de abrir. O app só acusa o driver se nenhuma leitura
chegar em 45 s, ou se a temperatura da CPU não vier 15 s depois da primeira
leitura.

## Novidades — um monitor só, alertas legíveis

**Painel flutuante e overlay viraram uma coisa só.** Antes eram dois
interruptores mandando na mesma janela, e ligar um desligava o outro. Agora a
página MONITOR tem só **Mostrar o monitor** (e o atalho **Ctrl + Shift + O**
continua ligando e desligando). No desktop ele é o painel pequeno com CPU, GPU,
RAM e ventoinha, que você arrasta e fecha no ×. Quando um jogo em tela cheia
ou sem bordas fica na frente, o painel vira sozinho o overlay de FPS no canto
escolhido, e aí não dá para arrastar nem fechar, para não atrapalhar a
partida. Saiu do jogo, ele volta a ser o painel, no lugar onde estava. Jogo em
janela não vira overlay: navegador e player de vídeo também desenham quadros.

**Os alertas voltaram a ser legíveis.** Nas regras de alerta, o sensor, a
operação e a severidade apareciam em preto no fundo preto, com um quadradinho
no lugar da seta. A lista suspensa agora usa a cor do tema.

**A vigia de tecla presa saiu.** O cartão da página Diagnóstico e o gancho de
teclado foram retirados: o app não olha mais o teclado.

## Novidades da v0.37 — um instalador só (Inno Setup)

**Baixe só o `TranalSentinel-Setup.exe`.** O instalador próprio em C#
(`TranalSetup.exe`) saiu: o instalador agora é o do Inno Setup, um arquivo único
com o app dentro, o mesmo padrão de todo app Tranal. A pasta padrão continua
`Program Files\Tranal Group\Tranal Sentinel`, e ele cria o atalho do menu
Iniciar, o da área de trabalho (opcional) e a tarefa de abrir junto com o
Windows sem pedir UAC — que sai junto na desinstalação.

**A atualização é o instalador.** Ao clicar em ATUALIZAR, o app baixa o
`TranalSentinel-Setup.exe` da versão nova, roda em modo silencioso e fecha; o
instalador troca os arquivos e abre o app de novo. Configurações e histórico
não são tocados.

**Quem tinha o instalador antigo é migrado.** A instalação feita pelo
`TranalSetup.exe` (em qualquer pasta, inclusive em outro disco) sai limpa na
primeira atualização: a pasta velha, os atalhos e a entrada de desinstalação
antigos são removidos depois que a instalação nova está no lugar, e a tarefa de
iniciar com o Windows passa a apontar para o executável novo. Quem tinha o app
em `E:\Program Files\Tranal Sentinel` passa para
`E:\Program Files\Tranal Group\Tranal Sentinel` — o disco que você escolheu
é mantido.

A escolha de abrir junto com o Windows é mantida na atualização: quem tinha
desligado continua desligado.

**Quem usa o `.exe` portátil:** o botão ATUALIZAR agora instala o app (em
`Program Files\Tranal Group\Tranal Sentinel`). A cópia portátil fica onde
estava; apague-a depois, se não quiser duas.

## Novidades da v0.36.2 — o instalador mora no Tranal Group

**A pasta padrão agora é `Program Files\Tranal Group\Tranal Sentinel`**, a
mesma pasta do grupo onde fica o Tranal Uninstaller Pro: todo app Tranal mora
junto. Quem já tem o app em `Program Files\Tranal Sentinel` recebe a
instalação movida para o lugar novo ao atualizar — a pasta velha sai depois que
a nova está pronta, e o atalho e a tarefa de iniciar com o Windows passam a
apontar para o executável novo.

**O `.zip` da release é o pacote completo.** O instalador baixado sozinho não
tinha o que instalar ("payload incompleto"); agora o `TranalSentinel.zip` traz o
`TranalSetup.exe` junto do app. Extraia o `.zip` inteiro e abra o instalador.

## Novidades da v0.36 — metade da memória

Medido em 20/11/2026, com o app aberto na tela, nas mesmas condições antes e
depois: o TRANAL SENTINEL (os dois processos, como o Gerenciador de Tarefas
mostra) caiu de **~175 MB para ~80–100 MB**. Nenhuma função saiu.

**A interface é desenhada por software.** A renderização por placa de vídeo do
WPF carregava o driver de vídeo dentro do processo do app, e só isso custava
~80 MB. A interface do app não tem efeito nem animação, e por software ela
desenha igual. Os benchmarks de GPU não mudam: eles desenham na própria
janela Direct3D. Se em algum PC a tela ficar lenta, a opção
`AceleracaoGrafica` no `settings.json` volta ao modo antigo.

**A leitura dos sensores parou de deixar lixo.** A cada leitura, o JSON dos
sensores (~120 KB) virava uma string gigante que só era limpa na coleta
completa: chegavam a ficar ~95 delas paradas (~11 MB). Agora ele é lido e
gravado direto do arquivo — e o coletor só grava a leitura quando ela é nova
(antes, regravava a mesma duas ou três vezes).

**O coletor de sensores ficou mais leve.** Ele sobe sem carregar o WPF (não
abre janela nenhuma) e com o runtime ajustado para um processo pequeno:
de ~32 MB para ~19 MB. O processo principal fica com o runtime padrão, para
as notas do TRANAL BENCH não mudarem.

## Novidades da v0.34 — a rolagem do navegador e o Alt+Tab voltaram

Duas queixas do dono, diagnosticadas **por medição** no PC dele em 17/11/2026: a
roda do mouse não rolava a página no Opera e no Claude, e o Alt+Tab trocava de
janela sem desenhar o switcher. As duas causas eram do **Windows**, não do
TRANAL SENTINEL — e agora os dois ajustes estão dentro do app, com o valor
original guardado para desfazer.

**Novo · TRANAL OTIMIZA · Rolagem do navegador**
O Windows guarda quantas linhas a roda do mouse rola por entalhe. Quando esse
valor está em **0**, o navegador (Chrome, Edge, Opera) multiplica o
movimento da roda por zero — e a página **não rola**. Os aplicativos do Windows
usam o padrão próprio e continuam rolando: foi esse contraste que isolou a
causa. O TRANAL SENTINEL mede esse valor, avisa se estiver quebrado e conserta
(3 linhas e 3 caracteres por entalhe).

**Novo · TRANAL OTIMIZA · Alt+Tab do Windows 11**
Nas versões 25H2 e mais novas, a Microsoft removeu a tela clássica do Alt+Tab.
Com a opção antiga ligada, o Windows troca de janela **sem desenhar nada**. O
app confere a opção, avisa e liga o switcher moderno. Ele **não reinicia o
Explorer sozinho** — reiniciar fecha as pastas que o dono tem aberta —: grava
o valor e diz o que fazer.

**Novo · Hover em toda a tela**
Passe o mouse sobre qualquer botão, item de menu, aba, campo, tabela ou
cabeçalho de coluna: o app explica **o que aquele item analisa, o que faz e o
que você ganha com ele**. São **266 ToolTips** (antes eram 12), escritos a
partir do código que realmente roda atrás de cada elemento.

**Novo · Tutorial do app**
`TUTORIAL.md` na raiz do repositório: o que cada aba faz, por que existe e o
que muda para quem usa.

**Corrigido · O CI passou a rodar os testes do instalador**
O workflow rodava só a suíte do app: os **84 testes do instalador** nunca eram
executados, e um instalador quebrado passava e chegava na release. Agora as
duas suítes rodam.

**Corrigido · Todo `catch` vazio agora diz por que é seguro**
A regra do repo já proibia `catch` vazio sem comentário — e havia **167**
deles. Todos receberam um comentário específico daquele ponto. A mudança é só
comentário: o fluxo de código é idêntico ao anterior.

**Medido · O custo do app**
Medido no PC do dono em 17/11/2026, com o app e o coletor de sensores rodando:
**414 MB de RAM** (306 MB do app + 108 MB do coletor) e **2,8% de um núcleo**
com a janela aberta — **0,26% da máquina** (16 núcleos). Com a janela
minimizada, o custo cai para 1,4%.

A **Visão geral** (a página inicial) foi medida por dentro do app: 3,5 ms a
5,5 ms por atualização, a **0,5 atualização por segundo** (o PC roda no perfil
Equilibrado, que lê os sensores a cada 2 s). O desenho do gráfico agora faz
**uma varredura só**, sem o array por amostra que o LINQ alocava: de
**5,48 ms para 4,18 ms** (−24%) e de **4,41 ms para 3,25 ms** (−26%), medido
com o mesmo instrumento nas duas condições.

A medição mostrou com clareza que **o gráfico não era o gargalo**: metade do
custo do app é a janela sendo desenhada, e o resto é a leitura do hardware. A
alavanca para isso o dono já tem — o **perfil de recursos** (Completo 1 s,
Equilibrado 2 s, Economia 5 s) muda o relógio da leitura.

Co-Authored-By: Claude Opus 4.8 (1M context) <noreply@anthropic.com>


## Novidades da v0.33 — a vigia de tecla presa não deixa o dono sem mouse

Corrigido no TRANAL SENTINEL: depois de **soltar** uma tecla presa, a vigia
esperava **5 minutos** antes de tratar um novo travamento da mesma família
(Shift, Ctrl, Alt, Win) — e esse silêncio era **sem aviso nenhum**: o mouse
continuava com o Shift grudado e o app não dizia nada.

Medido no PC do dono em 16/11/2026, com a v0.32.0 instalada: a primeira
travada foi solta em 30 s; a segunda travada, logo depois, ficou 5 minutos
sem tratamento nenhum.

- **A espera de 1 min vale só para as tentativas que não deram certo** (quando
  o "soltar" não limpa o estado ou dá erro): é o que impede o app de injetar
  "soltar" a cada 5 segundos enquanto a tecla continua presa.
- **A espera não segura mais 5 minutos**: ela existia para não martelar a
  tecla (o teto de 3 avisos já segura o spam do aviso). Deixada em 5 min,
  uma tentativa que falhou prendia o mouse do dono por 5 min — a mesma coisa
  que a v0.33 veio para tirar. Agora é 1 minuto.
- **Quando a tecla é solta de verdade, a família fica sem pendência**: um novo
  travamento é tratado no tempo normal (30 s de tecla caída), e o dono é
  avisado (com o teto de avisos da família: 3 por família em 15 minutos).
- **A espera acaba com o episódio**: se a tecla sobe (o travamento acabou) e
  ela trava de novo, o app trata sem esperar o minuto de espera.
- **O aviso na tela tem teto (3 por família) e o diário não**: o app continua
  soltando a tecla e continua registrando o que aconteceu — o que cala é o
  aviso, para não virar um aviso a cada 35 segundos.

## Novidades da v0.32 — a vigia de tecla presa

O TRANAL SENTINEL ganhou uma vigia que pega a **tecla que fica presa**:
aqueles casos em que o Windows continua achando que Shift, Ctrl, Alt ou Win
está pressionado depois que o dono solta — e o clique começa a valer como
clique com a tecla, o arrastar copia em vez de mover, o navegador faz o que
não foi pedido.

**Novo · vigia de tecla presa**
- Quando a situação aparece, o app **solta a tecla** (injeta o "soltar" que
  o Windows faria quando o dedo levanta), **avisa** o dono e **registra no
  diário** o que aconteceu. O aviso na tela tem teto (3 por família, para não virar spam); o diário registra toda tentativa, sem teto.
- O reconhecimento é pelo **silêncio do teclado**: quem segura uma tecla de
  verdade continua mandando repetição; a tecla presa não manda evento
  nenhum. Só corrige com as três condições ao mesmo tempo — tecla caída
  há 30 segundos, teclado em silêncio há 30 segundos e repetição
  automática do Windows ligada. Sem essa última, segurar a tecla de verdade
  também não gera evento: o app não teria como distinguir as duas situações, e
  por isso se cala.
- Antes de soltar, o app **prova que o gancho de teclado está vivo** (o
  Windows pode matar um gancho em silêncio quando o PC trava). Se a prova
  falha, ele **conserta o gancho e não solta nada** — soltar a tecla que o
  dono está segurando seria pior do que a tecla presa.
- O aviso diz **qual** tecla ficou presa ("Shift direito") e o tempo é um
  piso: "pressionada há pelo menos N s", porque o app só começa a vigiar
  depois que a tecla ficou presa.
- O dono pode **desligar** a correção automática no cartão "Vigia de tecla
  presa", na página do TRANAL SAÚDE. Desligada, o app **não fica nem com o
  gancho de teclado instalado** — ele deixa de olhar o teclado.
- O app só age com a **repetição automática do teclado ligada** (Configurações
  do Windows). É ela que separa "preso" de "segurando": sem repetição, quem
  segura uma tecla também não gera evento, e o app não teria como soltar a
  tecla presa sem soltar a tecla que o dono está segurando.
- O app não guarda o que foi digitado: o gancho de teclado só anota o
  instante do último evento.

**Correção (os testes que gravam no banco)**
- As datas dos testes do banco passaram a ser **relativas a hoje**. O banco poda
  o histórico velho assim que grava, e um teste com data fixa quebrava sozinho
  no dia em que a data passava do prazo — sem ninguém ter tocado no código.

## Novidades da v0.31 — o painel flutuante deixa os números do PC sempre à vista

O TRANAL SENTINEL ganhou um **painel flutuante**: uma janelinha que fica no
desktop com os números do PC sempre à vista, sem ocupar a janela principal.

**Novo · o painel flutuante**
- Quatro linhas, sempre na mesma ordem: **CPU** (temperatura e carga), **GPU**
  (temperatura e carga), **RAM** (o percentual em uso) e **ventoinha** (o nome
  e o RPM).
- Você **arrasta** o painel para onde quiser. A posição fica guardada: da
  próxima vez que o app abre, o painel aparece onde você deixou.
- O botão **×** só **esconde** o painel — o TRANAL SENTINEL continua rodando na
  bandeja, e é o "Sair" da bandeja que encerra tudo. Depois do "×" o painel
  **não volta sozinho** na próxima abertura: é só ligar de novo na aba
  **Painel** (a posição, essa, fica guardada).
- **Duplo clique** no painel abre a janela principal.
- A opção **Sempre no topo** deixa o painel acima das outras janelas (dá para
  desligar quando ele atrapalhar o jogo).
- Ele **não rouba o foco**: clicar no painel ou arrastá-lo não tira o foco do
  jogo nem ativa a janela dele. É o mesmo cuidado que o overlay do TRANAL
  SENTINEL já tinha.
- Durante as **cenas de benchmark** (a cena de GPU, a do OC, o bench de RT), o
  painel para de ler — o driver da GPU fica pausado para não engasgar a
  medição — e mostra **—** em vez do número de antes.
- O botão **VOLTAR PARA O CANTO** devolve o painel para o canto superior
  direito do monitor principal.
- Ele se liga na aba **Painel** (menu TRANAL ASSISTENTE) e se atualiza a cada
  meio segundo, com a mesma leitura que o overlay usa.
- O que não deu para ler aparece como **—**: nunca zero e nunca o número
  velho. A ventoinha mostrada é a que está **trabalhando** — a de maior RPM
  entre as que estão dando leitura.

**Correções (da refatoração do overlay, que agora usa o mesmo formatador do
resto do app)**
- A temperatura do overlay ganhou a **casa decimal**: 51,4 °C, e não 51 °C.
- O clock da GPU e o RPM da ventoinha da GPU ganharam o **ponto de milhar**:
  2.790 MHz e 1.407 RPM.
- O clock da CPU passou a sair em **gigahertz** (4,45 GHz). Antes ele dependia
  da cultura do Windows e saía de um jeito em cada PC.
- A memória passou a escrever gigabyte do **mesmo jeito** do resto do app:
  8,0 GB, e não 8 GB.
- O "—" do overlay ficou limpo: a parte que faltava saía como "— MHz", "— W"
  ou "— V"; agora é só "—".
- O prefixo **mem** do clock da memória voltou ao overlay: com os dois clocks
  ligados, o app mostrava dois "MHz" sem diferença entre eles.
- O **zero com sinal** ("-0", "-0,000") deixou de aparecer em qualquer número
  do app.

## Novidades da v0.30 — o TRANAL VENTOINHAS diz se a ventoinha está gasta

O TRANAL SENTINEL passa a acompanhar as **ventoinhas do PC**: o novo cartão
**TRANAL VENTOINHAS** mostra o RPM de cada uma, o maior RPM que ela já deu (o
**recorde**) e o veredito sobre o desgaste.

**Novo · a página TRANAL VENTOINHAS**
- O RPM de cada ventoinha da placa-mãe e da placa de vídeo, a temperatura de
  referência de cada uma (a da CPU para a ventoinha da placa-mãe, a da GPU
  para a da placa de vídeo) e o selo do veredito.
- O **recorde** de cada ventoinha, com o instante e a temperatura em que ele
  aconteceu — e o máximo do dia, com a quantidade de medições.
- O histórico **"RPM com o tempo"** dos últimos 30 dias, guardado no mesmo
  banco do resto do histórico do PC.

**Novo · a regra do desgaste (sem tabela de fabricante)**
- O app compara a ventoinha **com ela mesma**: o maior RPM que ela já deu
  (com a temperatura do mesmo instante) contra o RPM de agora. Não existe
  "RPM esperado" de catálogo no app — ele não inventa número que ninguém
  mediu.
- O sinal de degradação tem **três travas**, e as três moram no mesmo lugar:
  o RPM precisa estar **pelo menos 20% abaixo** do recorde, a temperatura de
  agora precisa ser **igual ou maior** que a do recorde, e a condição precisa
  valer **5 minutos seguidos**. Antes disso, o cartão diz **OBSERVANDO** e
  diz há quanto tempo a queda apareceu.
- Uma ventoinha que nunca passou de **300 RPM** não tem histórico que sustente
  um veredito: o cartão diz **SEM HISTÓRICO** e explica o porquê. E uma
  ventoinha sem leitura (o sensor que não devolve valor) não entra como
  "0 RPM" — não deu para ler é diferente de zero.
- A ventoinha também virou **regra de alerta**: na aba de alertas e na vigia da
  bandeja, dá para escolher "ventoinha" e o limite de RPM. A vigia só **avalia**
  a regra da ventoinha que está dando leitura — e a tela diz, para a que não
  está, que a regra não está vigiando nada.

**Correções (achadas rodando o app de verdade e nas revisões adversariais)**
- O limite de 20% calava **exatamente no limite**: a conta arredondava para
  baixo, e uma ventoinha 20% abaixo do recorde era dada como saudável.
- A trava dos 5 minutos podia ser furada por quem consumisse o veredito: ela
  foi para dentro do núcleo, junto com as outras regras.
- O cartão dizia **"sem temperatura de referência"** antes da primeira leitura
  do ciclo — quando o app ainda não tinha resolvido de onde vem a
  temperatura. Agora ele diz que a fonte **ainda não foi resolvida**.
- Um recorde novo lido sem temperatura **apagava** a temperatura que já tinha
  sido medida: o app voltava a "sem comparação" sem que nada estivesse errado
  com a ventoinha.
- O **agregado do dia** começava do zero quando o app era reaberto no mesmo
  dia, e a gravação seguinte reescrevia o dia pela metade. Medido no PC do
  dono em 09/11/2026: com a correção, o dia foi de 495 para 506 amostras na
  primeira gravação depois de reabrir o app — o histórico da manhã continua
  lá.
- A contagem das ventoinhas com recorde não aparecia em lugar nenhum: ela
  agora sai no **TRANAL SAÚDE** e no relatório da linha de comando.
- O histórico mostrava o identificador cru ("ITE IT8655E|Fan #1") quando o
  registro da ventoinha se perdia; agora mostra o nome do sensor.
- A regra de alerta da ventoinha era descrita na tela com o **identificador
  interno** ("ventoinha:ITE IT8655E|Fan #1") e com o limite sem unidade. Agora
  a tela mostra o **nome da ventoinha** e a unidade (RPM) — o mesmo texto que
  sai no aviso.
- O número do aviso e da descrição da regra passou a sair sempre do mesmo
  jeito (vírgula decimal), independente da cultura do Windows: o mesmo evento
  não pode aparecer escrito de dois modos em PCs diferentes.
- A queda de RPM que **já estava valendo quando o app subiu** é dita como
  tal: o app não sabe quando ela começou, e só confirma o desgaste depois de
  5 minutos de observação dele.
- O cartão do dia mostra agora a **temperatura do instante do máximo** (o
  RPM sozinho não conta a história inteira).
- A página de alertas explica que as **ventoinhas entram na lista** quando o
  sensor da placa-mãe ou da placa de vídeo começa a dar leitura.
- A poda do histórico diário guardava **31 dias** em vez de 30.
- A ventoinha que **parou de dar leitura** continuava valendo com o RPM velho:
  o cartão mostrava o número antigo como se fosse o de agora, o dia contava
  uma medição que não existiu e a regra de alerta disparava com o valor
  velho. Agora o cartão diz **SEM LEITURA** e diz quando foi a última medida
  boa, o dia não conta a medição que não existiu, a queda que estava sendo
  observada deixa de contar e a regra não avisa com o número de antes.
- Uma regra de alerta que aponta para uma ventoinha que **não está nesta
  máquina** (outro driver, outro nome de sensor, o arquivo de configuração
  copiado para outro PC) calava em silêncio, e a tela a descrevia como se
  estivesse valendo. Agora a tela diz que a regra **não está vigiando nada**.
- O agregado do dia contava **tiques do relógio** em vez de leituras: a janela
  redesenha a cada segundo e a coleta nem sempre chegou nesse meio tempo.
  Agora ele conta leitura.
- A falha de gravação do histórico das ventoinhas no fechamento da janela
  ficava só na memória do app. Agora ela aparece no **diário**.

## Novidades da v0.29 — o TRANAL REDE agora diz quanto cada programa usou a internet

O TRANAL SENTINEL passa a medir o **tráfego de internet por programa**: o
cartão **TRÁFEGO DE HOJE**, na aba Rede, diz quanto cada programa enviou e
recebeu pela rede, e o histórico dos últimos 30 dias fica guardado no mesmo
banco do resto do histórico do PC.

**Novo · o cartão do tráfego**
- O total do dia, o ranking dos programas (até 10), e o detalhamento de
  quanto cada um **recebeu** e quanto **enviou**.
- O seletor de **DIA** mostra os dias que têm histórico: o número de um dia
  que passou vem do banco, e o de hoje vem da medição que está rodando.
- O histórico fica **neste computador** e nada sai daqui.

**Novo · a medição (pelo próprio Windows)**
- A leitura é feita pela ETW do kernel — a mesma fonte que o Monitor de
  Recursos do Windows usa. O app **não ganha dependência nova**.
- Conta os bytes de cada pacote **TCP e UDP**, em **IPv4 e IPv6**, com o
  processo dono de cada pacote. Os processos do mesmo programa são somados
  pelo nome (o Chrome abre um processo por aba).
- Medido no PC do dono em 09/11/2026: **100 MB baixados (curl) apareceram como
  105.006.661 bytes** — a diferença de **+0,14%** são os cabeçalhos TCP/IP,
  que também são tráfego. O cartão diz isso na tela em vez de esconder.
- Quando a fila do Windows descarta algum pacote, o app **conta quantos
  foram** e avisa no cartão: o total é menor do que foi o real, e a tela
  diz isso.
- A ETW precisa de administrador. O TRANAL SENTINEL já pede administrador ao
  abrir — e, se um dia subir sem, o cartão explica o motivo em vez de
  mostrar um zero que parece "não teve tráfego".

**Correções (achadas olhando a tela e rodando o app de verdade)**
- O seletor de dia mostrava o registro inteiro (`OpcaoDia { Data = ... }`) em
  vez do dia. Isso valia também para a aba TRANAL USO e para a de alertas, que
  já estavam publicadas. O rótulo do dia agora mora em um lugar só, e as
  páginas falam do mesmo dia do mesmo jeito.
- Um programa que fechava no meio da medição derrubava o app (o nome do
  processo chegava vazio no ranking). Agora ele não derruba mais, e a
  medição continua.

## Novidades da v0.28 — o histórico do TRANAL SENTINEL agora mora num banco de verdade

Até a v0.27 o histórico (o que o PC estava fazendo e qual programa estava em
frente) era um arquivo CSV que o app só sabia acrescentar no fim. A partir de
agora ele mora num **banco SQLite de verdade**: consulta por período,
verificação de integridade e uma rotina de reparo.

**Novo · o banco de dados do histórico**
- Os sensores (uma amostra de 5 em 5 segundos) e as trocas de programa passam
  a ser gravados num banco SQLite, em
  `%LOCALAPPDATA%\TranalSentinel\historico\historico.db`.
- O app **não ganha dependência nenhuma**: o SQLite vem do próprio Windows
  (`winsqlite3.dll`), e o app chama a API C dele direto.
- Consultar o histórico por período virou uma consulta ao índice, e não uma
  varredura do arquivo inteiro: a aba TRANAL USO abre na hora.
- O que já existia em CSV (o log de sensores e o histórico de uso) foi
  importado na primeira vez que o banco foi aberto. **Os CSV antigos não foram
  apagados**: continuam no disco como cópia do histórico anterior.
- A importação não passa em silêncio: se a leitura do CSV parar no meio (o
  antivírus com o arquivo aberto, o disco cheio), o cartão do banco avisa que
  parte do histórico pode não ter entrado, e o app tenta de novo na abertura
  seguinte. O que não entrou não é dado como perdido em silêncio.
- O histórico do uso continua sendo apagado depois de 30 dias, e o dos sensores
  depois de 15.
- Pela linha de comando: `TranalSentinel.exe --banco` mostra o estado do
  banco (integridade, tamanho, quantas amostras e quantos registros de uso ele
  tem), e `--banco --reparar --confirmar` reconstrói o banco estragado. A
  confirmação é obrigatória: trocar o arquivo do histórico é decisão do
  usuário, e uma linha de comando digitada sem querer não pode tomar essa
  decisão. O reparo também exige o TRANAL SENTINEL fechado: com o programa
  aberto, o Windows segura o arquivo do banco e a troca não dá certo.

**Novo · verificação e reparo no TRANAL SAÚDE**
- O TRANAL SAÚDE ganhou o cartão **BANCO DE DADOS DO HISTÓRICO**: o estado do
  banco, o tamanho, quantas amostras e quantos registros de uso ele tem, e
  onde o arquivo está.
- O botão **VERIFICAR** confere a integridade na hora.
- A conferência é a **completa** (o arquivo inteiro, índices contra dados):
  a verificação rápida não enxerga um banco cujo índice ficou fora de
  sintonia com os registros, e esse banco passava por "íntegro" — e dizer
  que está tudo bem quando não está é o pior jeito de errar.
- O botão **REPARAR** reconstrói o banco com o que der para ler quando ele está
  estragado. O banco velho **não é apagado**: ele fica guardado como cópia
  datada na mesma pasta, e o botão **RESTAURAR CÓPIA** devolve ele — é o
  desfazer.
- Tudo que mexe no banco pede confirmação e fica registrado no diário.
- O reparo é honesto: quando não dá para ler nada do banco estragado, o
  relato diz que o banco novo começa vazio, e a cópia antiga continua no disco.
  E quando a contagem do banco velho não dá para fazer, o relato diz isso — em
  vez de dizer que não se perdeu nada.
- O banco reconstruído guarda a marca de "o CSV já entrou": sem ela, a próxima
  abertura importaria o histórico antigo de novo, por cima do que o reparo
  acabou de recuperar.

**O que continua igual**
- A aba TRANAL USO mostra as mesmas coisas (tempo de tela, sessões mais longas,
  quem fez o calor), e o "por que disparou" dos alertas continua usando o mesmo
  histórico.
- O app nunca fica sem funcionar por causa do banco: se ele não abre, a coleta
  continua, o diagnóstico continua, e a tela avisa que o histórico não está
  disponível.
- Nada sai do computador: o histórico continua sendo só números de sensor e o
  nome/título do programa que estava em frente.

## Novidades da v0.27 — o que ficou em frente na tela e por que cada alerta disparou

O app já sabia o que estava acontecendo na máquina (a temperatura, a carga, o
disco). Agora ele também guarda **quem estava em frente na tela**, e usa isso
para responder a duas perguntas que sempre sobraram: "quanto tempo eu passei
neste programa?" e "por que esse aviso disparou?".

**Novo · TRANAL USO (menu TRANAL ASSISTENTE)**
- TEMPO DE TELA: quanto tempo o app observou a tela no dia (em horas e
  minutos), o programa que está em frente agora (com o título da janela) e o
  ranking de tudo que ficou em frente, com o tempo de cada um e o percentual
  do total.
- SESSÕES MAIS LONGAS: as 5 sessões mais longas do dia, com programa, título
  da janela, hora de início e duração. A sessão é o período em que um mesmo
  programa ficou em frente, sem que outro programa tomasse a frente.
- QUEM FEZ O CALOR: o programa que estava em frente quando a CPU ficou mais
  quente, a temperatura máxima e o que fazer com isso. Sem histórico de
  sensores, o app diz que não sabe — número inventado é pior que número
  ausente.
- O seletor DIA troca o dia (hoje vem primeiro, e os dias com histórico
  embaixo) e o botão ATUALIZAR recarrega a página.
- O histórico fica em %AppData%\TranalSentinel\uso\, um arquivo por dia, e é
  apagado depois de 30 dias. O app anota só o nome do programa e o título da
  janela: nunca a imagem da tela, o conteúdo dos arquivos ou o que foi
  digitado. Nada sai do computador.
- O tempo só é contado de onde o app começou a observar até onde parou: as
  horas em que ele estava fechado (PC desligado, app fechado) não entram na
  conta. E o próprio TRANAL SENTINEL aparece na lista quando ele está em
  frente — o tempo em que você olha o monitor é dele.

**Novo · o "por que disparou" no TRANAL ALERTAS**
- Cada aviso ativo mostra agora por que disparou: o que os sensores faziam
  nos dois minutos antes de a condição começar (CPU a 81,5 °C, carga da CPU
  92 %) e qual programa estava em frente na hora.
- Quando o app não estava gravando sensores naquele momento, o aviso diz
  exatamente isso. O que o aviso mostra hoje não muda: a explicação vem
  embaixo, como uma linha a mais.

**O que continua igual**
- A regra do aviso é uma só (`RegraAlerta` + `SensorCatalogo` +
  `MonitorAlertas`): a tela, a vigia e o TRANAL SAÚDE usam a mesma. A
  explicação só consome o que o histórico já tem.
- A aba é somente leitura. O app não muda nada no sistema por causa dela.
- A regra que interpreta o histórico é função pura e tem teste próprio; a
  coleta é a parte que olha a tela e grava o arquivo. A tela só mostra.

---
## Novidades da v0.26 — comparar os benchmarks de um PC com o de outro

O TRANAL BENCH mostra o quanto a sua máquina é rápida. Agora dá para **comparar
com a de outra pessoa**: um arquivo leve leva os resultados (e a identificação
do PC) para o outro computador, e lá a tabela mostra os dois lado a lado.

**Novo · TRANAL COMPARAR (menu TRANAL DESEMPENHO)**
- EXPORTAR grava um arquivo `.tranalbench.json` com os resultados de
  benchmark da máquina e a identificação dela (CPU, placa de vídeo, memória,
  sistema). É um arquivo seu: nada sai do computador.
- IMPORTAR lê o arquivo de outro PC e compara com os resultados desta
  máquina, teste a teste.
- A tabela mostra a nota de cada lado, a diferença em porcentagem e o
  veredito ("mais rápido", "mais lento", "empate"). Compara o melhor
  resultado de cada teste, como o Cinebench faz.
- Quando as máquinas são diferentes (CPU, placa de vídeo, memória, sistema),
  o app avisa: a diferença de nota não é só de hardware.
- Os testes que existem em um dos PCs só (o outro não rodou aquele
  benchmark) são mostrados à parte, em vez de sumirem.
- Benchmark que falhou (nota zero) não vira "empate (0%)": o app avisa que
  aquele teste não tem nota com que comparar. O mesmo vale para arquivo
  danificado ou de uma versão mais nova do formato — o app recusa com
  explicação, em vez de mostrar número errado.

**Novo · linha de comando**
- `TranalSentinel.exe --comparar exportar <arquivo>` — exporta os
  benchmarks da máquina.
- `TranalSentinel.exe --comparar importar <arquivo>` — compara o arquivo de
  outro PC com os benchmarks desta máquina.
- `TranalSentinel.exe --comparar comparar <arquivoA> <arquivoB>` — compara
  dois arquivos, sem precisar de benchmark rodado aqui.

**Ajuste interno**
- O nome de cada benchmark passou a ter um lugar só (o TRANAL BENCH, o
  relatório exportável e a comparação usam a mesma tabela), para os três
  não divergirem na primeira edição em um deles.
- O render de 10 minutos (sustentado, limitado termicamente) passou a ser um
  teste à parte do render curto: os dois não são comparados um contra o
  outro.
- A placa de vídeo do arquivo sai da mesma regra que a tela do app usa
  (a dedicada primeiro, pela VRAM), e não da primeira linha do WMI.

---

## Novidades da v0.25 — o app agora lê os tempos que a BIOS programou de verdade

Até aqui o TRANAL MEMÓRIA mostrava o que o módulo de memória **oferece**: o
padrão JEDEC e o perfil XMP/EXPO gravados no SPD. Agora ele mostra também o
que está **rodando**: os tempos ativos, lidos dos registradores do
controlador de memória do processador.

A diferença entre os dois é o que explica travamento. Tempo mais apertado
que o perfil é ajuste manual na BIOS — e é a causa mais comum de
instabilidade por memória.

**Novo · tempos ativos de memória**
- O app lê os registradores do UMC do AMD pelo módulo PawnIO do SMN: clock
  real, taxa de comando, gear down, tCL, tRCD, tRP, tRAS, tRC, tFAW, tWR,
  tWTR, tCKE, tREFI e mais.
- Cada tempo aparece lado a lado com o do perfil do módulo (ou com o padrão JEDEC,
  quando é o que está rodando), e a coluna "situação" diz se está igual, mais
  apertado ou mais solto.
- No TRANAL SAÚDE, tempo primário mais apertado que o perfil vira achado
  próprio, na área Memória, com a ação sugerida.
- Funciona em processador AMD das famílias Zen 2, Zen 3 e Zen 4 com memória
  DDR4. Em processador Intel ou com DDR5 o app diz honestamente que não
  conseguiu ler, em vez de mostrar número inventado.

**Prova real (PC do owner, Ryzen 7 5700X)**
- Lido de verdade: 3466 MT/s (1733 MHz), 1T, gear down, 18-22-22-42.
- O perfil XMP 2.0 do módulo é 18-22-22-42: os tempos ativos são exatamente
  os do perfil. A BIOS aplicou o XMP e só subiu o clock de 3200 para
  3466 MT/s — não há ajuste manual nos tempos.

**Como usar**
- TRANAL MEMÓRIA -> aba "Módulos" -> LER MÓDULOS. O cartão "TEMPOS ATIVOS"
  aparece logo abaixo do resumo.
- Pelo terminal: `TranalSentinel.exe --memoria`.
- Continua sendo somente leitura: nenhum registro do processador é escrito.

---

## Novidades da v0.23 — o app agora conta o que a máquina estava fazendo antes de travar

O TRANAL SAÚDE já contava os travamentos (o evento Kernel-Power 41, que o
Windows grava quando o PC é desligado sem limpeza). Agora ele também conta o
que os **sensores estavam fazendo** nos minutos que antecederam o
congelamento — que é a pergunta que interessa: a CPU estava a 95 °C? A GPU
tava a 100 %? O clock tinha caído?

**Novo · log contínuo de sensores**
- O app passa a gravar o estado dos sensores a cada 5 segundos: temperatura e
  clock da CPU, carga da CPU, temperatura, carga, clock e VRAM da GPU, uso da
  RAM e o tráfego do disco.
- O log fica em `%LOCALAPPDATA%\TranalSentinel\sensores\historico.csv` — um CSV
  simples, que dá para abrir em qualquer editor. Ele gira sozinho (fica no
  máximo 8 MB, guardando o que é mais recente).
- A gravação acontece fora da thread da tela: escrever arquivo na interface já
  tinha chegado a engasgar o benchmark.

**Novo · retrospectiva do travamento**
- Cada travamento da lista do TRANAL SAÚDE passa a mostrar a linha do que os
  sensores faziam nos 2 minutos antes do congelamento:
  `CPU a 95 °C · GPU a 72 °C · carga da CPU 87 % · RAM 91 % · clock da CPU 3,2 GHz`.
- Quando o app não estava rodando na hora (ou o log ainda não tem nada), a
  linha diz isso em vez de fingir que sabe.
- O mesmo texto aparece no relatório de texto (`TranalSentinel.exe --saude
  relatar`).

**Como usar**
- O app precisa estar aberto (na bandeja) para gravar o log. O quanto antes
  ele ficar rodando, mais antigo é o histórico que dá para correlacionar.
- Nada disso muda o computador: o log é só leitura de sensores.

---

## Novidades da v0.22 — o app passou a ler a memória de verdade

O TRANAL SENTINEL agora lê o **SPD** dos módulos de memória: o "cartão de visita"
de 512 bytes que cada módulo carrega, lido direto pelo barramento SMBus do
processador. É a mesma informação que o CPU-Z e o HWiNFO mostram — aqui sem
instalar nada além do que o app já usava.

**Nova página · TRANAL MEMÓRIA › Módulos**
- Cada módulo aparece com fabricante, part number, número de série, capacidade,
  ranks, latência, os tempos do padrão **JEDEC** e o perfil **XMP/EXPO** gravado
  dentro do módulo.
- O perfil XMP 2.0 é lido campo a campo: clock (3200 MT/s), latência (CL 18),
  tempos principais (18-22-22-42) e a tensão do perfil (1,35 V).
- Os identificadores que o módulo guarda em binário (fabricante, número de série)
  aparecem em hexadecimal, do jeito que vem impresso na etiqueta.
- Precisa do driver **PawnIO** — o mesmo que o app já usa para a temperatura da
  CPU. Se ele faltar, o botão CORRIGIR do menu lateral instala com um clique.
- É **somente leitura**: nada do que está gravado no módulo de memória é
  alterado. A única escrita é a troca de página do hub do SPD, que é estado
  volátil do próprio hub.
- Linha de comando: `TranalSentinel.exe --memoria`

**O TRANAL SAÚDE passou a olhar a memória**
- O app compara o clock que a BIOS configurou com o que o módulo realmente
  oferece e avisa quando a memória está no perfil, no padrão JEDEC ou ajustada à
  mão (acima do perfil do módulo).
- O aviso é informativo quando a memória está no padrão e só vira problema quando
  ela foi mexida à mão.

**Transparência com a licença**
- Os módulos PawnIO usados na leitura são LGPL-2.1. Eles vêm embutidos no
  executável e são extraídos para `%LOCALAPPDATA%\TranalSentinel\PawnIO\`, com a
  licença e o aviso de origem ao lado. Trocar por uma versão mais nova é só
  substituir o arquivo `.bin` nessa pasta.

**O que ainda não entra**
- Os tempos **ativos** (os registradores do controlador de memória do AMD): só o
  que está gravado no módulo é lido.
- **EXPO**: o decodificador existe, mas falta um módulo EXPO para servir de prova.

---

## Novidades da v0.21.1 — o desfazer passou a devolver o serviço de verdade

Correções vindas da terceira revisão adversarial da v0.21 (8 defeitos, com
teste). Nenhuma delas muda o jeito de usar o programa; todas mudam o que
acontece quando você desfaz uma alteração.

- **Serviço que já era manual volta a rodar.** O registro do modo original
  agora guarda também se o serviço **estava rodando**. Antes, desfazer
  devolvia o modo e deixava o serviço parado — o app dizia que tinha
  restaurado, e o serviço continuava parado.
- **O Windows recusou a mudança de modo?** O serviço tinha parado mesmo
  assim. Agora o desfazer percebe que o modo é o mesmo de sempre e volta a
  **ligar** o serviço.
- **A checagem de segurança usa o caminho que o Windows registra**, não o
  texto do arquivo de configuração (que é editável à mão). Um registro
  adulterado apontando para "SysMain" é descartado — e serviço sem caminho
  conhecido também.
- **Restaurar o ASPM não troca mais o seu plano de energia.** O valor volta
  para o plano em que a mudança foi feita, e esse plano só é reativado se já
  era o plano em uso — ativar outro trocaria a escolha de energia sem você
  pedir.
- **Um registro por plano de energia.** Desligar o ASPM em dois planos não
  sobrescreve o registro do primeiro, e desfazer desfaz os dois.
- **"O ASPM já estava desligado"** não vira mais uma alteração registrada:
  o app não inventa uma mudança que não fez (senão o desfazer sobrescreveria
  uma escolha sua).
- **CSV: uma regra só para decimais.** Uma casa vira vírgula nos dois
  caminhos (o número puro e o número dentro de um texto); duas ou mais ficam
  como estão, porque são versão de driver, não medida.
- **Encerrar programa travado confere o processo antes.** O Windows
  reaproveita o número do processo: se o PID já for de outro programa, o app
  não encerra nada.

---

## Novidades da v0.21 — o app passou a agir

O TRANAL SAÚDE até aqui era só leitura: ele dizia o que estava errado e
como resolver, e você resolvia. Agora dá para resolver **sem sair do app** —
e o app passou a vigiar o PC enquanto fica na bandeja.

**TRANAL SAÚDE — ações de um clique**
- Cada achado que tem solução prática ganhou botões: **desligar o ASPM** (o
  gerenciamento de energia do link PCIe, que é a suspeita padrão quando o
  NVMe numa placa adaptadora trava), **abrir a Inicialização**, **abrir os
  Drivers** e **abrir as Otimizações**.
- Toda ação que mexe no sistema **pede confirmação antes** e explica o custo
  ("gasta um pouco mais de energia"). O que foi alterado fica guardado, e
  aparece o botão de **restaurar**.
- A regra do diagnóstico continua sendo pura: ela só descreve a ação; quem
  executa é o executor, que é a única parte que toca no Windows.

**Suspender serviços (estilo "Sleep Mode")**
- O app lista os **serviços de terceiros** que sobem com o Windows, explica o
  que cada um é (atualizador, telemetria, sincronização) e **você escolhe**
  quais suspender. Os que o app reconhece já vêm marcados; os desconhecidos
  aparecem, mas desmarcados.
- Serviço do Windows e serviço de segurança **nunca entram na lista** — nem
  se o app for chamado direto.
- Suspender é mudar o modo para Manual e parar o serviço. **Restaurar tudo**
  devolve cada serviço ao modo que ele tinha.

**Nota de saúde do PC**
- Uma nota de **0 a 100** (conceito de A a E) a partir dos achados, com a
  **tendência** comparando com os dias anteriores. O histórico fica em
  `%AppData%\TranalSentinel\log\tranal-saude-nota.log`.

**Programa travado**
- O app vigia as janelas abertas e avisa quando um programa **para de
  responder** por mais de 30 s (é a mesma pergunta que o Windows faz quando
  mostra o "Não responder"). O aviso aparece na tela e o menu do ícone ganha
  a opção de **encerrar** — a decisão é sua.

**Alertas em segundo plano**
- Temperatura da CPU acima de 85 °C, disco acima de 60 °C e bateria abaixo de
  20 % fora da tomada. O aviso não repete enquanto a condição continua
  valendo, e volta a aparecer se o problema voltar.

**Relatório em CSV**
- O relatório exportado agora sai também em **CSV**, no padrão do Excel em
  português (separador `;`, decimal com vírgula, acentuação correta) — para
  abrir numa planilha e filtrar. Células que o Excel leria como fórmula são
  neutralizadas.

---

## Novidades da v0.20 — o aviso dos sensores passou a culpar a coisa certa

Correções vindas de uma revisão adversarial da v0.19. Nenhuma delas muda o
jeito de usar o programa; todas mudam o que o programa faz quando algo dá errado.

**O motivo da falha não se perde mais**
- Quando um hardware falhava (o driver recusou, o acesso foi negado), o motivo
  ficava só na volta em que aconteceu. Na volta seguinte o hardware já estava
  desligado — e o app voltava a dizer "o driver não respondeu", sem explicar
  nada. Agora o motivo fica guardado e continua aparecendo.
- A falha da CPU foi separada da falha geral da coleta: é ela que interessa
  quando o app pergunta pela temperatura da CPU. O aviso mostra **"Falha na
  coleta: <o motivo real>"** em vez de acusar o driver.

**O erro engolido saiu**
- A coleta engolia a exceção num campo que ninguém lia. Agora o motivo vai
  para o snapshot: o app mostra o que deu errado em vez de continuar
  exibindo as últimas leituras como se fossem de agora.
- O processo de coleta foi isolado do LibreHardwareMonitor por um adaptador
  (`HardwareColeta`): a regra da volta ficou testável sem depender do driver.

**Gravar as configurações não derruba mais o app**
- `Save()` era chamado sem proteção em vários lugares: disco cheio ou arquivo
  bloqueado pelo antivírus derrubavam o programa. Agora a gravação engole o
  erro (perder uma preferência é um incômodo; derrubar o app, não).
- Um número não finito (uma nota de benchmark que deu `NaN`) não estraga mais o
  arquivo de configurações: ele vai para o disco como literal nomeado e volta
  na leitura.

---

## Novidades da v0.19 — os sensores voltaram (e o app parou de culpar o PawnIO)

**O defeito**
- O app mostrava **"O PawnIO está instalado, mas a leitura falhou"** e nenhum sensor
  aparecia, mesmo com o PawnIO instalado e funcionando.
- A causa não era o driver: o LibreHardwareMonitor devolve `infinito` para sensores que
  não sabem o valor (o clock de um núcleo ocioso, por exemplo). O JSON não aceita
  infinito, então a gravação da leitura estourava — e o processo de coleta, que engolia
  o erro, **nunca gravava o arquivo**. Sem arquivo, zero sensores, e o app concluía que o
  driver tinha falhado.

**A correção**
- O valor não finito vira **nulo na origem** (regra única, `SensorValor`), e a
  serialização aceita literal nomeado nos dois lados — assim um arquivo antigo também
  é lido sem derrubar o app.
- Medido nesta máquina: de **0 para 340 sensores lidos** (CPU, GPU, discos, rede).
- O processo de coleta não engole mais o erro: ele grava o motivo no arquivo.

**O aviso passa a dizer a verdade**
- O motivo da falha que derrubou a coleta é gravado separado das falhas de um
  hardware só, e aparece no aviso: em vez de "O driver não respondeu", o menu mostra
  **"Falha na coleta: <o erro de verdade>"** (e a janela CORRIGIR mostra o detalhe).
- Sem elevação ou sem driver instalado, o motivo conhecido continua valendo mais que
  qualquer erro registrado.

**Identidade**
- O cabeçalho do programa mostra **TRANAL SENTINEL** (ainda estava "RESET EXPLODE").
- O relatório exportado e a cópia de segurança da biblioteca de jogos usam o nome novo.

---

## Novidades da v0.18 — o instalador deixa você escolher onde instalar

**Pasta de instalação à escolha**
- A janela do instalador mostra a pasta de destino num **campo editável**: dá para
  digitar o caminho completo e ele é respeitado exatamente como foi escrito.
- O botão `...` abre o **seletor de pasta do Windows**. Ele cria a subpasta
  `Tranal Sentinel` dentro da pasta escolhida (e não cria a subpasta duas vezes
  se você já estiver dentro dela).
- O padrão continua sendo `%ProgramFiles%\Tranal Sentinel`.
- O caminho é conferido antes de instalar: caminho incompleto, raiz da unidade ou
  caractere proibido são recusados com aviso, e o botão INSTALAR fica desabilitado.
- Se já existe uma instalação na pasta escolhida, a tela avisa que ela vai ser
  substituída (o executável atual vira `.bak`).

**Trocar de pasta é uma mudança, não uma cópia**
- Se o TRANAL SENTINEL já estava instalado em **outra** pasta, a tela avisa, e a
  instalação remove os arquivos do lugar antigo **depois** que a nova instalação
  está pronta. Sem isso, o app antigo ficaria órfão, fora do alcance do botão
  Desinstalar.
- Se algo falhar no meio, a instalação antiga continua intacta: a remoção vem
  por último. A tarefa agendada também volta a apontar para a instalação
  antiga, e não para o executável novo que o rollback apagou.
- Se o executável antigo estiver aberto (é o TRANAL SENTINEL rodando), a remoção
  espera o app ser fechado (até 2 minutos). O laço só apaga o arquivo que foi
  agendado: se o lugar for preenchido de novo (reinstalação), o arquivo novo
  fica intacto.
- A tarefa agendada e o atalho da área de trabalho não ficam órfãos: com a
  opção desligada, a instalação nova não os recria, então eles são removidos
  em vez de continuarem apontando para o executável antigo.

**Caminhos recusados**
- Pasta de rede (`\\servidor\pasta`, e também `//servidor/pasta`): o app, a
  tarefa agendada e o desinstalador dependeriam da rede estar montada. A
  checagem é feita depois de normalizar o caminho, então não escapa com barra
  normal.
- Caminho do Windows (`\\?\C:\...`, `\\.\C:\...`).
- Raiz da unidade (`C:\`), caminho incompleto, caractere que o Windows não
  aceita e caminho cujo executável passaria de 259 caracteres (o limite do
  MAX_PATH).

**A desinstalação acha o app onde ele está**
- O local instalado fica gravado na entrada de desinstalação (`InstallLocation`) e
  a desinstalação lê esse valor — ou seja, ela funciona mesmo se o app estiver em
  `D:\...` e não na pasta padrão.
- Se essa informação não existir, ela usa a pasta de onde o próprio instalador
  está rodando.

**Linha de comando**
- `TranalSetup.exe --instalar <payload> --destino <pasta>` instala em modo
  silencioso na pasta escolhida.
- `TranalSetup.exe --simular --instalar <payload> --destino <pasta>` mostra o
  plano completo com o destino novo, sem alterar nada.

**Correção**
- As mensagens de erro do instalador saíam com os acentos quebrados quando a saída
  era capturada em arquivo ou pipe (o `stderr` não recebia a codificação do
  `stdout`).

## Novidades da v0.17 — o app vira assistente diário

**Nova página · TRANAL ASSISTENTE › Linha do tempo**
- O app tira um **retrato** do PC de tempos em tempos e compara com o anterior.
  O retrato cobre: versão do Windows, BIOS/UEFI, driver de vídeo, driver de rede,
  plano de energia, memória (módulos, total e velocidade), configurações que
  afetam desempenho (Modo de Jogo, Game DVR, HAGS, Integridade de memória, VBS,
  Inicialização Rápida), programas instalados e itens de inicialização.
- A linha do tempo mostra **o que mudou**, com data e hora: driver atualizado,
  programa instalado ou desinstalado, versão trocada, plano de energia mudado.
- Botão **TIRAR RETRATO AGORA** para fotografar o PC na hora.
- Snapshot anterior guardado em `%AppData%\TranalSentinel\historico\instantaneos.json`.

**Diário diário**
- Um arquivo de log por dia em `%AppData%\TranalSentinel\log\tranal-AAAA-MM-DD.log`.
- Registra abertura do app, perfil escolhido, mudanças detectadas, atualização
  disponível e demais eventos. Mantém 30 dias.

**Ícone na bandeja**
- O app passa a ter ícone ao lado do relógio e vive ali. **Fechar a janela não
  fecha o app** — ele continua acompanhando o PC, e um aviso explica isso.
- Menu do ícone: *Abrir o TRANAL SENTINEL* e *Sair*.
- Implementado com P/Invoke direto (`Shell_NotifyIcon`), sem Windows Forms, para
  não misturar os dois frameworks no mesmo projeto.

**Instalador próprio (`TranalSetup.exe`)**
- Pede administrador e instala em `%ProgramFiles%\Tranal Sentinel`.
- Cria atalho no menu Iniciar e (opcionalmente) na área de trabalho.
- Registra a desinstalação no Painel de Controle; desinstalar remove os arquivos,
  os atalhos e o registro, e **não** apaga as suas configurações.
- **Inicia junto com o Windows** por tarefa agendada (sem prompt de UAC a cada boot).
- Modo `--simular` mostra o que seria feito sem mexer em nada.

**Atualização automática**
- O app confere a API do GitHub do próprio projeto e avisa quando há versão nova.
- O banner fica na lateral, com o tamanho do download e barra de progresso.
- O arquivo é conferido pelo tamanho exato da release: download cortado não
  vira executável.
- A troca do executável acontece quando o app fecha: o Windows não deixa
  sobrescrever um .exe em uso, então o app chama a si mesmo com `--atualizar` e
  esse processo espera o app atual sair (com backup e rollback).

**Perfil de recursos**
- **Completo**: sensores a cada 1 s, retrato a cada 3 h, overlay e análise de
  saúde rodando sozinhos.
- **Equilibrado** (padrão): sensores a cada 2 s, retrato a cada 6 h.
- **Economia**: sensores a cada 5 s, retrato a cada 24 h, overlay e análise
  automática desligados.
- O perfil muda o intervalo da leitura no **coletor** (não é só texto na tela):
  o que pesa é interrogar a placa.

**Diagnóstico pela linha de comando**
- `TranalSentinel.exe --saude coletar` grava um snapshot JSON + TXT.
- `TranalSentinel.exe --saude comparar a.json b.json` mostra o que sumiu, o que
  apareceu e o que continua.
- `TranalSentinel.exe --saude relatar` imprime o relatório.
- Usa exatamente as mesmas regras da aba TRANAL SAÚDE (nenhuma duplicação).

**Custo real medido** (60 s, app + coletor, 16 núcleos): 0,215 % da CPU da
máquina e ~364 MB de RAM. A leitura do hardware é o custo; o runtime não é.
Por isso a resposta a "reescrever em Rust?" foi medir, não palpite — e mexer no
intervalo da leitura, não na linguagem.

---

## Novidades da v0.16

**Nova página · TRANAL FERRAMENTAS › Inicialização**
- Lista os programas que abrem junto com o Windows: chaves Run do registro (usuário, todos os usuários, 32 e 64 bits)
  e pastas Inicializar, com descrição, fabricante e aviso quando o arquivo do programa não existe mais.
- Interruptor para ativar/desativar, igual ao Gerenciador de Tarefas: a entrada continua lá e pode ser religada.
- Botão **REMOVER** com confirmação; o programa continua instalado e tudo pode ser desfeito em **Restaurar removidos**.

**Nova página · TRANAL FERRAMENTAS › Instalar apps**
- Os essenciais depois de formatar o PC: Steam, Google Chrome, Discord, Lightshot, 7-Zip, WinRAR e VLC.
- Instala pelo winget (instalador de pacotes da Microsoft que já vem no Windows): versão oficial mais recente,
  sem janelas, um app de cada vez, com o resultado de cada um na lista.
- Mostra o que já está instalado; se o winget ainda não existir (PC recém-formatado), um botão abre a Microsoft Store
  para atualizar o "Instalador de Aplicativo".

**Nova categoria · TRANAL MAKER** (Arduino, ESP32 e conversores USB-serial)
- **Portas COM**: a limpeza de dispositivos fantasmas e de números COM presos saiu de Otimização e ganhou página própria.
- **Drivers seriais**: diagnóstico das placas com CH340/CH341, CP2102/CP210x, FTDI, Prolific PL2303 e Arduino
  (sem driver, código 10, código 43, FTDI falsificado travado em PID 0000), com a orientação de cada caso.
- **REINSTALAR** remove o dispositivo e faz o Windows detectar de novo com o melhor driver.
- Lista as versões de driver guardadas no Windows para cada chip, com **REMOVER** (backup antes): volta para uma versão
  anterior quando a nova não funciona com clones, ou desinstala de vez. **Restaurar removidos** desfaz.
- **Drivers incluídos no app**: CH340 4.0, CP210x 11.6, FTDI 2.12.36.20 e Arduino, oficiais e assinados, instalam sem internet
  (ideal logo depois de formatar), com a placa conectada ou não. Também abre a página oficial de cada fabricante.
- **Arduino IDE**: instalar/atualizar pelo winget, fechar programas que prendem a porta COM e limpar o cache de índices
  quando a IDE trava em "Downloading index".

**Novo benchmark · Ray tracing (GPU)**
- Teste em Direct3D 12 com DXR 1.1 que usa os núcleos de ray tracing (RTX 20+, Radeon RX 6000+, Intel Arc): 4 mil objetos,
  reflexos de reflexos, sombras suaves, oclusão de ambiente e iluminação indireta, com a cena refeita a cada frame.
- Feito para comparar com confiança: aquecimento sem medir, 3 passadas iguais, nota pela mediana e variação entre passadas
  (selo de "resultado confiável" abaixo de 3%); tempo de frame medido pelo relógio da própria GPU.
- Presets Normal, Alta e Extrema em 1080p, 1440p e 4K; histórico comparando só resultados do mesmo preset e resolução.
- Referência: RX 9070, Alta 1440p = 878 pts (87,8 FPS), variação 0,5%.

**Overlay personalizável**
- Na aba Overlay, escolha o que aparece: FPS, frametime, 1% low, gráfico; GPU (uso, temperatura, hotspot, clock do núcleo,
  clock da memória, consumo, tensão, ventoinha, limitador NVIDIA); VRAM (usada, %, temperatura); CPU (uso, núcleo mais
  ocupado, temperatura, clock médio, clock máximo, consumo); RAM (GB, %); nome do jogo e hora. Atalhos SÓ FPS, PADRÃO e TUDO.
- Cada componente vira uma linha só com os itens escolhidos; a escolha fica salva e vale na hora.

**TRANAL JOGOS**
- Novo atalho em Extras: **-allow_third_party_software** (CS2), que libera captura de jogo do OBS, ReShade e overlays
  bloqueados pelo modo confiável; o aviso sobre o Fator de Confiança aparece ao passar o mouse.

**Abertura mais rápida**
- A janela aparece em ~0,5 s (antes ~4,6 s). Informações do sistema, sensores e placa de vídeo carregam em paralelo,
  em segundo plano, e cada página é preenchida quando a sua parte fica pronta.
- O aviso "sem sensor da CPU" não aparece mais por engano enquanto o hardware ainda está sendo detectado.

**Correção · Overlay de jogos**
- O overlay agora fica por cima de jogos em janela sem borda que também se marcam como "sempre no topo"
  (ex.: GTA V e Cyberpunk 2077), inclusive depois de Alt+Tab.
- Aparece no monitor onde o jogo está, não só no monitor principal.
