import { useEffect, useState } from 'react'
import { Link, useSearchParams } from 'react-router-dom'
import { obterMensagemErro } from '../../api/erros'
import { pedidoApi, situacaoPedidoApi } from '../../api/servicos'
import { Carregando, EstadoVazio, MensagemErro } from '../../components/MensagensEstado'
import { useTituloPagina } from '../../hooks/useTituloPagina'
import { formatarDataHora, formatarPreco } from '../../lib/formato'
import { obterSituacao } from '../../lib/situacoes'

/**
 * C07: gestão de pedidos pelo administrador (rota "/admin/pedidos").
 * Lista todos os pedidos, filtra pela situação (guardada na URL, ?idSituacao=) e muda a situação de cada um.
 */
export default function Pedidos() {
  useTituloPagina('Pedidos · Administração')
  const [parametros, setParametros] = useSearchParams()
  const idSituacaoFiltro = parametros.get('idSituacao') ?? ''

  const [situacoes, setSituacoes] = useState([])
  const [pedidos, setPedidos] = useState([])
  const [carregando, setCarregando] = useState(true)
  const [erroLista, setErroLista] = useState('')
  const [tentativa, setTentativa] = useState(0)

  // Situação escolhida em cada linha antes de salvar: { [idPedido]: idSituacao }.
  const [escolhas, setEscolhas] = useState({})
  const [idSalvando, setIdSalvando] = useState(null)
  const [sucesso, setSucesso] = useState('')
  const [erroGeral, setErroGeral] = useState('')

  useEffect(() => {
    situacaoPedidoApi
      .listar()
      .then(setSituacoes)
      .catch((falha) => setErroGeral(obterMensagemErro(falha)))
  }, [])

  useEffect(() => {
    let ativo = true
    setCarregando(true)
    setErroLista('')
    pedidoApi
      .listar(idSituacaoFiltro)
      .then((dados) => {
        if (!ativo) return
        setPedidos(dados)
        setEscolhas({})
      })
      .catch((falha) => ativo && setErroLista(obterMensagemErro(falha)))
      .finally(() => ativo && setCarregando(false))
    return () => {
      ativo = false
    }
  }, [idSituacaoFiltro, tentativa])

  const recarregar = () => setTentativa((n) => n + 1)

  function filtrar(evento) {
    const valor = evento.target.value
    setSucesso('')
    setErroGeral('')
    setParametros(valor ? { idSituacao: valor } : {})
  }

  async function salvarSituacao(pedido) {
    const idNovaSituacao = Number(escolhas[pedido.id])
    const novaSituacao = situacoes.find((s) => s.id === idNovaSituacao)
    if (!novaSituacao) return

    // Heurística #5 (prevenção de erros): cancelar um pedido pede confirmação.
    if (novaSituacao.descricao === 'Cancelado'
      && !window.confirm(`Cancelar o pedido nº ${pedido.id} de ${pedido.nomeUsuario}?`)) {
      return
    }

    setIdSalvando(pedido.id)
    setSucesso('')
    setErroGeral('')
    try {
      await pedidoApi.alterarSituacao(pedido.id, idNovaSituacao)
      setSucesso(`Pedido nº ${pedido.id}: situação alterada de "${pedido.descricaoSituacao}" para "${novaSituacao.descricao}".`)
      recarregar()
    } catch (falha) {
      // 109 (pedido não encontrado) ou 112 (situação não encontrada).
      setErroGeral(obterMensagemErro(falha))
    } finally {
      setIdSalvando(null)
    }
  }

  const descricaoFiltro = situacoes.find((s) => String(s.id) === idSituacaoFiltro)?.descricao

  return (
    <>
      <header className="mb-4">
        <p className="rg-eyebrow">Administração</p>
        <h1 className="rg-titulo-pagina">Pedidos</h1>
        <p className="rg-subtitulo">Acompanhe os pedidos de todos os clientes e atualize a situação de cada um.</p>
      </header>

      {sucesso && <div className="alert alert-success" role="status">{sucesso}</div>}
      {erroGeral && <div className="alert alert-danger" role="alert">{erroGeral}</div>}

      <div className="rg-painel mb-3">
        <div className="row g-2 align-items-end">
          <div className="col-12 col-sm-6 col-md-4">
            <label htmlFor="filtro-situacao" className="form-label">Situação</label>
            <select id="filtro-situacao" className="form-select" value={idSituacaoFiltro} onChange={filtrar}>
              <option value="">Todas as situações</option>
              {situacoes.map((situacao) => (
                <option key={situacao.id} value={situacao.id}>{situacao.descricao}</option>
              ))}
            </select>
          </div>
          {!carregando && !erroLista && (
            <div className="col-12 col-sm-6 col-md-8 text-sm-end rg-meta" aria-live="polite">
              {pedidos.length} {pedidos.length === 1 ? 'pedido encontrado' : 'pedidos encontrados'}
            </div>
          )}
        </div>
      </div>

      {carregando && <Carregando texto="Carregando pedidos..." />}
      {!carregando && erroLista && <MensagemErro mensagem={erroLista} aoTentarNovamente={recarregar} />}
      {!carregando && !erroLista && pedidos.length === 0 && (
        <EstadoVazio
          icone="📦"
          titulo={descricaoFiltro ? `Nenhum pedido na situação "${descricaoFiltro}"` : 'Nenhum pedido feito ainda'}
          descricao={descricaoFiltro ? 'Escolha outra situação no filtro acima.' : 'Os pedidos dos clientes aparecerão aqui.'}
          textoAcao={descricaoFiltro ? 'Ver todas as situações' : undefined}
          aoClicar={() => setParametros({})}
        />
      )}

      {!carregando && !erroLista && pedidos.length > 0 && (
        <div className="rg-painel p-0">
          <div className="table-responsive">
            <table className="table table-hover align-middle mb-0">
              <caption className="visually-hidden">Pedidos dos clientes</caption>
              <thead>
                <tr>
                  <th scope="col">Pedido</th>
                  <th scope="col" className="d-none d-md-table-cell">Data</th>
                  <th scope="col">Cliente</th>
                  <th scope="col" className="text-end">Total</th>
                  <th scope="col">Situação</th>
                  <th scope="col">Alterar situação</th>
                </tr>
              </thead>
              <tbody>
                {pedidos.map((pedido) => {
                  const situacao = obterSituacao(pedido.descricaoSituacao)
                  const escolhida = escolhas[pedido.id] ?? String(pedido.idSituacaoPedido)
                  const mudou = escolhida !== String(pedido.idSituacaoPedido)
                  return (
                    <tr key={pedido.id}>
                      <td>
                        <Link to={`/pedidos/${pedido.id}`} aria-label={`Ver detalhes do pedido nº ${pedido.id}`}>
                          nº {pedido.id}
                        </Link>
                      </td>
                      <td className="d-none d-md-table-cell text-nowrap">{formatarDataHora(pedido.dataPedido)}</td>
                      <td>{pedido.nomeUsuario}</td>
                      <td className="text-end text-nowrap">{formatarPreco(pedido.valorTotal)}</td>
                      <td><span className={`badge ${situacao.classe}`}>{pedido.descricaoSituacao}</span></td>
                      <td>
                        <div className="d-flex gap-2">
                          <label htmlFor={`situacao-${pedido.id}`} className="visually-hidden">
                            Nova situação do pedido nº {pedido.id}
                          </label>
                          <select
                            id={`situacao-${pedido.id}`}
                            className="form-select form-select-sm"
                            style={{ minWidth: '8.5rem' }}
                            value={escolhida}
                            onChange={(evento) => setEscolhas((atuais) => ({ ...atuais, [pedido.id]: evento.target.value }))}
                            disabled={idSalvando === pedido.id}
                          >
                            {situacoes.map((s) => (
                              <option key={s.id} value={s.id}>{s.descricao}</option>
                            ))}
                          </select>
                          <button
                            type="button"
                            className="btn btn-primary btn-sm"
                            onClick={() => salvarSituacao(pedido)}
                            disabled={!mudou || idSalvando === pedido.id}
                          >
                            {idSalvando === pedido.id ? 'Salvando...' : 'Salvar'}
                          </button>
                        </div>
                      </td>
                    </tr>
                  )
                })}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </>
  )
}
