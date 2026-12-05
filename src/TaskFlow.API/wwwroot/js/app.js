// Tela principal: painel, filtros, lista de tarefas, formulários, categorias e perfil.

const sessao = Sessao.obter();
if (!sessao) window.location.replace('/');

const $ = (id) => document.getElementById(id);

const ROTULO_STATUS = { Pendente: 'Pendente', EmAndamento: 'Em andamento', Concluida: 'Concluída' };
const ROTULO_PRIORIDADE = { Baixa: 'Baixa', Media: 'Média', Alta: 'Alta' };

// Próximo passo de cada status (RN10): Pendente → Em andamento → Concluída → (reabrir) Pendente
const PROXIMO_STATUS = {
  Pendente: { status: 'EmAndamento', rotulo: 'Iniciar' },
  EmAndamento: { status: 'Concluida', rotulo: 'Concluir' },
  Concluida: { status: 'Pendente', rotulo: 'Reabrir' },
};

const estado = {
  categorias: [],
  tarefaEmEdicao: null,
  tarefaParaExcluir: null,
};

// ---------- Inicialização ----------

$('nome-usuario').textContent = sessao?.usuario?.nome ?? '';
$('btn-sair').addEventListener('click', () => Sessao.sair());
$('btn-nova').addEventListener('click', () => abrirFormularioTarefa(null));
$('btn-categorias').addEventListener('click', abrirCategorias);
$('btn-perfil').addEventListener('click', abrirPerfil);

document.querySelectorAll('dialog [data-fechar]').forEach((botao) =>
  botao.addEventListener('click', () => botao.closest('dialog').close()));

const formFiltros = $('form-filtros');
formFiltros.addEventListener('change', carregarTarefas);
formFiltros.addEventListener('reset', () => setTimeout(carregarTarefas));

document.querySelectorAll('[data-filtro-rapido]').forEach((card) =>
  card.addEventListener('click', () => aplicarFiltroRapido(card.dataset.filtroRapido)));

// Sai automaticamente quando o token expira (RN05).
if (sessao) setTimeout(() => Sessao.sair(), new Date(sessao.expiraEmUtc) - new Date());

carregarCategorias().then(atualizarTudo);

// ---------- Carregamento ----------

async function atualizarTudo() {
  await Promise.all([carregarResumo(), carregarTarefas()]);
}

async function carregarResumo() {
  try {
    const r = await Api.get('/dashboard/resumo');
    $('res-total').textContent = r.total;
    $('res-pendentes').textContent = r.pendentes;
    $('res-andamento').textContent = r.emAndamento;
    $('res-concluidas').textContent = r.concluidas;
    $('res-atrasadas').textContent = r.atrasadas;
  } catch (erro) {
    UI.toast(erro.message, 'erro');
  }
}

async function carregarTarefas() {
  const parametros = new URLSearchParams();
  for (const [chave, valor] of new FormData(formFiltros)) {
    if (valor) parametros.set(chave, valor);
  }

  try {
    const tarefas = await Api.get(`/tarefas?${parametros}`);
    renderizarTarefas(tarefas);
  } catch (erro) {
    UI.toast(erro.message, 'erro');
  }
}

async function carregarCategorias() {
  try {
    estado.categorias = await Api.get('/categorias');
  } catch (erro) {
    UI.toast(erro.message, 'erro');
  }
  preencherSelectCategorias($('filtro-categoria'), 'Todas');
  preencherSelectCategorias($('t-categoria'), 'Sem categoria');
}

function preencherSelectCategorias(select, rotuloVazio) {
  const selecionada = select.value;
  select.replaceChildren(new Option(rotuloVazio, ''));
  for (const c of estado.categorias) select.add(new Option(c.nome, c.id));
  select.value = estado.categorias.some((c) => c.id === selecionada) ? selecionada : '';
}

function aplicarFiltroRapido(filtro) {
  formFiltros.reset();
  if (filtro === 'atrasadas') formFiltros.atrasadas.checked = true;
  else if (filtro !== 'todas') formFiltros.status.value = filtro;
  carregarTarefas();
}

// ---------- Lista de tarefas ----------

function renderizarTarefas(tarefas) {
  const lista = $('lista-tarefas');
  lista.replaceChildren(...tarefas.map(criarCardTarefa));
  $('lista-vazia').hidden = tarefas.length > 0;
}

