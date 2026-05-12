// Altere para a porta que aparece no seu Visual Studio (ex: 7123 ou 5001)
const API_URL = 'https://localhost:7123/api/Alunos';

// 1. Carregar Alunos ao abrir a página
async function carregarAlunos() {
    try {
        const response = await fetch(API_URL);
        if (!response.ok) throw new Error('Erro ao buscar dados');

        const alunos = await response.json();
        const tabela = document.getElementById('tabelaAlunos');
        tabela.innerHTML = '';

        alunos.forEach(aluno => {
            tabela.innerHTML += `
                <tr>
                    <td>${aluno.nome}</td>
                    <td>${aluno.matricula}</td>
                    <td>
                        <button class="btn btn-sm btn-info" onclick="verMedia(${aluno.id})">Ver Média</button>
                    </td>
                </tr>
            `;
        });
    } catch (error) {
        console.error('Erro:', error);
    }
}

// 2. Salvar Novo Aluno
document.getElementById('formAluno').addEventListener('submit', async (e) => {
    e.preventDefault();

    const novoAluno = {
        nome: document.getElementById('nome').value,
        documento: document.getElementById('documento').value,
        infoExtra: document.getElementById('infoExtra').value // Ano de ingresso
    };

    try {
        const response = await fetch(API_URL, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(novoAluno)
        });

        if (response.ok) {
            alert('Aluno cadastrado com sucesso!');
            carregarAlunos(); // Atualiza a lista automaticamente
            e.target.reset(); // Limpa o formulário
        }
    } catch (error) {
        alert('Erro ao conectar com o servidor.');
    }
});

// 3. Ver Média (Exemplo de GET com ID)
async function verMedia(id) {
    try {
        const response = await fetch(`${API_URL}/${id}/media`);
        const data = await response.json();
        alert(`Média: ${data.valor} | Status: ${data.status}`);
    } catch (error) {
        alert('Erro ao calcular média.');
    }
}

// Inicializa a lista assim que o script é carregado
carregarAlunos();