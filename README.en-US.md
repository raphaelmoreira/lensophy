[![Lensophy](https://dev.azure.com/raphaelmoreira/758a305a-a7fa-4b96-95aa-962c2cf2248c/_apis/git/repositories/27fc1054-4851-4e6d-af8a-a463841dc8c1/items?path=/lensophy-banner.png&versionDescriptor%5BversionOptions%5D=0&versionDescriptor%5BversionType%5D=0&versionDescriptor%5Bversion%5D=main&resolveLfs=true&%24format=octetStream)](https://raphaelmoreira.github.io/lensophy/)

[![](https://img.shields.io/badge/Version-v1.0.0-blue)](https://www.nuget.org/packages/Lensophy/1.0.0)
[![](https://img.shields.io/badge/Status-Released-blue)](https://github.com/raphaelmoreira/lensophy/releases/tag/v1.0.0)
[![](https://img.shields.io/github/license/raphaelmoreira/lensophy)](https://github.com/raphaelmoreira/lensophy/blob/main/LICENSE)
[![Nuget](https://img.shields.io/nuget/dt/lensophy)](https://www.nuget.org/stats/packages/Lensophy?groupby=Version)
[![Lensophy last build](https://github.com/raphaelmoreira/lensophy/actions/workflows/dotnet.yml/badge.svg?branch=main)](https://github.com/raphaelmoreira/lensophy/actions/workflows/dotnet.yml)
[![Deploy static content to Pages](https://github.com/raphaelmoreira/lensophy/actions/workflows/static.yml/badge.svg)](https://github.com/raphaelmoreira/lensophy/actions/workflows/static.yml)


🇺🇸 | [🇧🇷](https://github.com/raphaelmoreira/lensophy/blob/main/README.md)

# Lensophy - Respectful Communication
Based on philosophical principles of ethics and virtue, Lensophy acts as an observational lens, providing users the opportunity to reconsider and rephrase messages that may contain verbal aggression before sending them.

# TL;DR;
If you prefer to understand through practice, go straight to the [Getting Started](https://github.com/raphaelmoreira/lensophy/tree/main/src/Lensophy/Doc#getting-started), otherwise, continue.

# How it works?
This API provides developers the ability to enhance their comment system (such as forums, blogs, or websites) by analyzing, filtering, and encouraging good behavior through suggested responses that guide towards a friendly perspective rather than censoring it.

[![How to use it](https://dev.azure.com/raphaelmoreira/758a305a-a7fa-4b96-95aa-962c2cf2248c/_apis/git/repositories/27fc1054-4851-4e6d-af8a-a463841dc8c1/items?path=/how-to-use-it.png&versionDescriptor%5BversionOptions%5D=0&versionDescriptor%5BversionType%5D=0&versionDescriptor%5Bversion%5D=main&resolveLfs=true&%24format=octetStream)](#philosophy)

### Warning!
The example above is merely illustrative, acting as a suggestion for use. There are no interfaces or UX flow. This must be done by you. Lensophy just returns an object with suggested message, after analysis.

# Concept
The principles guiding the API draw on Socrates's "Triple Filter," Buddha's "Right Speech," Confucius's "Trusted Disciple," and Aristotle's "Virtue Ethics." You can read more about this in [The Philosophy](https://raphaelmoreira.github.io/lensophy/articles/philosophy.html).

## Choosing philosophers

Since version 2.1.0, all four philosophers are still enabled by default. To use a subset for the application:

```csharp
builder.Services.AddLensophy(secret, options =>
    options.Philosophers = Philosopher.Socrates | Philosopher.Aristotle);
```

To override that default for a message, use `new ContentAnalyse(message, context) { Philosophers = Philosopher.Buddha }`.
`null` keeps the application default; `Philosopher.All` selects all four. `Philosopher.None` and unknown flags are rejected.
The selection affects rewriting, not moderation.

# Why waste time on this?
Remind people that, even physically distant from the interlocutor, respect must be maintained. Check the [Sui Generis](https://raphaelmoreira.github.io/lensophy/articles/sui-generis.html), if you wanna read more about it.

Well... that´s it. If you want to do more than help with coding, click below:

[![Terminal](https://badgen.net/badge/IDonate/.AddBeerToPatreon()/red?icon=terminal)](https://www.patreon.com/lensophy)

[![Terminal](https://badgen.net/badge/IDonate/.AddCharityToAma()/red?icon=terminal)](https://www.paypal.com/BR/fundraiser/charity/3955029)

## Milestone (vNext)
Track or suggest improvements for future versions.

[![GitHub milestone details](https://img.shields.io/github/milestones/progress/raphaelmoreira/lensophy/2)](https://github.com/raphaelmoreira/lensophy/milestone/2)
[![GitHub issues](https://img.shields.io/github/issues/raphaelmoreira/lensophy)](https://github.com/raphaelmoreira/lensophy/issues)
[![GitHub watchers](https://img.shields.io/github/watchers/raphaelmoreira/lensophy)](https://github.com/raphaelmoreira/lensophy/watchers)
[![GitHub repo size](https://img.shields.io/github/repo-size/raphaelmoreira/lensophy)](https://zombo.com/)
![GitHub tag checks state](https://img.shields.io/github/checks-status/raphaelmoreira/lensophy/v1.0.0)

[![Lensophy](https://dev.azure.com/raphaelmoreira/758a305a-a7fa-4b96-95aa-962c2cf2248c/_apis/git/repositories/27fc1054-4851-4e6d-af8a-a463841dc8c1/items?path=/footer.png&versionDescriptor%5BversionOptions%5D=0&versionDescriptor%5BversionType%5D=0&versionDescriptor%5Bversion%5D=main&resolveLfs=true&%24format=octetStream)](https://raphaelmoreira.github.io/lensophy/)