function criarCardTarefa(tarefa) {
  const card = UI.el('article', `tarefa prioridade-${tarefa.prioridade} status-${tarefa.status}`);

  const info = UI.el('div');
  info.appendChild(UI.el('div', 'tarefa-titulo', tarefa.titulo));
  if (tarefa.descricao) info.appendChild(UI.el('p', 'tarefa-descricao', tarefa.descricao));

  const etiquetas = UI.el('div', 'etiquetas');
  etiquetas.appendChild(UI.el('span', `etiqueta st-${tarefa.status}`, ROTULO_STATUS[tarefa.status]));
  etiquetas.appendChild(UI.el('span', 'etiqueta', `Prioridade ${ROTULO_PRIORIDADE[tarefa.prioridade]}`));
  if (tarefa.categoriaNome) etiquetas.appendChild(UI.el('span', 'etiqueta', tarefa.categoriaNome));
  if (tarefa.dataVencimento) etiquetas.appendChild(UI.el('span', 'etiqueta', `Vence ${UI.formatarData(tarefa.dataVencimento)}`));
  if (tarefa.atrasada) etiquetas.appendChild(UI.el('span', 'etiqueta atrasada', 'Atrasada'));
  info.appendChild(etiquetas);

  const acoes = UI.el('div', 'tarefa-acoes');
  const proximo = PROXIMO_STATUS[tarefa.status];
  acoes.appendChild(criarBotao(proximo.rotulo, 'btn btn-pequeno', () => mudarStatus(tarefa, proximo.status)));

  const editar = criarBotao('Editar', 'btn btn-secundario btn-pequeno', () => abrirFormularioTarefa(tarefa));
  if (tarefa.status === 'Concluida') {
    editar.disabled = true; // RN13
    editar.title = 'Reabra a tarefa para editá-la.';
  }
  acoes.appendChild(editar);
  acoes.appendChild(criarBotao('Excluir', 'btn btn-texto btn-pequeno', () => confirmarExclusao(tarefa)));

  card.append(info, acoes);
  return card;
}

function criarBotao(texto, classe, aoClicar) {
  const botao = UI.el('button', classe, texto);
  botao.type = 'button';
  botao.addEventListener('click', aoClicar);
  return botao;
}

async function mudarStatus(tarefa, novoStatus) {
  try {
    await Api.patch(`/tarefas/${tarefa.id}/status`, { status: novoStatus });
    UI.toast(`"${tarefa.titulo}" agora está ${ROTULO_STATUS[novoStatus].toLowerCase()}.`);
    await atualizarTudo();
  } catch (erro) {
    UI.toast(erro.message, 'erro');
  }
}

// ---------- Criar / editar ----------

const formTarefa = $('form-tarefa');

function abrirFormularioTarefa(tarefa) {
  estado.tarefaEmEdicao = tarefa;
  formTarefa.reset();
  UI.limparErros(formTarefa);
  $('titulo-dlg-tarefa').textContent = tarefa ? 'Editar tarefa' : 'Nova tarefa';

  // RN09: na criação, o calendário não deixa escolher datas passadas.
  formTarefa.dataVencimento.min = tarefa ? '' : UI.hojeIso();

  if (tarefa) {
    formTarefa.titulo.value = tarefa.titulo;
    formTarefa.descricao.value = tarefa.descricao ?? '';
    formTarefa.prioridade.value = tarefa.prioridade;
    formTarefa.dataVencimento.value = tarefa.dataVencimento ?? '';
    formTarefa.categoriaId.value = tarefa.categoriaId ?? '';
  }

  $('dlg-tarefa').showModal();
  formTarefa.titulo.focus();
}

formTarefa.addEventListener('submit', async (evento) => {
  evento.preventDefault();
  const dados = Object.fromEntries(new FormData(formTarefa));
  const corpo = {
    titulo: dados.titulo,
    descricao: dados.descricao || null,
    prioridade: dados.prioridade,
    dataVencimento: dados.dataVencimento || null,
    categoriaId: dados.categoriaId || null,
  };

  await UI.comBotaoOcupado(formTarefa.querySelector('button[type=submit]'), async () => {
    try {
      const editando = estado.tarefaEmEdicao;
      if (editando) await Api.put(`/tarefas/${editando.id}`, corpo);
      else await Api.post('/tarefas', corpo);

      $('dlg-tarefa').close();
      UI.toast(editando ? 'Tarefa atualizada.' : 'Tarefa criada.');
      await Promise.all([atualizarTudo(), carregarCategorias()]);
    } catch (erro) {
      UI.mostrarErros(formTarefa, erro);
    }
  });
});

