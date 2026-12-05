// Comunicação com a API REST e controle da sessão (token JWT).
// Usado por todas as telas.

const CHAVE_SESSAO = 'taskflow.sessao';

/** Erro devolvido pela API no formato ProblemDetails. */
class ApiError extends Error {
  constructor(status, problem) {
    super(problem?.detail || problem?.title || 'Ocorreu um erro inesperado.');
    this.status = status;
    this.problem = problem || {};
    this.errors = problem?.errors || {};
  }
}

const Sessao = {
  /** Retorna a sessão salva, ou null se não houver ou se o token já expirou (RN05). */
  obter() {
    try {
      const sessao = JSON.parse(localStorage.getItem(CHAVE_SESSAO));
      if (!sessao || new Date(sessao.expiraEmUtc) <= new Date()) {
        localStorage.removeItem(CHAVE_SESSAO);
        return null;
      }
      return sessao;
    } catch {
      return null;
    }
  },
  salvar(respostaLogin) {
    localStorage.setItem(CHAVE_SESSAO, JSON.stringify(respostaLogin));
  },
  atualizarUsuario(usuario) {
    const sessao = this.obter();
    if (sessao) this.salvar({ ...sessao, usuario });
  },
  sair() {
    localStorage.removeItem(CHAVE_SESSAO);
    window.location.href = '/';
  },
};

const Api = {
  async requisitar(metodo, caminho, corpo) {
    const sessao = Sessao.obter();
    const headers = { Accept: 'application/json' };
    if (sessao) headers.Authorization = `Bearer ${sessao.token}`;
    if (corpo !== undefined) headers['Content-Type'] = 'application/json';

    let resposta;
    try {
      resposta = await fetch(`/api${caminho}`, {
        method: metodo,
        headers,
        body: corpo !== undefined ? JSON.stringify(corpo) : undefined,
      });
    } catch {
      throw new ApiError(0, { detail: 'Não foi possível conectar à API. Verifique se ela está rodando.' });
    }

    // Token expirado ou inválido: volta para o login.
    if (resposta.status === 401 && sessao) {
      Sessao.sair();
      throw new ApiError(401, { detail: 'Sua sessão expirou. Faça login novamente.' });
    }

    if (resposta.status === 204) return null;
    const dados = await resposta.json().catch(() => null);
    if (!resposta.ok) throw new ApiError(resposta.status, dados);
    return dados;
  },
  get: (caminho) => Api.requisitar('GET', caminho),
  post: (caminho, corpo) => Api.requisitar('POST', caminho, corpo),
  put: (caminho, corpo) => Api.requisitar('PUT', caminho, corpo),
  patch: (caminho, corpo) => Api.requisitar('PATCH', caminho, corpo),
  delete: (caminho) => Api.requisitar('DELETE', caminho),
};

/** Utilitários de formulário e interface compartilhados. */
const UI = {
  /** Limpa as mensagens de erro de um formulário. */
  limparErros(form) {
    form.querySelectorAll('.campo').forEach((c) => c.classList.remove('invalido'));
    form.querySelectorAll('[data-erro]').forEach((el) => (el.textContent = ''));
  },

  /** Mostra os erros da API ao lado de cada campo; o que não tem campo vai para o erro geral. */
  mostrarErros(form, erro) {
    this.limparErros(form);
    let algumNoCampo = false;

    for (const [campo, mensagens] of Object.entries(erro.errors || {})) {
      const alvo = form.querySelector(`[data-erro="${campo}"]`);
      if (!alvo) continue;
      alvo.textContent = mensagens.join(' ');
      alvo.closest('.campo')?.classList.add('invalido');
      algumNoCampo = true;
    }

    const geral = form.querySelector('[data-erro="geral"]');
    if (geral && !algumNoCampo) geral.textContent = erro.message;
  },

  toast(mensagem, tipo = 'ok') {
    let el = document.querySelector('.toast');
    if (!el) {
      el = document.createElement('div');
      el.className = 'toast';
      el.setAttribute('role', 'status');
      document.body.appendChild(el);
    }
    el.textContent = mensagem;
    el.classList.toggle('erro', tipo === 'erro');
    el.classList.add('visivel');
    clearTimeout(el._timer);
    el._timer = setTimeout(() => el.classList.remove('visivel'), 3500);
  },

  /** Cria um elemento com classe e texto (textContent evita injeção de HTML). */
  el(tag, classe, texto) {
    const elemento = document.createElement(tag);
    if (classe) elemento.className = classe;
    if (texto !== undefined && texto !== null) elemento.textContent = texto;
    return elemento;
  },

  /** "2026-12-04" → "04/12/2026" */
  formatarData(iso) {
    if (!iso) return '';
    const [ano, mes, dia] = iso.split('-');
    return `${dia}/${mes}/${ano}`;
  },

  /** Data de hoje no formato AAAA-MM-DD, no fuso do navegador. */
  hojeIso() {
    const d = new Date();
    return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`;
  },

  async comBotaoOcupado(botao, acao) {
    const texto = botao.textContent;
    botao.disabled = true;
    botao.textContent = 'Aguarde...';
    try {
      return await acao();
    } finally {
      botao.disabled = false;
      botao.textContent = texto;
    }
  },
};
