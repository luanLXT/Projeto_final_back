// Tela de cadastro (RB01).
if (Sessao.obter()) window.location.replace('/app.html');

const formCadastro = document.getElementById('form-cadastro');

formCadastro.addEventListener('submit', async (evento) => {
  evento.preventDefault();
  UI.limparErros(formCadastro);
  const { nome, email, senha, confirmacao } = Object.fromEntries(new FormData(formCadastro));

  if (senha !== confirmacao) {
    UI.mostrarErros(formCadastro, { errors: { confirmacao: ['As senhas não conferem.'] } });
    return;
  }

  await UI.comBotaoOcupado(formCadastro.querySelector('button[type=submit]'), async () => {
    try {
      await Api.post('/auth/register', { nome, email, senha });
      // Conta criada: já faz o login para o usuário não digitar tudo de novo.
      Sessao.salvar(await Api.post('/auth/login', { email, senha }));
      window.location.href = '/app.html';
    } catch (erro) {
      UI.mostrarErros(formCadastro, erro);
    }
  });
});
