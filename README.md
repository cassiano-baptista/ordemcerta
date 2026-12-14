# Ordem Certa

Sistema de apoio ao planejamento de manutenção predial, desenvolvido para a disciplina
Clean Code e Padrões de Projeto da pós-graduação em .NET do Instituto Infnet.

A aplicação permite cadastrar ordens internas e externas e priorizá-las por urgência ou prazo,
considerando a previsão meteorológica da localidade e da data programada.

## Funcionalidades

- Cadastro e listagem de ordens com identificador, descrição, tipo, prioridade, programação e prazo.
- Pesquisa de cidades brasileiras, com seleção por nome, estado e coordenadas.
- Consulta da probabilidade máxima diária de precipitação pela Open-Meteo.
- Planejamento com previsão meteorológica, recomendação, motivo e resumo das avaliações.
- Priorização por urgência ou por prazo, com troca de estratégia pelo menu.

A aplicação inicia com cinco ordens fictícias em Rio de Janeiro, Niterói, Petrópolis e São Paulo,
com datas relativas ao dia da execução. Os dados ficam em memória e os identificadores reiniciam
a cada execução. As previsões são obtidas da Open-Meteo.

## Tecnologias e arquitetura

C#, .NET 10, Console nativo, `HttpClient`, `System.Text.Json`, xUnit e Git.
O projeto é organizado em quatro camadas, com persistência em memória e composição manual
das dependências em `Program.cs`.

```text
OrdemCerta.sln
src/
  OrdemCerta.Console/          Menu, entrada, apresentação e composição
  OrdemCerta.Dominio/          Ordens, validações, fábricas e política de chuva
  OrdemCerta.Aplicacao/        Contratos, cadastro, planejamento e estratégias
  OrdemCerta.Infraestrutura/   Clientes HTTP, adaptadores e repositório em memória
tests/
  OrdemCerta.Testes/           Testes determinísticos com fakes e HTTP controlado
```

O domínio contém as regras de negócio e não depende das outras camadas. A aplicação coordena
o cadastro e o planejamento por meio de contratos implementados pela infraestrutura.
O Console conecta essas implementações e apresenta os resultados.

## Execução e testes

Requisitos: SDK .NET 10, acesso ao NuGet para restaurar as dependências e conexão com a internet
para pesquisar cidades e consultar previsões. A integração com a Open-Meteo não exige chave de API.

Na raiz do projeto:

```powershell
dotnet restore OrdemCerta.sln
dotnet build OrdemCerta.sln --no-restore
dotnet run --project src/OrdemCerta.Console --no-build
dotnet test OrdemCerta.sln --no-restore
dotnet format OrdemCerta.sln --verify-no-changes --no-restore
```

O menu permite cadastrar e listar ordens, consultar a previsão, gerar o planejamento e alterar
a estratégia de priorização. Nas ordens iniciais, a inspeção de fachada aparece primeiro por
urgência e a revisão da iluminação interna aparece primeiro por prazo.

As datas usam o formato `dd/MM/aaaa`. A programação deve ser igual ou posterior ao dia atual,
e o prazo deve ser igual ou posterior à programação.

Os testes unitários usam dados controlados e não acessam a internet. A geocodificação e a previsão
das quatro cidades iniciais podem ser verificadas pela integração HTTP:

```powershell
dotnet run --project src/OrdemCerta.Console --no-build -- --verificar-integracao
```

O comando retorna código `0` quando todas as cidades têm previsão disponível e `1` em caso de falha.

## Padrões de projeto

- **Factory Method:** `OrdemServicoFactory.Criar` é sobrescrito por `OrdemInternaFactory` e
  `OrdemExternaFactory`, utilizadas pelo cadastro para criar ordens com comportamentos distintos.
- **Adapter:** `LocalizacaoOpenMeteoAdapter` e `MeteorologiaOpenMeteoAdapter` envolvem
  `ClienteOpenMeteo` e convertem as respostas da API em objetos da aplicação.
- **Strategy:** `PriorizacaoPorUrgencia` ordena por prioridade e desempata por prazo;
  `PriorizacaoPorPrazo` faz o inverso. `ServicoPlanejamento` utiliza `IEstrategiaPriorizacao`.

As classes têm responsabilidades específicas (SRP), e os serviços da aplicação dependem de
abstrações (DIP). Os contratos permitem adicionar estratégias e integrações (OCP).
Novas estratégias não exigem alterações em `ServicoPlanejamento`; a seleção pelo menu é
definida na composição e na apresentação.

## Regras de planejamento

Ordens internas dispensam consulta meteorológica no planejamento. Para ordens externas,
a recomendação segue a probabilidade de chuva na data programada:

| Condição | Recomendação |
| --- | --- |
| Probabilidade abaixo de 60% | Manter a programação |
| Probabilidade a partir de 60%, com prioridade baixa ou normal | Reagendar |
| Probabilidade a partir de 60%, com prioridade alta | Reavaliar pelo gestor |
| Previsão indisponível ou inválida | Avaliação pendente |

O limite de 60% é uma regra acadêmica. As recomendações não substituem avaliações de segurança,
e o sistema não altera as datas automaticamente.

## Integração meteorológica

As consultas têm tempo limite de 15 segundos e horizonte de até 16 dias, conforme os dados
retornados pela Open-Meteo. Falhas HTTP, tempo limite excedido, JSON inválido e dados ausentes
são informados pela aplicação.

Durante cada geração do planejamento, consultas para as mesmas coordenadas e data são reutilizadas.
As duas ordens externas iniciais de Petrópolis compartilham localidade e data e utilizam a mesma consulta.

## Referências

- [Open-Meteo Forecast API](https://open-meteo.com/en/docs).
- [Open-Meteo Geocoding API](https://open-meteo.com/en/docs/geocoding-api).
- [Licença e atribuição da Open-Meteo](https://open-meteo.com/en/licence); geocodificação baseada no GeoNames.
- [Documentação do .NET](https://learn.microsoft.com/dotnet/) e [xUnit](https://xunit.net/).

## Uso de inteligência artificial

Utilizei o Codex na implementação do projeto e o ChatGPT na revisão técnica e na elaboração da documentação.
