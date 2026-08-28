const state = {
  jogos: [],
  atual: "lotofacil",
  historico: [],
};

const el = {
  ticket: document.getElementById("ticket"),
  jogoNome: document.getElementById("jogoNome"),
  jogoRegra: document.getElementById("jogoRegra"),
  jogoData: document.getElementById("jogoData"),
  numeros: document.getElementById("numeros"),
  numerosExtra: document.getElementById("numerosExtra"),
  mesDaSorte: document.getElementById("mesDaSorte"),
  gerarBtn: document.getElementById("gerarBtn"),
  copiarBtn: document.getElementById("copiarBtn"),
  historyList: document.getElementById("historyList"),
};

async function init() {
  const res = await fetch("/api/jogos");
  state.jogos = await res.json();
  await gerar(state.atual);
}

function regraTexto(jogo) {
  return `${jogo.quantidadeNumeros} números de ${jogo.minimo} a ${jogo.maximo}`;
}

async function gerar(tipo) {
  const res = await fetch(`/api/gerar?tipo=${encodeURIComponent(tipo)}`);
  if (!res.ok) return;
  const resultado = await res.json();
  const jogo = state.jogos.find((j) => j.id === tipo);

  el.ticket.style.setProperty("--tema", resultado.corTema);
  el.jogoNome.textContent = resultado.tipoNome;
  el.jogoRegra.textContent = jogo ? regraTexto(jogo) : "";
  el.jogoData.textContent = new Date().toLocaleString("pt-BR");

  renderBolas(el.numeros, resultado.numeros);

  if (resultado.numerosSegundoSorteio) {
    el.numerosExtra.hidden = false;
    renderBolas(el.numerosExtra, resultado.numerosSegundoSorteio);
  } else {
    el.numerosExtra.hidden = true;
    el.numerosExtra.innerHTML = "";
  }

  if (resultado.mesDaSorte) {
    el.mesDaSorte.hidden = false;
    el.mesDaSorte.textContent = `Mês da sorte: ${resultado.mesDaSorte}`;
  } else {
    el.mesDaSorte.hidden = true;
  }

  addHistorico(resultado);
}

function renderBolas(container, numeros) {
  container.innerHTML = "";
  numeros.forEach((n, i) => {
    const ball = document.createElement("span");
    ball.className = "ball";
    ball.textContent = String(n).padStart(2, "0");
    ball.style.animationDelay = `${i * 45}ms`;
    container.appendChild(ball);
  });
}

function addHistorico(resultado) {
  const linha = {
    hora: new Date().toLocaleTimeString("pt-BR"),
    nome: resultado.tipoNome,
    numeros: resultado.numeros.map((n) => String(n).padStart(2, "0")).join(" "),
  };
  state.historico.unshift(linha);
  state.historico = state.historico.slice(0, 8);

  el.historyList.innerHTML = "";
  state.historico.forEach((item) => {
    const li = document.createElement("li");
    li.className = "history__item";
    li.innerHTML = `<strong>${item.nome}</strong><span>${item.numeros}</span><span>${item.hora}</span>`;
    el.historyList.appendChild(li);
  });
}

el.gerarBtn.addEventListener("click", () => gerar(state.atual));

el.copiarBtn.addEventListener("click", async () => {
  const numeros = [...el.numeros.children].map((b) => b.textContent).join(" ");
  try {
    await navigator.clipboard.writeText(numeros);
    const original = el.copiarBtn.textContent;
    el.copiarBtn.textContent = "Copiado!";
    setTimeout(() => (el.copiarBtn.textContent = original), 1400);
  } catch {
    /* clipboard indisponível — ignora silenciosamente */
  }
});

init();
