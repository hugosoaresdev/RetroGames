import axios from 'axios'

const api = axios.create({
  baseURL: '/api',
  withCredentials: true,
})

function obterCookie(nome) {
  const cookie = document.cookie
    .split('; ')
    .find((item) => item.startsWith(`${nome}=`))

  return cookie
    ? decodeURIComponent(cookie.substring(nome.length + 1))
    : null
}

api.interceptors.request.use(async (config) => {
  const metodo = config.method?.toLowerCase()
  const alteraDados = ['post', 'put', 'patch', 'delete'].includes(metodo)

  if (!alteraDados) {
    return config
  }

  let token = obterCookie('XSRF-TOKEN')

  if (!token) {
    await api.get('/Autenticacao/csrf')
    token = obterCookie('XSRF-TOKEN')
  }

  if (token) {
    config.headers['X-CSRF-TOKEN'] = token
  }

  return config
})

api.interceptors.response.use(
  (resposta) => resposta,
  (erro) => {
    const url = erro.config?.url ?? ''
    const ehRotaEsperada =
      url.endsWith('/Autenticacao/eu') ||
      url.endsWith('/Autenticacao/login')

    if (erro.response?.status === 401 && !ehRotaEsperada) {
      window.dispatchEvent(new Event('sessao:expirada'))
    }

    return Promise.reject(erro)
  },
)

export default api