/**
 * Campo de quantidade com botões − e + (área de toque de 44px).
 * O rótulo é um <label htmlFor> ligado ao input, visível só para leitores de tela.
 * Com "idErro", o input fica marcado como inválido e aponta para a mensagem de erro.
 */
export default function SeletorQuantidade({
  id, valor, minimo = 1, maximo, aoMudar, rotulo = 'Quantidade', desabilitado = false, idErro,
}) {
  return (
    <>
      <label htmlFor={id} className="visually-hidden">{rotulo}</label>
      <div className="input-group rg-quantidade">
        <button
          type="button"
          className="btn btn-outline-light"
          onClick={() => aoMudar(valor - 1)}
          disabled={desabilitado || valor <= minimo}
          aria-label={`Diminuir ${rotulo.toLowerCase()}`}
        >
          −
        </button>
        <input
          id={id}
          type="number"
          inputMode="numeric"
          className={`form-control ${idErro ? 'is-invalid' : ''}`}
          min={minimo}
          max={maximo}
          value={valor}
          disabled={desabilitado}
          aria-invalid={idErro ? true : undefined}
          aria-describedby={idErro}
          onChange={(e) => aoMudar(Number(e.target.value))}
        />
        <button
          type="button"
          className="btn btn-outline-light"
          onClick={() => aoMudar(valor + 1)}
          disabled={desabilitado || valor >= maximo}
          aria-label={`Aumentar ${rotulo.toLowerCase()}`}
        >
          +
        </button>
      </div>
    </>
  )
}
