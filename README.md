 — `Venda.cs`, `LeitorVenda.cs`, `Program.cs` e o conteúdo do JSON `vendas.json` — aqui está um documento explicativo completo, organizado em tópicos e subtópicos para facilitar o entendimento técnico e contextual:

---

# 📘 Documento Explicativo: Serialização e Desserialização de Vendas em C#

## 1. 🎯 Introdução

Este projeto demonstra como serializar e desserializar objetos em C# utilizando o pacote `Newtonsoft.Json`. O foco está na manipulação de dados de vendas, convertendo objetos para o formato JSON e vice-versa, com atenção especial à compatibilidade entre convenções de nomenclatura C# e JSON.

---

## 2. 🧩 Estrutura do JSON

### 2.1 Exemplo de Conteúdo (`vendas.json`)
```json
[
  {
    "Id": 1,
    "Produto": "Material de escritorio",
    "Preco": 25.00,
    "DataVenda": "2025-09-04T12:36:42.1667208-04:00"
  },
  {
    "Id": 2,
    "Produto": "Licença de Software",
    "Preco": 110.00,
    "DataVenda": "2025-09-04T12:36:42.1667208-04:00"
  }
]
```

### 2.2 Campos e Significados
| Campo       | Tipo       | Descrição                          |
|-------------|------------|------------------------------------|
| `Id`        | int        | Identificador único da venda       |
| `Produto`   | string     | Nome do produto vendido            |
| `Preco`     | decimal    | Valor da venda                     |
| `DataVenda` | DateTime   | Data e hora da venda (ISO 8601)    |

---

## 3. 🧠 Análise do Código Fonte

### 3.1 Classe `Venda.cs`
- Representa o modelo base de uma venda.
- Utilizada para criar objetos que serão serializados.
- Contém:
  - Construtor com parâmetros
  - Propriedades: `Id`, `Produto`, `Preco`, `DataVenda`

### 3.2 Classe `LeitorVenda.cs`
- Utilizada para desserializar o conteúdo do JSON.
- Difere da classe `Venda` por conter o atributo `[JsonProperty("Nome_Produto")]`:
  - Permite mapear o campo `"Nome_Produto"` do JSON para a propriedade `Produto` em C#.
  - Comentário explica que isso evita conflitos com convenções de nomenclatura.

> ⚠️ Observação: O JSON atual usa `"Produto"` como nome do campo, então o atributo `[JsonProperty("Nome_Produto")]` não está sendo efetivamente utilizado neste exemplo — mas está preparado para mudanças futuras.

### 3.3 Arquivo `Program.cs`

#### 3.3.1 Serialização
- Criação de duas instâncias de `Venda`
- Adição à lista `listaVendas`
- Serialização com `JsonConvert.SerializeObject(listaVendas, Formatting.Indented)`
- Escrita no arquivo `vendas.json` com `File.WriteAllText`

#### 3.3.2 Desserialização
- Leitura do conteúdo do arquivo com `File.ReadAllText`
- Conversão para lista de `LeitorVenda` com `JsonConvert.DeserializeObject`
- Impressão formatada dos dados no console

#### 3.3.3 Comentários Importantes
- Explicação sobre o uso do pacote `Newtonsoft.Json`
- Observação sobre o formato ISO 8601 para datas
- Comentários em cada etapa do processo ajudam a contextualizar o fluxo

---

## 4. 🔍 Pontos de Atenção

### 4.1 Boas Práticas
- Uso de construtores para garantir inicialização completa
- Separação entre modelo de escrita (`Venda`) e leitura (`LeitorVenda`)
- Comentários explicativos em pontos críticos do código

### 4.2 Melhorias Possíveis
- Validar se o campo `"Nome_Produto"` será realmente usado no JSON
- Implementar tratamento de exceções para leitura/escrita de arquivos
- Adicionar testes unitários para garantir integridade da serialização

---

## 5. ✅ Conclusão

Este projeto é um exemplo claro e bem estruturado de como trabalhar com JSON em C#. A separação entre classes de escrita e leitura permite flexibilidade para lidar com diferentes formatos de entrada e saída. Os comentários no código são valiosos para entender o propósito de cada etapa, especialmente para quem está aprendendo sobre serialização.

