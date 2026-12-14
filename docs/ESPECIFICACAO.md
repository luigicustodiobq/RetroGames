# RetroGames — Especificação do Módulo de Compras (Desafio, Versão Completa)

Complemento da especificação **RetroGames — Arquitetura e Stack** (documento do professor) para as histórias **C01 a C05** (Versão Básica) e **C06 a C08** (Versão Completa). Tudo o que não está descrito aqui segue a especificação original: arquitetura **Controller → Service → Repository**, uma tabela por consulta SQL (sem `JOIN`), composição com LINQ no Service, transações com `TransactionScope` só no Service, envelope `{ responseCode, errorMessage, data }` e sessão por cookie HttpOnly.

Versão Básica (C01 a C05): **23/11/2026 a 29/11/2026** · Responsável: `luigicustodiobq`.  
Versão Completa (C06 a C08): **14/12/2026** · Responsável: `beatrizfmac`.

---

## 1. Escopo

| Código | História | Situação |
| --- | --- | --- |
| C01 | Como **visitante**, quero **criar minha conta de cliente**, para **comprar e acompanhar meus pedidos**. | Concluída |
| C02 | Como **cliente logado**, quero **ver Carrinho e Meus pedidos no menu**, para **chegar rápido ao que me interessa**. | Concluída |
| C03 | Como **cliente**, quero **montar um carrinho e ajustar as quantidades**, para **revisar a compra antes de finalizar**. | Concluída |
| C04 | Como **cliente**, quero **finalizar a compra**, para **garantir os jogos com o preço atual e o estoque reservado**. | Concluída |
| C05 | Como **cliente**, quero **consultar meus pedidos**, para **acompanhar a situação e conferir o que paguei**. | Concluída |
| C06 | Como **cliente**, quero **ver o detalhe de um pedido**, para **conferir situação, data, itens e total**. O administrador vê o pedido de qualquer cliente. | Concluída |
| C07 | Como **administrador**, quero **listar todos os pedidos, filtrar pela situação e mudar a situação**, para **acompanhar as vendas** (Pendente → Pago → Enviado, ou Cancelado). | Concluída |
| C08 | Como **administrador**, quero **incluir, alterar e excluir gêneros**, para **manter a classificação do catálogo**, com o mesmo comportamento das plataformas. | Concluída |

Fora do escopo: pagamento on-line e cancelamento pelo próprio cliente (só o administrador muda a situação, C07).

---

## 2. Modelo de dados

### 2.1 Tabelas novas

**`tb_situacao_pedido`** — domínio com chave fixa (sem `AUTO_INCREMENT`).

| Coluna | Tipo | Restrição |
| --- | --- | --- |
| `co_situacao_pedido` | INT | PK |
| `ds_situacao_pedido` | VARCHAR(50) | NOT NULL, UNIQUE |

Valores (iguais a `SituacaoPedidoIds`): 1 Pendente · 2 Pago · 3 Enviado · 4 Cancelado.

**`tb_pedido`**

| Coluna | Tipo | Restrição |
| --- | --- | --- |
| `co_seq_pedido` | INT | PK, AUTO_INCREMENT |
| `dt_pedido` | DATETIME | NOT NULL, DEFAULT CURRENT_TIMESTAMP (gravada em UTC pelo Service) |
| `vl_total` | DECIMAL(10,2) | NOT NULL (calculado no Service) |
| `co_usuario` | INT | NOT NULL, FK → `tb_usuario` |
| `co_situacao_pedido` | INT | NOT NULL, FK → `tb_situacao_pedido` |

**`tb_item_pedido`**

| Coluna | Tipo | Restrição |
| --- | --- | --- |
| `co_seq_item_pedido` | INT | PK, AUTO_INCREMENT |
| `qt_item` | INT | NOT NULL |
| `vl_unitario` | DECIMAL(10,2) | NOT NULL (preço do jogo no momento da compra) |
| `co_pedido` | INT | NOT NULL, FK → `tb_pedido` |
| `co_jogo` | INT | NOT NULL, FK → `tb_jogo` |
| — | — | UNIQUE (`co_pedido`, `co_jogo`) |

Sem triggers, functions, `CHECK` ou `ON DELETE CASCADE/SET NULL`.

### 2.2 Relacionamentos

