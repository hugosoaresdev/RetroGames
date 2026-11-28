import { useEffect, useState } from 'react'
import { obterMensagemErro } from '../../api/erros'
import { pedidoApi } from '../../api/servicos'
import {
  Carregando,
  EstadoVazio,
  MensagemErro,
} from '../../components/MensagensEstado'
import { formatarPreco } from '../../lib/formato'

function MeusPedidos() {
  const [pedidos, setPedidos] = useState([])
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState('')
  const [tentativa, setTentativa] = useState(0)

  useEffect(() => {
    let cancelado = false

    setCarregando(true)
    setErro('')

    pedidoApi
      .meus()
      .then((resultado) => {
        if (!cancelado) {
          setPedidos(resultado)
        }
      })
      .catch((erroRequisicao) => {
        if (!cancelado) {
          setErro(obterMensagemErro(erroRequisicao))
        }
      })
      .finally(() => {
        if (!cancelado) {
          setCarregando(false)
        }
      })

    return () => {
      cancelado = true
    }
  }, [tentativa])

  if (carregando) {
    return <Carregando texto="Carregando seus pedidos..." />
  }

  if (erro) {
    return (
      <MensagemErro
        mensagem={erro}
        aoTentarNovamente={() =>
          setTentativa((valorAtual) => valorAtual + 1)
        }
      />
    )
  }

  return (
    <section className="tela-compras">
      <h1>Meus pedidos</h1>

      {pedidos.length === 0 ? (
        <EstadoVazio titulo="Você ainda não fez pedidos">
          Seus pedidos aparecerão aqui após a compra.
        </EstadoVazio>
      ) : (
        pedidos.map((pedido) => (
          <article className="card mb-4" key={pedido.id}>
            <div className="card-body">
              <h2 className="card-title h4">Pedido #{pedido.id}</h2>

              <p className="mb-1">
                Situação: <strong>{pedido.situacao}</strong>
              </p>

              <p>
                Data:{' '}
                <time dateTime={pedido.dataPedido}>
                  {new Date(pedido.dataPedido).toLocaleString('pt-BR')}
                </time>
              </p>

              <h3 className="h5">Itens</h3>

              <ul className="list-group mb-3">
                {pedido.itens.map((item) => (
                  <li
                    className="list-group-item d-flex justify-content-between"
                    key={item.idJogo}
                  >
                    <span>
                      {item.nomeJogo} — {item.quantidade} ×{' '}
                      {formatarPreco(item.precoPago)}
                    </span>
                    <strong>
                      {formatarPreco(item.quantidade * item.precoPago)}
                    </strong>
                  </li>
                ))}
              </ul>

              <p className="mb-0">
                Total do pedido: <strong>{formatarPreco(pedido.total)}</strong>
              </p>
            </div>
          </article>
        ))
      )}
    </section>
  )
}

export default MeusPedidos