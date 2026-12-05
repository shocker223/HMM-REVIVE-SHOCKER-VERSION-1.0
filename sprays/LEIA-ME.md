# Sprays personalizados no HMM Revive 2.0.3

**[Baixar o kit de sprays para Windows](https://raw.githubusercontent.com/shocker223/HMM-REVIVE-SHOCKER-VERSION-1.0/sprays-salas-1/sprays/Revive-2.0.3-Mods-de-Spray.zip)**

Você pode guardar vários sprays, equipar um por vez e jogar com pessoas que usam outras artes. Quando alguém entra na sala, o launcher baixa os sprays equipados que faltam naquele PC. A partida fica aguardando até todos confirmarem a instalação.

## Instalar ou atualizar o launcher

1. Tenha o HMM Revive 2.0.3 com a cópia do jogo preparada. Abra o launcher original ao menos uma vez para gerar o catálogo de sprays.
2. Feche o jogo e o launcher. Clique com o botão direito no ZIP do kit, escolha **Extrair Tudo** e selecione a pasta que contém **HMM-Revive.exe** e **instance**. Se estiver atualizando o kit de sprays, permita substituir os arquivos da versão anterior.
3. Abra **HMM-Revive-Sprays.exe**. Deixe **HMM-SprayRoom.dll** ao lado dele e use o Edge ou o Chrome atualizado. O kit funciona sem Python. Reserve cerca de 220 MiB livres durante a atualização do inventário.
4. Se já instalou um spray pelo gerenciador anterior, abra **Mods → Ver sprays instalados** e escolha a pasta do Revive para migrá-lo. Se você substituiu o inventário à mão com o pacote antigo, restaure o **data.unity3d** original do seu backup antes de instalar os sprays deste kit.

## Criar um spray com sua arte

1. Abra **Criar-spray.html**, incluído no ZIP. Ele funciona offline.
2. Em **Nome do spray**, escreva o nome que você quer ver no seletor do jogo, como **Faísca da Pista**.
3. Escolha uma imagem PNG ou JPG. O criador ajusta a arte para **256 × 256 pixels**, preserva a proporção e mostra a prévia. Prefira PNG para manter o fundo transparente.
4. Clique em **Salvar pacote de spray**. Guarde o arquivo **.spray.zip** fechado para instalar ou compartilhar. Cada pacote criado recebe seu próprio ID.

## Adicionar, equipar e trocar

1. Com o jogo fechado, vá em **Configurações → Sprays → Adicionar spray**.
2. Escolha um ou mais arquivos **.spray.zip**. Você pode usar **Ctrl** para selecionar vários. O kit já traz **Tomou-do-Shocker.spray.zip**.
3. Em **Escolher pasta do Revive**, selecione a pasta que contém **HMM-Revive.exe** e permita a edição quando o navegador pedir.
4. Clique em **Instalar e equipar**. Se escolheu vários pacotes, o primeiro fica equipado. Use **Spray equipado** para trocar entre os instalados.
5. Para excluir um deles, abra **Mods → Ver sprays instalados** e clique em **Remover spray** ao lado do nome. Se o spray estiver em uso na sala, troque sua seleção ou saia da sala antes de removê-lo.

## Jogar com amigos

**Quem hospeda** deve abrir **HMM-Revive-Sprays.exe** e criar a sala no próprio PC. Cada convidado também precisa abrir essa versão. A hospedagem em nuvem do serviço original depende da versão que roda no servidor.

1. Cada jogador equipa o spray desejado em **Configurações → Sprays** e entra na sala.
2. Se um convidado usa uma arte que o anfitrião ainda não tem, o launcher envia essa arte para a sala. Quem entrar depois recebe os sprays em uso pelo mesmo sistema de transferência dos mods de skin.
3. Quando aparecer **Escolher pasta e sincronizar**, selecione a pasta do seu Revive e autorize a edição. Mantenha o jogo fechado enquanto o launcher instala as artes. A sua seleção de spray é preservada.
4. Aguarde **Sprays da sala sincronizados**. Se alguém ainda estiver baixando, a sala mostra o nome de quem falta. O anfitrião e a contagem automática aguardam a confirmação de todos.
5. Se alguém trocar de spray antes da partida, a sala atualiza a lista e verifica o que falta. Os sprays recebidos continuam na biblioteca depois que você sai.

**Se a sala estiver aguardando alguém**, confira se essa pessoa abriu **HMM-Revive-Sprays.exe**, autorizou a pasta correta e concluiu a sincronização. Em caso de falha na transferência, use **Tentar novamente**. Se uma arte apareceu só como skin na aba Mods, instale seu **.spray.zip** pelo botão **Adicionar spray**.

**Compatibilidade testada.** A instalação, a troca e a remoção foram verificadas com os arquivos de jogo do Revive 2.0.3. O teste de rede usou três processos do launcher, com envio, download e bloqueio de início. A exibição das artes em uma partida real no Windows ainda precisa ser confirmada.