```
tb_usuario         1 ── N  tb_pedido
tb_situacao_pedido 1 ── N  tb_pedido
tb_pedido          1 ── N  tb_item_pedido
tb_jogo            1 ── N  tb_item_pedido
```

### 2.3 Scripts

| Script | Uso |
| --- | --- |
| `database/01_schema.sql` + `02_seed.sql` | Scripts das aulas anteriores, sem o Módulo de Compras. Em `tb_usuario`, `ds_email` VARCHAR(256) UNIQUE e `ds_senha_hash` VARCHAR(500), como no MER. |
| `database/04_modulo_compras.sql` | Script novo do Módulo de Compras: cria as três tabelas (`CREATE TABLE IF NOT EXISTS`), insere as 4 situações (`INSERT IGNORE`) e ajusta os tamanhos de `tb_usuario` (`MODIFY COLUMN`, só aumenta). Idempotente. Banco novo: rode 01 → 02 → 04 (validado num banco vazio temporário). Banco existente: rode só o 04; nenhum dado é apagado (o administrador continua). |

### 2.4 Classes por camada

| Tabela | Model | Repository | Service | Controller |
| --- | --- | --- | --- | --- |
| `tb_situacao_pedido` | `SituacaoPedido`, `SituacaoPedidoIds` | `ISituacaoPedidoRepository` (`ListarAsync`) | `ISituacaoPedidoService` / `SituacaoPedidoService` (C07); `PedidoService` | `SituacaoPedidoController` (C07) |
| `tb_pedido` | `Pedido` | `IPedidoRepository` (`InserirAsync`, `ListarPorUsuarioAsync`, `BuscarPorIdAsync`; C07: `ListarAsync(idSituacaoPedido)`, `AlterarSituacaoAsync`) | `IPedidoService` / `PedidoService` | `PedidoController` |
| `tb_item_pedido` | `ItemPedido` | `IItemPedidoRepository` (`InserirAsync`, `ListarPorPedidosAsync`) | `PedidoService` | `PedidoController` |
| `tb_jogo` (alterada) | `Jogo` | `IJogoRepository.AtualizarEstoqueAsync` (novo); `AlterarAsync` agora grava `st_ativo` | `PedidoService`, `JogoService` | — |
| `tb_usuario` | `Usuario` | `IUsuarioRepository` (C07: `ListarPorIdsAsync`, nome do cliente na gestão de pedidos) | `IAutenticacaoService.CadastrarClienteAsync`; `PedidoService` | `AutenticacaoController` |
| `tb_genero` (C08) | `Genero` | `IGeneroRepository` (`BuscarPorIdAsync`, `ExisteComNomeAsync`, `PossuiJogosAsync` em `tb_jogo_genero`, `InserirAsync`, `AlterarAsync`, `ExcluirAsync`) | `IGeneroService` / `GeneroService` | `GeneroController` |

A Versão Completa não cria tabela nova: C06 e C07 usam `tb_pedido`, `tb_item_pedido` e `tb_situacao_pedido` (já criadas no `04_modulo_compras.sql`) e C08 usa `tb_genero` (Aula 1).

Todos os repositórios novos estão em `IRepositorySet` / `RepositorySet` e registrados em `InjecaoDependenciaConfig`.

---

## 3. Endpoints novos

