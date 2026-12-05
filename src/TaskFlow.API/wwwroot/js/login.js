// Tela de login (RB02).
if (Sessao.obter()) window.location.replace('/app.html');

const formLogin = document.getElementById('form-login');

formLogin.addEventListener('submit', async (evento) => {
  evento.preventDefault();
  UI.limparErros(formLogin);
  const dados = Object.fromEntries(new FormData(formLogin));

  await UI.comBotaoOcupado(formLogin.querySelector('button[type=submit]'), async () => {
    try {
      const resposta = await Api.post('/auth/login', dados);
      Sessao.salvar(resposta);
      window.location.href = '/app.html';
    } catch (erro) {
      if (erro.status === 423 && erro.problem.bloqueadoAteUtc) {
        // RN04: mostra até quando a conta fica bloqueada, no horário local.
        const ate = new Date(erro.problem.bloqueadoAteUtc).toLocaleTimeString('pt-BR', { hour: '2-digit', minute: '2-digit' });
        erro.message = `Conta bloqueada após 5 tentativas erradas. Tente novamente às ${ate}.`;
        erro.errors = {};
      }
      UI.mostrarErros(formLogin, erro);
    }
  });
});