// ---------- Excluir (RN14: pede confirmação) ----------

function confirmarExclusao(tarefa) {
  estado.tarefaParaExcluir = tarefa;
  $('confirmar-titulo').textContent = `"${tarefa.titulo}"`;
  $('dlg-confirmar').showModal();
}

$('btn-confirmar-exclusao').addEventListener('click', async (evento) => {
  const tarefa = estado.tarefaParaExcluir;
  await UI.comBotaoOcupado(evento.currentTarget, async () => {
    try {
      await Api.delete(`/tarefas/${tarefa.id}`);
      $('dlg-confirmar').close();
      UI.toast('Tarefa excluída.');
      await Promise.all([atualizarTudo(), carregarCategorias()]);
    } catch (erro) {
      UI.toast(erro.message, 'erro');
    }
  });
});

// ---------- Categorias ----------

const formCategoria = $('form-categoria');

async function abrirCategorias() {
  await carregarCategorias();
  renderizarCategorias();
  UI.limparErros(formCategoria);
  $('dlg-categorias').showModal();
}

function renderizarCategorias() {
  const itens = estado.categorias.map((categoria) => {
    const li = UI.el('li');
    const nome = UI.el('span', null, categoria.nome);
    const qtd = UI.el('span', 'qtd', ` · ${categoria.quantidadeTarefas} tarefa(s)`);
    const texto = UI.el('span');
    texto.append(nome, qtd);

    const acoes = UI.el('span');
    acoes.appendChild(criarBotao('Renomear', 'btn btn-texto btn-pequeno', () => renomearCategoria(categoria)));
    acoes.appendChild(criarBotao('Excluir', 'btn btn-texto btn-pequeno', () => excluirCategoria(categoria)));

    li.append(texto, acoes);
    return li;
  });

  const lista = $('lista-categorias');
  lista.replaceChildren(...itens);
  if (!itens.length) lista.appendChild(UI.el('li', 'qtd', 'Nenhuma categoria ainda.'));
}

formCategoria.addEventListener('submit', async (evento) => {
  evento.preventDefault();
  UI.limparErros(formCategoria);
  try {
    await Api.post('/categorias', { nome: formCategoria.nome.value });
    formCategoria.reset();
    await carregarCategorias();
    renderizarCategorias();
  } catch (erro) {
    UI.mostrarErros(formCategoria, erro);
  }
});

async function renomearCategoria(categoria) {
  const nome = prompt('Novo nome da categoria:', categoria.nome);
  if (!nome || nome.trim() === categoria.nome) return;
  try {
    await Api.put(`/categorias/${categoria.id}`, { nome });
    await carregarCategorias();
    renderizarCategorias();
    await carregarTarefas();
  } catch (erro) {
    UI.toast(erro.message, 'erro');
  }
}

async function excluirCategoria(categoria) {
  if (!confirm(`Excluir a categoria "${categoria.nome}"?`)) return;
  try {
    await Api.delete(`/categorias/${categoria.id}`);
    await carregarCategorias();
    renderizarCategorias();
  } catch (erro) {
    UI.toast(erro.message, 'erro'); // RN15: categoria com tarefas não pode ser excluída
  }
}

// ---------- Perfil ----------

const formPerfil = $('form-perfil');

async function abrirPerfil() {
  formPerfil.reset();
  UI.limparErros(formPerfil);
  try {
    const usuario = await Api.get('/usuarios/me');
    formPerfil.nome.value = usuario.nome;
    formPerfil.email.value = usuario.email;
    $('dlg-perfil').showModal();
  } catch (erro) {
    UI.toast(erro.message, 'erro');
  }
}

formPerfil.addEventListener('submit', async (evento) => {
  evento.preventDefault();
  const dados = Object.fromEntries(new FormData(formPerfil));
  const corpo = {
    nome: dados.nome,
    email: dados.email,
    senhaAtual: dados.senhaAtual || null,
    novaSenha: dados.novaSenha || null,
  };

  await UI.comBotaoOcupado(formPerfil.querySelector('button[type=submit]'), async () => {
    try {
      const usuario = await Api.put('/usuarios/me', corpo);
      Sessao.atualizarUsuario(usuario);
      $('nome-usuario').textContent = usuario.nome;
      $('dlg-perfil').close();
      UI.toast('Perfil atualizado.');
    } catch (erro) {
      UI.mostrarErros(formPerfil, erro);
    }
  });
});