| Método | Rota | Acesso | Corpo | Sucesso | Erros |
| --- | --- | --- | --- | --- | --- |
| POST | `/api/Autenticacao/cadastrar` | Público | `{ nome, email, senha }` | 201 + `UsuarioLogadoResponseApiModel`; inicia a sessão (cookie `retrogames.sessao`) | 400 (3), 409 (106) |
| POST | `/api/Pedido` | Logado | `{ itens: [{ idJogo, quantidade }] }` | 201 + `PedidoResponseApiModel` + `Location` | 400 (3), 400 (110), 401 (4), 409 (111) |
| GET | `/api/Pedido/meus` | Logado | — | 200 + lista de `PedidoResponseApiModel` | 401 (4) |
| GET | `/api/Pedido/{id}` | Dono do pedido ou administrador (C06) | — | 200 + `PedidoResponseApiModel` | 401 (4), 403 (113), 404 (109) |
| GET | `/api/Pedido?idSituacao=` | Administrador (C07) | — | 200 + lista de `PedidoResponseApiModel` (com `nomeUsuario`), do mais recente para o mais antigo | 401 (4), 403 (5), 404 (112) |
| PUT | `/api/Pedido/{id}/situacao` | Administrador (C07) | `{ idSituacaoPedido }` | 200 + `PedidoResponseApiModel` | 400 (3), 401 (4), 403 (5), 404 (109), 404 (112) |
| GET | `/api/SituacaoPedido` | Administrador (C07) | — | 200 + lista de `{ id, descricao }` | 401 (4), 403 (5) |
| GET | `/api/Genero` | Público | — | 200 + lista de `{ id, nome }` | — |
| GET | `/api/Genero/{id}` | Público (C08) | — | 200 + `{ id, nome }` | 404 (105) |
| POST | `/api/Genero` | Administrador (C08) | `{ nome }` | 201 + `{ id, nome }` + `Location` | 400 (3), 401 (4), 403 (5), 409 (107) |
| PUT | `/api/Genero/{id}` | Administrador (C08) | `{ nome }` | 200 + `{ id, nome }` | 400 (3), 401 (4), 403 (5), 404 (105), 409 (107) |
| DELETE | `/api/Genero/{id}` | Administrador (C08) | — | 200 + envelope (sem 204) | 401 (4), 403 (5), 404 (105), 409 (108) |

Alteração em endpoint existente: `PUT /api/Jogo/{id}` passa a gravar o campo `ativo` (permite **reativar** um jogo desativado logicamente).

`PedidoResponseApiModel`: `id`, `nomeUsuario` (só nas consultas do administrador; vazio para o cliente), `dataPedido` (UTC, ISO 8601), `valorTotal`, `idSituacaoPedido`, `descricaoSituacao`, `itens[]` com `idJogo`, `nomeJogo`, `quantidade`, `valorUnitario`, `subtotal`.

### 3.1 Validação de formato (HTTP 400, `responseCode` 3)

| Validator | Regras |
| --- | --- |
| `CadastrarClienteRequestValidator` | Nome obrigatório, até 150 · E-mail obrigatório, válido, até 150 · Senha obrigatória, mínimo 6 |
| `FinalizarPedidoRequestValidator` | Lista não vazia · cada `idJogo > 0` · cada `quantidade` de 1 a 10 · **quantidade total de cada jogo repetido (soma) de 1 a 10** |
| `AlterarSituacaoPedidoRequestValidator` (C07) | `idSituacaoPedido > 0` (se a situação existe é regra de negócio: 112) |
| `InserirGeneroRequestValidator` / `AlterarGeneroRequestValidator` (C08) | Nome obrigatório, até 100 (`no_genero` VARCHAR(100)) |

---

## 4. Códigos de erro (106 a 113)

| Código | HTTP | Constante | Mensagem |
| --- | --- | --- | --- |
| 106 | 409 | `EMAIL_JA_CADASTRADO` | Já existe uma conta com este e-mail. |
| 107 | 409 | `GENERO_NOME_DUPLICADO` | Já existe um gênero com este nome. (C08) |
| 108 | 409 | `GENERO_POSSUI_JOGOS` | Não é possível excluir: existem jogos com este gênero. (C08) |
| 109 | 404 | `PEDIDO_NAO_ENCONTRADO` | Pedido não encontrado. |
| 110 | 400 | `JOGO_INDISPONIVEL` | Um ou mais jogos não estão disponíveis para venda. |
| 111 | 409 | `ESTOQUE_INSUFICIENTE` | Estoque insuficiente. |
| 112 | 404 | `SITUACAO_NAO_ENCONTRADA` | Situação de pedido não encontrada. (C07) |
| 113 | 403 | `PEDIDO_DE_OUTRO_USUARIO` | Você não tem acesso a este pedido. |

Na Versão Completa, a mensagem do 113 passou a ser a do enunciado do desafio. O gênero inexistente em `/api/Genero/{id}` reutiliza o 105 (`GENERO_NAO_ENCONTRADO`), que já existia.

---

## 5. Regras de negócio

