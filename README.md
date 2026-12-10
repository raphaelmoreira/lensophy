[![Lensophy](https://dev.azure.com/raphaelmoreira/758a305a-a7fa-4b96-95aa-962c2cf2248c/_apis/git/repositories/27fc1054-4851-4e6d-af8a-a463841dc8c1/items?path=/lensophy-banner.png&versionDescriptor%5BversionOptions%5D=0&versionDescriptor%5BversionType%5D=0&versionDescriptor%5Bversion%5D=main&resolveLfs=true&%24format=octetStream)](https://raphaelmoreira.github.io/lensophy/)

[![](https://img.shields.io/badge/Versão-v1.0.0-blue)](https://www.nuget.org/packages/Lensophy/1.0.0)
[![](https://img.shields.io/badge/Estado-Lançado-blue)](https://github.com/raphaelmoreira/lensophy/releases/tag/v1.0.0)
[![](https://img.shields.io/badge/Licença-MIT-blue)](https://github.com/raphaelmoreira/lensophy/blob/main/LICENSE)
[![Nuget](https://img.shields.io/nuget/dt/lensophy)](https://www.nuget.org/stats/packages/Lensophy?groupby=Version)
[![Lensophy last build](https://github.com/raphaelmoreira/lensophy/actions/workflows/dotnet.yml/badge.svg?branch=main)](https://github.com/raphaelmoreira/lensophy/actions/workflows/dotnet.yml)
[![Deploy static content to Pages](https://github.com/raphaelmoreira/lensophy/actions/workflows/static.yml/badge.svg)](https://github.com/raphaelmoreira/lensophy/actions/workflows/static.yml)

[🇺🇸](https://github.com/raphaelmoreira/lensophy/blob/main/README.en-US.md) | 🇧🇷

# Lensophy - Comunicação Respeitosa
Com base nos princípios filosóficos de ética e virtude, Lensophy atua como uma lente observadora, fornecendo aos usuários a oportunidade de reconsiderar e reformular mensagens que possam conter agressão verbal antes de enviá-las.

# ML;ÑL;
Se você prefere aprender por meio da prática, vá diretamente para o [Início Rápido](https://github.com/raphaelmoreira/lensophy/tree/main/src/Lensophy/Doc#getting-started), caso contrário, continue.

# Como isso funciona?
Esta API fornece aos desenvolvedores a capacidade de aprimorar seu sistema de comentário (como fóruns, blogs ou sites) por meio da análise, filtragem e estímulo ao bom comportamento, sugerindo respostas que direcionam para uma perspectiva amigável, em vez de censurá-la.

[![Como usar isso?](https://dev.azure.com/raphaelmoreira/758a305a-a7fa-4b96-95aa-962c2cf2248c/_apis/git/repositories/27fc1054-4851-4e6d-af8a-a463841dc8c1/items?path=/how-to-use-it.png&versionDescriptor%5BversionOptions%5D=0&versionDescriptor%5BversionType%5D=0&versionDescriptor%5Bversion%5D=main&resolveLfs=true&%24format=octetStream)](#philosophy)

### Atenção!
O exemplo acima é meramente ilustrativo e atua como uma sugestão de uso. Não há interfaces ou fluxo de experiência do usuário. Isso deve ser feito pelo desenvolvedor. Lensophy apenas retorna um objeto com a mensagem sugerida após a análise.

# Conceito
Os princípios que guiam a API consideram o "Triplo Filtro" de Sócrates, o "Discurso Correto" de Buda, o "Discípulo Confiável" de Confúcio e a "Ética das Virtudes" de Aristóteles. Você pode saber mais sobre isso em [A Filosofia](https://raphaelmoreira.github.io/lensophy/articles/philosophy.html).

## Seleção de filósofos

A partir da versão 2.1.0, os quatro filósofos continuam ativos por padrão. Para usar um subconjunto na aplicação:

```csharp
builder.Services.AddLensophy(secret, options =>
    options.Philosophers = Philosopher.Socrates | Philosopher.Aristotle);
```

Para substituir o padrão em uma mensagem, use `new ContentAnalyse(message, context) { Philosophers = Philosopher.Buddha }`.
`null` mantém o padrão da aplicação; `Philosopher.All` usa todos. `Philosopher.None` e valores desconhecidos são rejeitados.
A seleção afeta a reescrita, não a moderação.

# Pra quê gastar tempo com isso?
Lembrar às pessoas que, mesmo fisicamente distantes do interlocutor, o respeito deve ser mantido. Confira [Sui Generis](https://raphaelmoreira.github.io/lensophy/articles/sui-generis.html) se desejar ler mais sobre o assunto.

Bom... é isso. Se quiser fazer mais do que ajudar com o código, clique num dos links abaixo:

[![Terminal](https://badgen.net/badge/IDoo/.AdicionarCaridadeParaAma()/red?icon=terminal)](https://www.paypal.com/BR/fundraiser/charity/3955029)

[![Terminal](https://badgen.net/badge/IDoo/.AdicionarCervejaParaPatreon()/red?icon=terminal)](https://www.patreon.com/lensophy)

## Marco (pVersão)
Acompanhe ou sugira melhorias para versões futuras.

[![GitHub milestone details](https://img.shields.io/github/milestones/progress/raphaelmoreira/lensophy/2)](https://github.com/raphaelmoreira/lensophy/milestone/2)
[![GitHub issues](https://img.shields.io/github/issues/raphaelmoreira/lensophy)](https://github.com/raphaelmoreira/lensophy/issues)
[![GitHub watchers](https://img.shields.io/github/watchers/raphaelmoreira/lensophy)](https://github.com/raphaelmoreira/lensophy/watchers)
[![GitHub repo size](https://img.shields.io/github/repo-size/raphaelmoreira/lensophy)](https://zombo.com/)
![GitHub tag checks state](https://img.shields.io/github/checks-status/raphaelmoreira/lensophy/v1.0.0)


[![Lensophy](https://dev.azure.com/raphaelmoreira/758a305a-a7fa-4b96-95aa-962c2cf2248c/_apis/git/repositories/27fc1054-4851-4e6d-af8a-a463841dc8c1/items?path=/footer.png&versionDescriptor%5BversionOptions%5D=0&versionDescriptor%5BversionType%5D=0&versionDescriptor%5Bversion%5D=main&resolveLfs=true&%24format=octetStream)](https://raphaelmoreira.github.io/lensophy/)
