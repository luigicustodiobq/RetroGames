// Cor e texto de apoio de cada situação de pedido (Heurística #2: linguagem do usuário).
// Usado em Meus pedidos, no Detalhe do pedido e na gestão de pedidos do administrador.
export const SITUACOES = {
  Pendente: { classe: 'rg-situacao-pendente', dica: 'Aguardando a confirmação do pagamento.' },
  Pago: { classe: 'rg-situacao-pago', dica: 'Pagamento confirmado. Estamos separando seu pedido.' },
  Enviado: { classe: 'rg-situacao-enviado', dica: 'Pedido a caminho do seu endereço.' },
  Cancelado: { classe: 'rg-situacao-cancelado', dica: 'Este pedido foi cancelado.' },
}

/** Classe e dica da situação, com um visual neutro para uma situação desconhecida. */
export function obterSituacao(descricao) {
  return SITUACOES[descricao] ?? { classe: 'rg-badge-inativo', dica: '' }
}