| Regra | Descrição | Onde |
| --- | --- | --- |
| RC01 | Cadastro público cria apenas **Cliente** (`co_perfil = 2`), ativo, com senha em hash (`PasswordHasher`). E-mail único: 106, inclusive na corrida do UNIQUE (`RegistroDuplicadoException`). | `AutenticacaoService.CadastrarClienteAsync` |
| RC02 | Após o cadastro, a sessão é iniciada automaticamente. | `AutenticacaoController.Cadastrar` |
| RC03 | O carrinho fica no navegador (`localStorage`, chave `retrogames_carrinho`) e guarda só itens; nenhum dado de sessão (RS01). Quantidade por jogo entre 1 e `min(10, estoque)`. | `CarrinhoProvider` |
| RC04 | O usuário do pedido vem **sempre da sessão** (`IUsuarioAtualService`), nunca do corpo. | `PedidoService` |
| RC05 | O preço vem **sempre do banco**; `vl_unitario` e `vl_total` são calculados no Service. | `PedidoService.FinalizarCompraAsync` |
| RC06 | Jogo inexistente ou inativo: 110. Quantidade maior que o estoque: 111. Nada é gravado. | `PedidoService.FinalizarCompraAsync` |
| RC07 | Pedido (situação Pendente, `dt_pedido` UTC), itens e baixa de estoque no **mesmo `TransactionScope`**; `Complete()` só no final. | `PedidoService.FinalizarCompraAsync` |
| RC08 | A baixa de estoque é `qt_estoque = qt_estoque - @quantidade WHERE qt_estoque >= @quantidade`. Se nenhuma linha mudar (outra compra levou as unidades), o Service lança 111 e a transação é desfeita. | `JogoRepository.AtualizarEstoqueAsync` + `PedidoService` |
| RC09 | O mesmo jogo repetido no pedido é **consolidado** num único item (respeita o UNIQUE); a soma precisa ficar entre 1 e 10. | `FinalizarPedidoRequestValidator` + `PedidoService` |
| RC10 | "Meus pedidos" lista só os pedidos do usuário da sessão, do mais recente para o mais antigo (`ORDER BY dt_pedido DESC, co_seq_pedido DESC`), com situação e itens compostos por LINQ (3 consultas, qualquer que seja o número de pedidos). | `PedidoRepository.ListarPorUsuarioAsync` + `PedidoService.ListarMeusPedidosAsync` |
| RC11 | Um pedido de outro usuário não pode ser consultado pelo cliente: 113. Pedido inexistente: 109. | `PedidoService.BuscarPorIdAsync` |
| RC12 (C06) | O **administrador** consulta o detalhe de qualquer pedido, e a resposta traz o nome do cliente (`nomeUsuario`). | `PedidoService.BuscarPorIdAsync` (`IUsuarioAtualService.EhAdministrador`) |
| RC13 (C07) | A gestão de pedidos lista **todos** os pedidos, do mais recente para o mais antigo, com filtro opcional pela situação no SQL (`@idSituacaoPedido IS NULL OR co_situacao_pedido = @idSituacaoPedido`). O nome do cliente vem de `tb_usuario` numa 4ª consulta (`IN`) e é combinado com LINQ, sem `JOIN`. Situação do filtro inexistente: 112. | `PedidoRepository.ListarAsync` + `PedidoService.ListarAsync` |
| RC14 (C07) | A troca de situação confere o pedido (109) e a situação (112) antes de gravar. É um único `UPDATE`, então não precisa de `TransactionScope`. A troca não mexe no estoque (o desafio não pede devolução ao cancelar). | `PedidoService.AlterarSituacaoAsync` |
| RC15 (C08) | Nome do gênero sem espaços nas pontas e único: 107, inclusive na corrida do UNIQUE (`RegistroDuplicadoException`); na alteração, o próprio gênero é ignorado. | `GeneroService.InserirAsync` / `AlterarAsync` |
| RC16 (C08) | Gênero ligado a algum jogo (`tb_jogo_genero`) não pode ser excluído: 108. Gênero inexistente: 105. | `GeneroService.ExcluirAsync` |
| RC17 | Rotas novas fechadas por padrão: a `FallbackPolicy` exige login; `GET /api/Genero` e `GET /api/Genero/{id}` declaram `[AllowAnonymous]`; as rotas do administrador usam a política `SomenteAdministrador` (403 / código 5 para o cliente). | `AutorizacaoConfig`, controllers |
| RN03 (ajuste) | A exclusão lógica pode ser desfeita: o administrador reativa o jogo marcando "Ativo" no formulário de edição (`PUT` com `ativo: true`). | `FormularioJogo.jsx`, `JogoRepository.AlterarAsync` |

