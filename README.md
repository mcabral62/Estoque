# 📦 Sistema de Controle de Estoque (Console)

Este projeto é uma aplicação de console em C# desenvolvida para gerenciar o controle de estoque de produtos, aplicando conceitos fundamentais da Programação Orientada a Objetos (POO).

## 🚀 Funcionalidades

- **Cadastro de Produtos:** Entrada de dados com validação de tipos.
- **Movimentação de Estoque:** - Adição de unidades (Entrada).
  - Remoção de unidades (Saída) com **trava de segurança** para impedir saldo negativo.
- **Cálculo Monetário:** Atualização automática do valor total do estoque em tempo real.
- **Exibição de Dados:** Método `ToString` personalizado para relatórios formatados.

## 🛠️ Conceitos Técnicos Aplicados

O projeto foi construído com foco em boas práticas de desenvolvimento e arquitetura limpa:

- **Encapsulamento:** Uso de `Properties` com `private set` para proteger a integridade dos dados (o saldo só pode ser alterado via métodos).
- **Construtores:** - Uso de **Sobrecarga (Overloading)** para permitir diferentes formas de iniciar o objeto.
  - Uso da palavra-chave `this` para reaproveitamento de código entre construtores (Constructor Chaining).
- **Regras de Negócio:** Implementação de lógica de validação dentro da classe de domínio (`Produto`) para garantir que o estoque nunca fique negativo.
- **Sobrescrita (Override):** Personalização do método `ToString()` para exibição amigável do objeto.

## 💻 Como Executar

1. Clone o repositório.
2. Abra a solução no **Visual Studio**.
3. Execute o projeto (F5).
4. Siga as instruções no console para cadastrar e movimentar os produtos.

## 📝 Exemplo de Uso

```text
Entre com o nome do equipamento: TV 4K
Entre com o código: 105
Entre com o valor: 2500.00
Entre com a quantidade: 10

Dados digitados: Equipamento: TV 4K, Código: 105, Estoque: 10, Valor Total: $ 25000.00
