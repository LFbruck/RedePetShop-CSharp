# Rede de Pet Shops — Assessment (AT) em C# / .NET 10

Aplicação de linha de comando desenvolvida em **C# (.NET 10.0)** para o Assessment (AT) da disciplina de Engenharia de Software do **Instituto Infnet**, simulando a digitalização do controle de agendamentos, atendimentos, estética e hospedagem de uma rede de pet shops.

## Visão geral

O projeto substitui o controle manual em papel por um sistema console modular em memória com persistência local em JSON e registro de auditoria. A arquitetura separa o ponto de entrada em `Program.cs` das resoluções incrementais em `Resolucoes/Exe01` até `Resolucoes/Exe13`, culminando no **Exercício 13** (`SistemaIntegradoPetShop`), que reúne cadastro, consultas, persistência, eventos customizados e as respostas/decisões da revisão final.

### Principais conceitos e recursos aplicados
- **Modelagem OOP:** classe abstrata `Servico` (`Nome`, `Categoria`, `AnoCriacao`, `CodigoServico` de 13 dígitos numéricos), subtipos `ServicoEstetica` (`EstacaoAtendimento`) e `ServicoHospedagem` (`DataPrevistaSaida`), além da interface `IAgendavel` (`PodeAgendar()`).
- **Polimorfismo e pattern matching:** execução sem ramificações de tipo nos fluxos principais, `is` com padrão, `as` com checagem de `null` e `switch` sobre `record` imutável de consulta de disponibilidade.
- **Tratamento de falhas:** exceção customizada `AtendimentoJaAgendadoException` com `try/catch/finally` e validação por `TryXxx` com parâmetro `out`.
- **Coleções, delegates e lambdas:** matriz bidimensional para corredores/posições, `Dictionary<string, List<Servico>>` para agrupamento por categoria, `Func<T, bool>`, `Action<T>` e `List.Sort`.
- **Persistência e eventos:** serialização/desserialização JSON com `JsonSerializer` e `using`, evento `ItemProcessado` (`EventArgs` com item e timestamp) e handlers em `Acoes` (`RegistrarAcaoNoArquivo` gravando em `acoes.log` e `IncrementarContadorDoDia`).

## Estrutura do projeto

```text
MeuProjeto/
├── Program.cs
└── Resolucoes/
    ├── Exe01/
    ├── Exe02/
    ├── Exe03/
    ├── Exe04/
    ├── Exe05/
    ├── Exe06/
    ├── Exe07/
    ├── Exe08/
    ├── Exe09/
    ├── Exe10/
    ├── Exe11/
    ├── Exe12/
    └── Exe13/
        ├── Acoes.cs
        └── ...