---

## 6. Telas

| Rota | Acesso | História |
| --- | --- | --- |
| `/cadastro` | Público (link em `/login`) | C01 — regra da senha visível antes do envio, erros por campo, entra logado |
| Menu (`Layout`) | — | C02 — cliente: Carrinho (badge) e Meus pedidos, sem Administração; visitante: Entrar, Cadastrar e atalho do carrinho com itens |
| `/jogos/:id` | Público | C03 — "Adicionar ao carrinho", bloqueado com aviso quando esgotado; confirmação visual |
| `/carrinho` | Logado | C03/C04 — alterar quantidade, remover com "Desfazer", resumo com total, "Finalizar compra" ("Finalizando...") |
| `/meus-pedidos` | Logado | C05 — badge da situação, data, total e itens |
| `/admin/jogos/:id/editar` | Administrador | Ajuste RN03 — switch "Ativo" para reativar |
| `/pedidos/:id` | Logado (dono ou administrador) | C06 — aberta pelo botão "Ver detalhes" em Meus pedidos ou pelo número do pedido na gestão; situação com dica, data, itens com link para o jogo, total; 403/404 viram uma mensagem com o caminho de volta |
| `/admin/pedidos` | Administrador (menu Administração → Pedidos) | C07 — filtro por situação guardado na URL (`?idSituacao=`), contador de pedidos, cliente, total, situação; troca por linha com "Salvar" (só habilitado quando muda) e confirmação para "Cancelado" |
| `/admin/generos` | Administrador (menu Administração → Gêneros) | C08 — mesmo layout de Plataformas: formulário ao lado da lista, erros por campo, confirmação antes de excluir, mensagens 107/108 |

---

## 7. Testes

### 7.1 Rastreabilidade

`dotnet test`: **58 testes, todos passando** (xUnit + Moq; nenhum acessa o banco).

