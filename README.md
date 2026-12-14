# Ordem Certa

Sistema acadêmico de apoio ao planejamento de manutenção predial, desenvolvido para a disciplina
Clean Code e Padrões de Projeto da pós-graduação em .NET do Instituto Infnet.
O estudo de caso foi aprovado por e-mail pelo professor Bruno Freitas Braga.

A aplicação permite cadastrar ordens internas e externas e priorizá-las por urgência ou prazo,
considerando a previsão meteorológica da localidade e da data programada.

## Funcionalidades

- Cadastro e listagem de ordens com identificação amigável, descrição, tipo, prioridade e datas.
- Pesquisa de cidades brasileiras, com seleção por nome, estado e coordenadas.
- Consulta real da probabilidade máxima diária de precipitação pela Open-Meteo.
- Planejamento com previsão disponível, recomendação, motivo e resumo das avaliações.
- Troca entre estratégias de priorização por urgência e por prazo.
- Cinco ordens iniciais em Rio de Janeiro, Niterói, Petrópolis e São Paulo.
  As duas ordens externas de Petrópolis compartilham localidade e data para reutilizar a consulta.

As ordens iniciais são fictícias, usam datas relativas à execução e os dados são mantidos somente em memória.
As previsões meteorológicas são reais quando a integração está disponível.

## Tecnologias e camadas

C#, .NET 10, Console nativo, HttpClient, System.Text.Json, persistência em memória, xUnit e Git.
A composição das dependências é manual, em `Program.cs`.

```text
OrdemCerta.sln
src/
  OrdemCerta.Console/         Menu, entrada, apresentação e composição
  OrdemCerta.Dominio/         Ordens, validações, fábricas e política de chuva
  OrdemCerta.Aplicacao/       Contratos, cadastro, planejamento e estratégias
  OrdemCerta.Infraestrutura/ Clientes HTTP, adaptadores e repositório em memória
tests/
  OrdemCerta.Testes/          Testes determinísticos com fakes e HTTP controlado
```

O domínio é independente. Aplicação referencia domínio; infraestrutura implementa os contratos
da aplicação; Console compõe as implementações e apresenta os resultados.

## Execução e testes

Requer SDK .NET 10, acesso ao NuGet para restaurar os testes e internet para consultas reais.
O cadastro pesquisa localidades na Open-Meteo e depende de conexão com a internet.
Não é necessária chave de API para este uso acadêmico. Na raiz do projeto:

```powershell
dotnet restore OrdemCerta.sln
dotnet build OrdemCerta.sln --no-restore
dotnet run --project src/OrdemCerta.Console --no-build
dotnet test OrdemCerta.sln --no-restore
dotnet format OrdemCerta.sln --verify-no-changes --no-restore
```

Para demonstrar a troca de estratégia, selecione `2`, `4`, `5`, `2`, `4` e `0` no menu.
Por urgência, a inspeção de fachada aparece primeiro; por prazo, a iluminação interna vem primeiro.
As datas de entrada usam `dd/MM/aaaa`; a programação não pode anteceder o dia atual,
e o prazo não pode anteceder a programação.

Os testes unitários não acessam a internet. Para verificar separadamente a geocodificação
e a previsão reais das quatro cidades de demonstração:

```powershell
dotnet run --project src/OrdemCerta.Console --no-build -- --verificar-integracao
```

A verificação retorna código `0` quando todas as cidades têm previsão disponível e `1` em caso de falha.

## Padrões de projeto

- **Factory Method:** `OrdemServicoFactory.Criar` é sobrescrito por `OrdemInternaFactory` e
  `OrdemExternaFactory`, utilizadas pelo cadastro para criar ordens com comportamentos distintos.
- **Adapter:** `LocalizacaoOpenMeteoAdapter` e `MeteorologiaOpenMeteoAdapter` envolvem
  `ClienteOpenMeteo` e convertem os contratos externos em objetos internos da aplicação.
- **Strategy:** `PriorizacaoPorUrgencia` ordena por prioridade e desempata por prazo;
  `PriorizacaoPorPrazo` faz o inverso. `ServicoPlanejamento` utiliza `IEstrategiaPriorizacao`.

SRP separa as responsabilidades; OCP permite novas estratégias e integrações pelos contratos;
DIP mantém os serviços de aplicação dependentes de abstrações.
Novas estratégias podem ser implementadas sem modificar `ServicoPlanejamento`; sua disponibilização
no menu pode exigir ajuste de composição ou apresentação.

## Regras e limitações

Ordens internas não necessitam de consulta meteorológica durante o planejamento.
Para serviços externos, probabilidade abaixo de 60% recomenda
manter a programação; a partir de 60%, recomenda reagendar prioridades baixa/normal ou
encaminhar prioridade alta para reavaliação pelo gestor. Sem previsão válida, a avaliação fica pendente.

O limite de 60% é uma regra hipotética acadêmica. O sistema não autoriza atividades perigosas,
não substitui avaliações de segurança e não realiza reagendamento automático.

Os identificadores reiniciam a cada execução. As consultas têm timeout de 15 segundos
e horizonte de até 16 dias, sujeito aos dados efetivamente retornados.
Falhas HTTP, timeout, JSON inválido e dados ausentes são informados sem simular previsões.
Consultas para as mesmas coordenadas e data são reutilizadas durante cada geração do planejamento.
Não há controle financeiro, estoque, funcionários ou acompanhamento da execução dos serviços.

## Referências e uso de IA

- [Open-Meteo Forecast API](https://open-meteo.com/en/docs).
- [Open-Meteo Geocoding API](https://open-meteo.com/en/docs/geocoding-api).
- [Licença e atribuição da Open-Meteo](https://open-meteo.com/en/licence); geocodificação baseada no GeoNames.
- [Documentação do .NET](https://learn.microsoft.com/dotnet/) e [xUnit](https://xunit.net/).
- Estudo de caso, enunciado e rubrica de 16 critérios da disciplina Clean Code e Padrões de Projeto.

O projeto utiliza assistência de inteligência artificial por meio do Codex e do ChatGPT, da OpenAI.
O código, os testes e a documentação devem ser compreendidos e conferidos pelo responsável pela
apresentação acadêmica. O uso dessas ferramentas não representa aprovação final ou atribuição de nota.
