import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { obterMensagemErro } from '../../api/erros'
import useAutenticacao from '../../hooks/useAutenticacao'

function Cadastro() {
  const [nome, setNome] = useState('')
  const [email, setEmail] = useState('')
  const [senha, setSenha] = useState('')
  const [carregando, setCarregando] = useState(false)
  const [erro, setErro] = useState('')

  const navegar = useNavigate()
  const { cadastrar } = useAutenticacao()

  async function aoEnviar(evento) {
    evento.preventDefault()
    setErro('')
    setCarregando(true)

    try {
      await cadastrar(nome, email, senha)
      navegar('/', { replace: true })
    } catch (erroCadastro) {
      setErro(obterMensagemErro(erroCadastro))
    } finally {
      setCarregando(false)
    }
  }

  return (
    <div className="row justify-content-center">
      <section className="col-12 col-md-6 col-lg-4">
        <h1>Criar conta</h1>

        <form onSubmit={aoEnviar}>
          <div className="mb-3">
            <label className="form-label" htmlFor="nome">
              Nome
            </label>
            <input
              className="form-control"
              id="nome"
              type="text"
              autoComplete="name"
              maxLength={180}
              value={nome}
              onChange={(evento) => setNome(evento.target.value)}
              required
            />
          </div>

          <div className="mb-3">
            <label className="form-label" htmlFor="email">
              E-mail
            </label>
            <input
              className="form-control"
              id="email"
              type="email"
              autoComplete="email"
              maxLength={256}
              value={email}
              onChange={(evento) => setEmail(evento.target.value)}
              required
            />
          </div>

          <div className="mb-3">
            <label className="form-label" htmlFor="senha">
              Senha
            </label>
            <input
              className="form-control"
              id="senha"
              type="password"
              autoComplete="new-password"
              value={senha}
              onChange={(evento) => setSenha(evento.target.value)}
              required
            />
          </div>

          {erro && (
            <div className="alert alert-danger" role="alert">
              {erro}
            </div>
          )}

          <button
            className="btn btn-primary"
            type="submit"
            disabled={carregando}
          >
            {carregando ? 'Criando conta...' : 'Criar conta'}
          </button>
        </form>
      </section>
    </div>
  )
}

export default Cadastro