| Teste | Regra / história |
| --- | --- |
| **PlataformaServiceTests** | |
| `BuscarPorId_IdInexistente_LancaNaoEncontrada` | 100 |
| `Inserir_NomeJaCadastrado_LancaNomeDuplicadoENaoGrava` | 101 (sem chamar `InserirAsync`) |
| `Inserir_RepositoryLancaRegistroDuplicado_LancaNomeDuplicado` | 101 (corrida no UNIQUE) |
| `Inserir_NomeLivre_DevolvePlataformaComIdGerado` | Inclusão com id gerado e textos normalizados |
| `Alterar_MantendoOProprioNome_AceitaEChamaAlterar` | 101 ignora o próprio id |
| `Excluir_PlataformaComJogos_LancaPossuiJogosENaoExclui` | 102 (sem chamar `ExcluirAsync`) |
| **JogoServiceTests** | |
| `Inserir_PlataformaInexistente_LancaPlataformaNaoEncontradaENaoGrava` | RN05 / 100 |
| `Inserir_CondicaoInexistente_LancaCondicaoNaoEncontradaENaoGrava` | RN05 / 104 |
| `Inserir_GeneroInexistente_LancaGeneroNaoEncontradoENaoGrava` | RN05 / 105 |
| `Listar_FiltrandoPorGenero_EnviaAoRepositorySoOsIdsDosJogosDoGenero` | Filtro por gênero com LINQ |
| `Listar_SemGenero_NaoConsultaVinculosENaoRestringeIds` | Filtro opcional |
| `Listar_PaginaComJogos_MontaPlataformaECondicaoComLinq` | Composição sem JOIN |
| `BuscarPorId_IdInexistente_LancaJogoNaoEncontrado` | 103 |
| `Desativar_IdInexistente_LancaJogoNaoEncontradoENaoDesativa` | RN03 / 103 |
| `BuscarPorId_JogoInativoParaVisitante_LancaJogoNaoEncontrado` | RN04 |
| `BuscarPorId_JogoInativoParaAdministrador_DevolveODetalhe` | RN04 |
| `Listar_VisitantePedindoInativos_RepositoryRecebeIncluirInativosFalse` | RN04 |
| `Listar_AdministradorComIncluirInativos_RepositoryRecebeIncluirInativosTrue` | RN04 |
| `Alterar_ComAtivoTrue_ReativaJogoDesativado` | RN03 (reativação) |
| **GeneroServiceTests** | |
| `Listar_DevolveOsGenerosDoRepository` | Listagem |
| `Listar_SemGeneros_DevolveListaVazia` | Listagem vazia |
| `BuscarPorId_IdInexistente_LancaGeneroNaoEncontrado` | C08 / 105 |
| `Inserir_NomeJaCadastrado_LancaNomeDuplicadoENaoGrava` | C08 / 107 (sem chamar `InserirAsync`) |
| `Inserir_RepositoryLancaRegistroDuplicado_LancaNomeDuplicado` | C08 / 107 (corrida no UNIQUE) |
| `Inserir_NomeLivre_DevolveGeneroComIdGeradoENomeSemEspacos` | C08 / RC15 |
| `Alterar_IdInexistente_LancaGeneroNaoEncontradoENaoAltera` | C08 / 105 |
| `Alterar_NomeDeOutroGenero_LancaNomeDuplicadoENaoAltera` | C08 / 107 |
| `Alterar_MantendoOProprioNome_AceitaEChamaAlterar` | C08 / RC15 (ignora o próprio id) |
| `Excluir_GeneroComJogos_LancaPossuiJogosENaoExclui` | C08 / 108 (sem chamar `ExcluirAsync`) |
| `Excluir_GeneroSemJogos_ChamaExcluir` | C08 |
| `Excluir_IdInexistente_LancaGeneroNaoEncontradoENaoExclui` | C08 / 105 |
| **CondicaoJogoServiceTests** | |
| `Listar_DevolveAsCondicoesComAsChavesFixas` | Domínio com chave fixa |
| **AutenticacaoServiceTests** | |
| `CadastrarCliente_EmailLivre_GravaClienteAtivoComSenhaEmHash` | C01 / RC01 |
| `CadastrarCliente_EmailJaCadastrado_LancaEmailJaCadastradoENaoGrava` | C01 / 106 |
| `CadastrarCliente_RepositoryLancaRegistroDuplicado_LancaEmailJaCadastrado` | C01 / 106 (corrida) |
| **PedidoServiceTests** | |
| `FinalizarCompra_ItensValidos_CalculaTotalPeloPrecoDoBancoEBaixaEstoque` | C04 / RC04, RC05, RC07 |
| `FinalizarCompra_MesmoJogoRepetido_ConsolidaNumUnicoItem` | C04 / RC09 |
| `FinalizarCompra_JogoInativo_LancaJogoIndisponivelSemGravar` | C04 / 110 |
| `FinalizarCompra_JogoInexistente_LancaJogoIndisponivelSemGravar` | C04 / 110 |
| `FinalizarCompra_QuantidadeAcimaDoEstoque_LancaEstoqueInsuficienteSemGravar` | C04 / 111 |
| `ListarMeusPedidos_ConsultaSoOUsuarioLogadoEMontaSituacaoEItensComLinq` | C05 / RC10 |
| `ListarMeusPedidos_SemPedidos_DevolveListaVaziaSemConsultarItens` | C05 |
| `BuscarPorId_IdInexistente_LancaPedidoNaoEncontrado` | C06 / 109 |
| `BuscarPorId_PedidoDeOutroUsuario_LancaPedidoDeOutroUsuario` | C06 / 113 / RC11 |
| `BuscarPorId_PedidoDoProprioCliente_DevolveODetalheSemConsultarUsuarios` | C06 |
| `BuscarPorId_AdministradorPedidoDeOutroCliente_DevolveODetalheComNomeDoCliente` | C06 / RC12 |
| `Listar_SemFiltro_DevolveTodosOsPedidosComONomeDoClienteComLinq` | C07 / RC13 |
| `Listar_FiltroPorSituacao_RepositoryRecebeASituacao` | C07 / RC13 |
| `Listar_SituacaoInexistente_LancaSituacaoNaoEncontrada` | C07 / 112 |
| `AlterarSituacao_PedidoInexistente_LancaPedidoNaoEncontradoENaoGrava` | C07 / 109 |
| `AlterarSituacao_SituacaoInexistente_LancaSituacaoNaoEncontradaENaoGrava` | C07 / 112 |
| `AlterarSituacao_DadosValidos_GravaNovaSituacaoEDevolveODetalhe` | C07 / RC14 |
| **FinalizarPedidoRequestValidatorTests** | |
| `Validar_ItensValidos_NaoTemErros` | C04 / formato |
| `Validar_ListaVazia_TemErroEmItens` | C04 / 3 |
| `Validar_QuantidadeForaDaFaixa_TemErro` (0 e 11) | C04 / 3 |
| `Validar_JogoRepetidoSomandoMaisDeDez_TemErroDeQuantidadeTotal` | RC09 / 3 |
| `Validar_JogoRepetidoSomandoAteDez_EhValido` | RC09 |

