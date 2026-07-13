# BCB Market Expectations Dashboard

Aplicação desktop pessoal em C#/.NET e WPF para consultar e visualizar expectativas do mercado publicadas pelo Banco Central do Brasil.

> Este é um projeto pessoal criado exclusivamente com dados públicos. Não é um produto da Polo Capital e não contém código-fonte, dados ou propriedade intelectual da empresa.

## Funcionalidades

- consulta assíncrona à API pública do Banco Central do Brasil;
- seleção dos indicadores IPCA, IGP-M e Selic;
- filtro por data inicial e final;
- exibição dos resultados em `DataGrid`;
- gráfico das médias diárias com OxyPlot;
- exportação dos dados consultados para CSV.

## Arquitetura

O projeto utiliza o padrão MVVM para separar interface, estado e acesso a dados.

```text
ExpectativaMensalPolo/
├── Helpers/       INotifyPropertyChanged and commands
├── Models/        Domain models
├── Services/      Central Bank API integration
├── ViewModels/    Presentation logic and state
├── Views/         WPF views
├── App.xaml
└── ExpectativaMensalPolo.csproj
```

## Tecnologias

- C#
- .NET 8
- WPF
- MVVM
- REST APIs
- Newtonsoft.Json
- OxyPlot.Wpf

## Requisitos

- Windows
- .NET 8 SDK
- Visual Studio 2022 ou outro ambiente compatível com projetos WPF em .NET 8

## Executando localmente

```bash
git clone https://github.com/Knust06/ExpectativasMensaisPolo.git
cd ExpectativasMensaisPolo
dotnet restore
dotnet run --project ExpectativaMensalPolo/ExpectativaMensalPolo.csproj
```

## Fonte dos dados

Os dados são obtidos de endpoints públicos de Expectativas do Mercado disponibilizados pelo Banco Central do Brasil. Nenhum dado privado ou corporativo é utilizado.

## Status

Projeto pessoal de portfólio e aprendizado. A disponibilidade e o formato dos dados dependem da API pública consumida pela aplicação.

## Autor

[Lucas Knust](https://www.linkedin.com/in/lucas-knust/)
