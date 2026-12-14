import { useEffect, useRef, useState } from 'react'
import { obterErrosDosCampos, obterMensagemErro } from '../../api/erros'
import { generoApi } from '../../api/servicos'
import { Carregando, EstadoVazio, MensagemErro } from '../../components/MensagensEstado'
import { useTituloPagina } from '../../hooks/useTituloPagina'

const FORMULARIO_VAZIO = { nome: '' }

/** C08: administração de gêneros (rota "/admin/generos"): listar, incluir, editar e excluir. */
export default function Genero() {
  useTituloPagina('Gêneros · Administração')
  const [generos, setGeneros] = useState([])
  const [carregando, setCarregando] = useState(true)
  const [erroLista, setErroLista] = useState('')
  const [tentativa, setTentativa] = useState(0)

  const [formulario, setFormulario] = useState(FORMULARIO_VAZIO)
  const [idEmEdicao, setIdEmEdicao] = useState(null)
  const [errosCampos, setErrosCampos] = useState({})
  const [erroGeral, setErroGeral] = useState('')
  const [sucesso, setSucesso] = useState('')
  const [salvando, setSalvando] = useState(false)
  const [idExcluindo, setIdExcluindo] = useState(null)
  const campoNome = useRef(null)

  useEffect(() => {
    let ativo = true
    setCarregando(true)
    setErroLista('')
    generoApi
      .listar()
      .then((dados) => ativo && setGeneros(dados))
      .catch((falha) => ativo && setErroLista(obterMensagemErro(falha)))
      .finally(() => ativo && setCarregando(false))
    return () => {
      ativo = false
    }
  }, [tentativa])

  const recarregar = () => setTentativa((n) => n + 1)

  function alterarCampo(evento) {
    const { name, value } = evento.target
    setFormulario((atual) => ({ ...atual, [name]: value }))
    // O erro do campo some assim que o usuário começa a corrigi-lo.
    setErrosCampos((atuais) => ({ ...atuais, [name]: undefined }))
  }

  function limparFormulario() {
    setFormulario(FORMULARIO_VAZIO)
    setIdEmEdicao(null)
    setErrosCampos({})
    setErroGeral('')
  }

  function editar(genero) {
    setFormulario({ nome: genero.nome })
    setIdEmEdicao(genero.id)
    setErrosCampos({})
    setErroGeral('')
    setSucesso('')
    campoNome.current?.focus()
  }

  async function aoSalvar(evento) {
    evento.preventDefault()
    setSalvando(true)
    setErrosCampos({})
    setErroGeral('')
    setSucesso('')

    const dados = { nome: formulario.nome }

    try {
      if (idEmEdicao) {
        await generoApi.alterar(idEmEdicao, dados)
        setSucesso(`Gênero "${dados.nome.trim()}" alterado.`)
      } else {
        await generoApi.inserir(dados)
        setSucesso(`Gênero "${dados.nome.trim()}" cadastrado.`)
      }
      limparFormulario()
      recarregar()
    } catch (falha) {
      // 107: já existe um gênero com este nome.
      setErrosCampos(obterErrosDosCampos(falha))
      setErroGeral(obterMensagemErro(falha))
    } finally {
      setSalvando(false)
    }
  }

  async function excluir(genero) {
    if (!window.confirm(`Excluir o gênero "${genero.nome}"? Esta ação não pode ser desfeita.`)) {
      return
    }
    setIdExcluindo(genero.id)
    setErroGeral('')
    setSucesso('')
    try {
      await generoApi.excluir(genero.id)
      setSucesso(`Gênero "${genero.nome}" excluído.`)
      if (idEmEdicao === genero.id) {
        limparFormulario()
      }
      recarregar()
    } catch (falha) {
      // 108: existem jogos com este gênero e ele não pode ser excluído.
      setErroGeral(obterMensagemErro(falha))
    } finally {
      setIdExcluindo(null)
    }
  }

  return (
    <>
      <header className="mb-4">
        <p className="rg-eyebrow">Administração</p>
        <h1 className="rg-titulo-pagina">Gêneros</h1>
        <p className="rg-subtitulo">Cadastre os gêneros usados para classificar e filtrar os jogos do catálogo.</p>
      </header>

      {sucesso && <div className="alert alert-success" role="status">{sucesso}</div>}
      {erroGeral && <div className="alert alert-danger" role="alert">{erroGeral}</div>}

      <div className="row g-4">
        <div className="col-12 col-lg-4">
          <form className="rg-painel" onSubmit={aoSalvar} noValidate>
            <h2 className="h5 mb-3">{idEmEdicao ? 'Editar gênero' : 'Novo gênero'}</h2>

            <div className="mb-4">
              <label htmlFor="genero-nome" className="form-label">Nome</label>
              <input
                ref={campoNome}
                id="genero-nome"
                name="nome"
                className={`form-control ${errosCampos.nome ? 'is-invalid' : ''}`}
                value={formulario.nome}
                onChange={alterarCampo}
                maxLength={100}
                placeholder="Ex.: Plataforma"
                aria-describedby="genero-nome-erro"
              />
              <div id="genero-nome-erro" className="invalid-feedback">{errosCampos.nome}</div>
            </div>

            <div className="d-flex flex-wrap gap-2">
              <button type="submit" className="btn btn-primary flex-grow-1" disabled={salvando}>
                {salvando ? 'Salvando...' : idEmEdicao ? 'Salvar alterações' : 'Cadastrar'}
              </button>
              {idEmEdicao && (
                <button type="button" className="btn btn-outline-light" onClick={limparFormulario} disabled={salvando}>
                  Cancelar
                </button>
              )}
            </div>
          </form>
        </div>

        <div className="col-12 col-lg-8">
          {carregando && <Carregando texto="Carregando gêneros..." />}
          {!carregando && erroLista && <MensagemErro mensagem={erroLista} aoTentarNovamente={recarregar} />}
          {!carregando && !erroLista && generos.length === 0 && (
            <EstadoVazio
              titulo="Nenhum gênero cadastrado"
              descricao="Use o formulário ao lado para cadastrar o primeiro gênero."
            />
          )}
          {!carregando && !erroLista && generos.length > 0 && (
            <div className="rg-painel p-0">
              <div className="table-responsive">
                <table className="table table-hover">
                  <caption className="visually-hidden">Gêneros cadastrados</caption>
                  <thead>
                    <tr>
                      <th scope="col">Nome</th>
                      <th scope="col" className="text-end">Ações</th>
                    </tr>
                  </thead>
                  <tbody>
                    {generos.map((genero) => (
                      <tr key={genero.id} className={idEmEdicao === genero.id ? 'table-active' : ''}>
                        <td className="fw-semibold">{genero.nome}</td>
                        <td className="text-end text-nowrap">
                          <button
                            type="button"
                            className="btn btn-outline-light btn-sm me-2"
                            onClick={() => editar(genero)}
                            aria-label={`Editar ${genero.nome}`}
                          >
                            Editar
                          </button>
                          <button
                            type="button"
                            className="btn btn-outline-danger btn-sm"
                            onClick={() => excluir(genero)}
                            disabled={idExcluindo === genero.id}
                            aria-label={`Excluir ${genero.nome}`}
                          >
                            {idExcluindo === genero.id ? 'Excluindo...' : 'Excluir'}
                          </button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          )}
        </div>
      </div>
    </>
  )
}