### 7.2 Teste de rede de segurança (Aula 9, Etapa 4)

1. A checagem de nome duplicado em `PlataformaService.InserirAsync` foi comentada temporariamente.
2. `dotnet test`: **1 falha em 40**, `Inserir_NomeJaCadastrado_LancaNomeDuplicadoENaoGrava`. O teste detecta a quebra da regra.
3. A alteração foi desfeita (`git diff` vazio) e `dotnet test` voltou a **40/40**.

### 7.3 Teste de ponta a ponta (API real + MySQL 8.4)

| Passo | Esperado | Obtido |
| --- | --- | --- |
| Cadastro de cliente | 201 e sessão ativa | ✔ |
| E-mail repetido / senha curta | 409 (106) / 400 (3) | ✔ |
| Compra de 2 unidades (estoque 5) | 201, estoque 5 → 3, 1 pedido e 1 item gravados, total pelo preço do banco | ✔ |
| Compra acima do estoque | 409 (111), banco inalterado | ✔ |
| Jogo inativo / esgotado | 400 (110) / 409 (111) | ✔ |
| Quantidade 11 / lista vazia / jogo repetido somando 11 | 400 (3) | ✔ |
| Sem sessão | 401 (4) | ✔ |
| Jogo repetido somando 3 | 201 com um único item de 3 unidades | ✔ |
| Meus pedidos | 200, do mais recente para o mais antigo | ✔ |
| Reativação pelo administrador (`PUT` com `ativo: true`) | `st_ativo` 0 → 1 e jogo visível no catálogo; `DELETE` volta a 0 e 404 público | ✔ |

Versão Completa (14/12/2026, banco `retrogames` criado com 01 → 02 → 04, um administrador e dois clientes, A e B):

| Passo | Esperado | Obtido |
| --- | --- | --- |
| C06: cliente A abre o próprio pedido | 200, `nomeUsuario` vazio | ✔ |
| C06: cliente B abre o pedido de A | 403 (113) | ✔ |
| C06: administrador abre o pedido de A | 200, `nomeUsuario` = "Cliente A" | ✔ |
| C06: pedido inexistente / sem sessão | 404 (109) / 401 (4) | ✔ |
| C07: `GET /api/SituacaoPedido` administrador / cliente | 200 com as 4 situações / 403 (5) | ✔ |
| C07: `GET /api/Pedido?idSituacao=1` / `?idSituacao=9` / cliente | 200 só Pendentes / 404 (112) / 403 (5) | ✔ |
| C07: `PUT .../situacao` para 2 (Pago) | 200, `descricaoSituacao` = "Pago" e o pedido aparece em `?idSituacao=2` | ✔ |
| C07: situação 9 / pedido inexistente / situação 0 / cliente | 404 (112) / 404 (109) / 400 (3) / 403 (5) | ✔ |
| C08: `GET /api/Genero/{id}` existente / inexistente | 200 / 404 (105) | ✔ |
| C08: incluir "  Puzzle  " | 201, nome gravado sem espaços | ✔ |
| C08: nome repetido / vazio / cliente / sem sessão | 409 (107) / 400 (3) / 403 (5) / 401 (4) | ✔ |
| C08: alterar com acento ("Estratégia") / para "RPG" (já existe) / id inexistente | 200 / 409 (107) / 404 (105) | ✔ |
| C08: excluir gênero com jogos / sem jogos / de novo | 409 (108) / 200 / 404 (105) | ✔ |
