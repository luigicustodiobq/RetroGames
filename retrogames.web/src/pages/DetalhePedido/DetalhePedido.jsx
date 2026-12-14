import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { obterMensagemErro } from '../../api/erros'
import { pedidoApi } from '../../api/servicos'
import { Carregando, EstadoVazio, MensagemErro } from '../../components/MensagensEstado'
import { useAutenticacao } from '../../hooks/useAutenticacao'
import { useTituloPagina } from '../../hooks/useTituloPagina'
import { formatarDataHora, formatarPreco } from '../../lib/formato'
import { obterSituacao } from '../../lib/situacoes'

/**
 * C06: detalhe de um pedido (rota "/pedidos/:id", exige login).
 * O cliente só abre os próprios pedidos (a API responde 403 / código 113 para os de outro cliente);
 * o administrador abre qualquer um e vê também o nome do cliente.
 */
export default function DetalhePedido() {
  const { id } = useParams()
  useTituloPagina(`Pedido nº ${id}`)
  const { ehAdministrador } = useAutenticacao()
  const voltar = ehAdministrador
    ? { para: '/admin/pedidos', texto: 'Voltar à gestão de pedidos' }
    : { para: '/meus-pedidos', texto: 'Voltar a Meus pedidos' }

  const [pedido, setPedido] = useState(null)
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState('')
  const [semAcesso, setSemAcesso] = useState('')
  const [tentativa, setTentativa] = useState(0)

  useEffect(() => {
    let ativo = true
    setCarregando(true)
    setErro('')
    setSemAcesso('')
    pedidoApi
      .buscarPorId(id)
      .then((dados) => ativo && setPedido(dados))
      .catch((falha) => {
        if (!ativo) return
        // 404 (109, pedido inexistente) e 403 (113, pedido de outro cliente) não adiantam "tentar novamente".
        const status = falha?.response?.status
        if (status === 404 || status === 403 || status === 400) {
          setSemAcesso(status === 403 ? obterMensagemErro(falha) : 'Pedido não encontrado.')
        } else {
          setErro(obterMensagemErro(falha))
        }
      })
      .finally(() => ativo && setCarregando(false))
    return () => {
      ativo = false
    }
  }, [id, tentativa])

  if (carregando) {
    return <Carregando texto="Carregando o pedido..." />
  }

  if (semAcesso) {
    return (
      <EstadoVazio
        icone="🔒"
        titulo={semAcesso}
        descricao="Confira o número do pedido ou volte para a sua lista."
        textoAcao={voltar.texto}
        para={voltar.para}
      />
    )
  }

  if (erro) {
    return <MensagemErro mensagem={erro} aoTentarNovamente={() => setTentativa((n) => n + 1)} />
  }

  const situacao = obterSituacao(pedido.descricaoSituacao)
  const quantidadeItens = pedido.itens.reduce((soma, item) => soma + item.quantidade, 0)

  return (
    <>
      <nav aria-label="Trilha de navegação" className="mb-3">
        <Link to={voltar.para}>← {voltar.texto}</Link>
      </nav>

      <header className="mb-4 d-flex flex-column flex-md-row justify-content-between gap-3">
        <div>
          <p className="rg-eyebrow">{ehAdministrador ? 'Administração' : 'Minha conta'}</p>
          <h1 className="rg-titulo-pagina">Pedido nº {pedido.id}</h1>
          <p className="rg-subtitulo mb-0">
            Feito em {formatarDataHora(pedido.dataPedido)} · {quantidadeItens} {quantidadeItens === 1 ? 'item' : 'itens'}
            {pedido.nomeUsuario && <> · Cliente: <strong>{pedido.nomeUsuario}</strong></>}
          </p>
        </div>
        <div className="text-md-end">
          <span className={`badge ${situacao.classe} mb-1 fs-6`}>{pedido.descricaoSituacao}</span>
          <p className="rg-meta mb-0">{situacao.dica}</p>
        </div>
      </header>

      <section className="rg-painel" aria-labelledby="titulo-itens">
        <h2 id="titulo-itens" className="h5 mb-3">Itens do pedido</h2>
        <div className="table-responsive">
          <table className="table">
            <caption className="visually-hidden">Itens do pedido {pedido.id}</caption>
            <thead>
              <tr>
                <th scope="col">Jogo</th>
                <th scope="col" className="text-end">Qtd.</th>
                <th scope="col" className="text-end d-none d-sm-table-cell">Preço pago</th>
                <th scope="col" className="text-end">Subtotal</th>
              </tr>
            </thead>
            <tbody>
              {pedido.itens.map((item) => (
                <tr key={item.idJogo}>
                  <td>
                    <Link to={`/jogos/${item.idJogo}`}>{item.nomeJogo}</Link>
                  </td>
                  <td className="text-end">{item.quantidade}</td>
                  <td className="text-end text-nowrap d-none d-sm-table-cell">{formatarPreco(item.valorUnitario)}</td>
                  <td className="text-end text-nowrap">{formatarPreco(item.subtotal)}</td>
                </tr>
              ))}
            </tbody>
            <tfoot>
              <tr>
                <th scope="row" colSpan={3} className="text-end border-0 d-none d-sm-table-cell">Total</th>
                <th scope="row" colSpan={2} className="text-end border-0 d-sm-none">Total</th>
                <td className="text-end border-0 rg-preco text-nowrap">{formatarPreco(pedido.valorTotal)}</td>
              </tr>
            </tfoot>
          </table>
        </div>
        <p className="rg-meta mb-0">O preço pago é o do momento da compra e não muda se o jogo mudar de preço depois.</p>
      </section>
    </>
  )
}
