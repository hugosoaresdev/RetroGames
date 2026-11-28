const CHAVE_CARRINHO = 'retrogames.carrinho'

export function obterItensCarrinho() {
  try {
    const itens = JSON.parse(localStorage.getItem(CHAVE_CARRINHO) ?? '[]')
    return Array.isArray(itens) ? itens : []
  } catch {
    return []
  }
}

function salvarItensCarrinho(itens) {
  localStorage.setItem(CHAVE_CARRINHO, JSON.stringify(itens))
}

export function adicionarJogoAoCarrinho(jogo) {
  if (jogo.quantidadeEstoque <= 0) {
    return false
  }

  const itens = obterItensCarrinho()
  const itemExistente = itens.find((item) => item.id === jogo.id)

  if (itemExistente) {
    if (itemExistente.quantidade >= 10) {
      return false
    }

    itemExistente.quantidade += 1
  } else {
    itens.push({
      id: jogo.id,
      nome: jogo.nome,
      preco: jogo.preco,
      quantidade: 1,
    })
  }

  salvarItensCarrinho(itens)
  return true
}

export function atualizarQuantidadeCarrinho(id, quantidade) {
  const quantidadeValida = Math.min(10, Math.max(1, Number(quantidade)))
  const itens = obterItensCarrinho().map((item) =>
    item.id === id
      ? { ...item, quantidade: quantidadeValida }
      : item,
  )

  salvarItensCarrinho(itens)
}

export function removerJogoDoCarrinho(id) {
  const itens = obterItensCarrinho().filter((item) => item.id !== id)
  salvarItensCarrinho(itens)
}

export function limparCarrinho() {
  localStorage.removeItem(CHAVE_CARRINHO)
}