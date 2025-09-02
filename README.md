 — `Pessoa.cs`, `LeituraArquivos.cs`, `Program.cs` e o conteúdo de `arquivoLeitura.txt` — aqui está um documento completo e contextualizado sobre o funcionamento e propósito do projeto:

---

# 📘 Documentação Explicativa do Projeto `DotNetTuplasMetodos`

## 🧩 Visão Geral

Este projeto em C# tem como objetivo demonstrar:
- Leitura de arquivos com tratamento de exceções
- Uso de tuplas nomeadas e descarte de variáveis
- Criação e manipulação de objetos com propriedades encapsuladas
- Aplicação do método `Deconstruct` para desconstrução de objetos

---

## 📂 Estrutura dos Arquivos

| Arquivo               | Função Principal                                      |
|-----------------------|-------------------------------------------------------|
| `Pessoa.cs`           | Define a classe `Pessoa` com propriedades e métodos  |
| `LeituraArquivos.cs`  | Realiza leitura de arquivos e retorna tupla          |
| `Program.cs`          | Ponto de entrada do programa                         |
| `arquivoLeitura.txt`  | Arquivo de texto usado como entrada para leitura     |

---

## 👤 Classe `Pessoa`

### 🔧 Propriedades e Métodos

- **Construtores**
  - `Pessoa()` vazio
  - `Pessoa(string nome, string sobrenome)` inicializa com dados

- **Propriedades**
  - `Nome`: encapsulado com validação e retorno em maiúsculas
  - `Sobrenome`: autoimplementado
  - `Idade`: encapsulado com validação (> 0)
  - `NomeCompleto`: propriedade somente leitura que concatena nome e sobrenome em maiúsculas

- **Método `Deconstruct`**
  - Permite desconstruir o objeto em duas variáveis: `nome` e `sobrenome`
  - Facilita o uso de tuplas para extrair dados de forma elegante

- **Método `ApresentaPessoa()`**
  - Exibe uma mensagem formatada com nome completo e idade

### 💬 Comentários Importantes

- O uso de `ToUpper()` garante consistência visual
- Validações protegem contra dados inválidos
- A desconstrução é útil para simplificar o acesso às propriedades

---

## 📄 Classe `LeituraArquivos`

### 🔧 Método `LerArquivo(string caminho)`

- Retorna uma tupla nomeada:
  ```csharp
  (bool Sucesso, string[] Linhas, int QuantidadeLinhas)
  ```
- Em caso de sucesso:
  - `Sucesso = true`
  - `Linhas = conteúdo do arquivo`
  - `QuantidadeLinhas = número de linhas lidas`
- Em caso de erro:
  - `Sucesso = false`
  - `Linhas = array vazio`
  - `QuantidadeLinhas = 0`

### 💬 Comentários Importantes

- Uso de `try/catch` para garantir robustez
- Retorno em tupla facilita o acesso direto aos dados

---

## 🚀 Arquivo `Program.cs`

### 🔄 Fluxo do Programa

1. **Instancia `LeituraArquivos`**
2. **Lê o arquivo `arquivoLeitura.txt`**
   - Utiliza descarte (`_`) para ignorar `QuantidadeLinhas`
   - Exibe cada linha se leitura for bem-sucedida
3. **Instancia `Pessoa` com nome e sobrenome**
4. **Desconstrói o objeto `Pessoa` em variáveis**
5. **Exibe nome e sobrenome desconstruídos**

### 💬 Comentários Importantes

- O uso de descarte (`_`) mostra boas práticas quando nem todos os valores da tupla são necessários
- A desconstrução de `Pessoa` demonstra como aplicar o método `Deconstruct` de forma prática

---

## 📁 Conteúdo do Arquivo `arquivoLeitura.txt`

```plaintext
Teste arquivo leitura 12345
Linha 2
LInha 3
Linha 4
Linha 5
```

Esse conteúdo é lido e exibido linha por linha no console, caso a leitura seja bem-sucedida.

---

## ✅ Conclusão

Este projeto é um ótimo exemplo de como aplicar conceitos modernos do C# como:
- Tuplas nomeadas
- Descarte de variáveis
- Encapsulamento com validação
- Desconstrução de objetos

Além disso, os comentários no código ajudam a contextualizar cada parte, tornando o projeto mais didático e compreensível.

