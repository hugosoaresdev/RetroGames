import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { obterMensagemErro } from '../../api/erros'
import { pedidoApi } from '../../api/servicos'
import useAutenticacao from '../../hooks/useAutenticacao'
import {
  atualizarQuantidadeCarrinho,
  limparCarrinho,
  obterItensCarrinho,
  removerJogoDoCarrinho,
} from '../../lib/carrinho'
import { formatarPreco } from '../../lib/formato'

function Carrinho() {
  const [itens, setItens] = useState(obterItensCarrinho)
  const [finalizando, setFinalizando] = useState(false)
  const [erroCompra, setErroCompra] = useState('')
  const [mensagemSucesso, setMensagemSucesso] = useState('')

  const navegar = useNavigate()
  const {
    estaAutenticado,
    carregando: carregandoSessao,
  } = useAutenticacao()

  function alterarQuantidade(id, quantidade) {
    atualizarQuantidadeCarrinho(id, quantidade)
    setItens(obterItensCarrinho())
  }

  function removerItem(id) {
    removerJogoDoCarrinho(id)
    setItens(obterItensCarrinho())
  }

  async function finalizarCompra() {
    if (!estaAutenticado) {
      navegar(`/login?voltarPara=${encodeURIComponent('/carrinho')}`)
      return
    }

    setErroCompra('')
    setMensagemSucesso('')
    setFinalizando(true)

    try {
      const pedido = await pedidoApi.criar(itens)

      limparCarrinho()
      setItens([])
      setMensagemSucesso(
        `Pedido #${pedido.id} realizado. Total: ${formatarPreco(pedido.total)}`,
      )
    } catch (erro) {
      setErroCompra(obterMensagemErro(erro))
    } finally {
      setFinalizando(false)
    }
  }

  const total = itens.reduce(
    (soma, item) => soma + item.preco * item.quantidade,
    0,
  )

  if (itens.length === 0) {
    return (
      <section className="tela-compras">
        <h1>Carrinho</h1>

        {mensagemSucesso && (
          <p className="alert alert-success" role="status">
            {mensagemSucesso}
          </p>
        )}

        <p>Seu carrinho está vazio.</p>
        <Link className="btn btn-primary" to="/">
          Ver catálogo
        </Link>
      </section>
    )
  }

  return (
    <section className="tela-compras">
      <h1>Carrinho</h1>

      {erroCompra && (
        <p className="alert alert-danger" role="alert">
          {erroCompra}
        </p>
      )}

      <div className="table-responsive">
        <table className="table align-middle">
          <thead>
            <tr>
              <th scope="col">Jogo</th>
              <th scope="col">Preço</th>
              <th scope="col">Quantidade</th>
              <th scope="col">Subtotal</th>
              <th scope="col">Ação</th>
            </tr>
          </thead>

          <tbody>
            {itens.map((item) => (
              <tr key={item.id}>
                <th scope="row">{item.nome}</th>
                <td>{formatarPreco(item.preco)}</td>
                <td>
                  <select
                    className="form-select"
                    value={item.quantidade}
                    aria-label={`Quantidade de ${item.nome}`}
                    onChange={(evento) =>
                      alterarQuantidade(item.id, evento.target.value)
                    }
                  >
                    {Array.from({ length: 10 }, (_, indice) => indice + 1).map(
                      (quantidade) => (
                        <option key={quantidade} value={quantidade}>
                          {quantidade}
                        </option>
                      ),
                    )}
                  </select>
                </td>
                <td>{formatarPreco(item.preco * item.quantidade)}</td>
                <td>
                  <button
                    className="btn btn-outline-danger"
                    type="button"
                    onClick={() => removerItem(item.id)}
                  >
                    Remover
                  </button>
                </td>
              </tr>
            ))}
          </tbody>

          <tfoot>
            <tr>
              <th scope="row" colSpan="3">
                Total
              </th>
              <td>{formatarPreco(total)}</td>
              <td></td>
            </tr>
          </tfoot>
        </table>
      </div>

      <button
        className="btn btn-primary me-2"
        type="button"
        onClick={finalizarCompra}
        disabled={finalizando || carregandoSessao}
      >
        {finalizando
          ? 'Finalizando compra...'
          : estaAutenticado
            ? 'Finalizar compra'
            : 'Entrar para finalizar compra'}
      </button>

      <Link className="btn btn-outline-primary" to="/">
        Continuar comprando
      </Link>
    </section>
  )
}

export default Carrinho