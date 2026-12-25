# 📋 Entendendo as Listas OWASP Top 10

**Módulo:** Web Application Vulnerabilities and Mitigation  
**Aula 01:** Understanding The OWASP Top 10 Lists

O **OWASP Top 10** não é um checklist burocrático: é um guia de referência baseado em pesquisa e incidência real para priorizar **onde investir energia de defesa** antes e durante o desenvolvimento.

> 📝 **Notas de transcrição:** *SRF* no áudio refere-se a **SSRF** (*Server-Side Request Forgery*); *"leis comerciais confidenciais"* corresponde a **fluxos de negócios sensíveis** (*sensitive business flows*, API6:2023).

---

## 1. Por que o OWASP Top 10 importa para desenvolvedores

- **Decisões de projeto mais informadas:** antecipa pontos fracos comuns em arquitetura, autenticação, validação e dados.
- **Menor custo de correção:** tratar falhas no design ou no código local sai muito mais barato do que corrigir incidente em produção.
- **Confiança e conformidade:** demonstra alinhamento a padrões reconhecidos por equipes de segurança, clientes e parceiros.

---

## 2. Por que as listas mudam com o tempo

A superfície de ataque muda conforme frameworks, nuvem, arquiteturas de API e técnicas de exploração evoluem. Quando uma vulnerabilidade sai de uma edição:
- **Não significa que virou inofensiva:** muitas vezes ela só passou a ter mitigação mais madura ou perdeu espaço relativo para vetores mais urgentes.
- **Não pode ser ignorada:** *defense in depth* continua exigindo controles básicos mesmo fora do Top 10 atual.

---

## 3. Principais Listas da OWASP

| Lista | Foco principal | Edição citada na aula |
| :--- | :--- | :--- |
| **OWASP Top 10 (Web)** | Riscos gerais de aplicações web. | 2021 |
| **OWASP API Security Top 10** | Riscos específicos de APIs REST/GraphQL/serviços. | 2023 |
| **OWASP Mobile Top 10** | Riscos de aplicações móveis. | Variável por edição |

---

## 4. Visão Geral: OWASP API Security Top 10 (2023)

| Código | Categoria | Ideia central |
| :--- | :--- | :--- |
| **API1:2023** | Broken Object Level Authorization (BOLA) | Acessar/alterar o registro de outro usuário trocando ID. |
| **API2:2023** | Broken Authentication | Falhas no ciclo de identidade, tokens ou sessões. |
| **API3:2023** | Broken Object Property Level Authorization | Expor campos sensíveis (excessive data) ou aceitar campos proibidos (mass assignment). |
| **API4:2023** | Unrestricted Resource Consumption | Falta de limites de taxa, tamanho de payload ou processamento. |
| **API5:2023** | Broken Function Level Authorization (BFLA) | Chamar endpoints/ações administrativas sem permissão. |
| **API6:2023** | Unrestricted Access to Sensitive Business Flows | Automação/abuso de fluxos críticos (compras, cupons, reservas). |
| **API7:2023** | Server Side Request Forgery (SSRF) | Fazer o servidor requisitar URLs/redes internas controladas por entrada. |
| **API8:2023** | Security Misconfiguration | Cabeçalhos, CORS, TLS, debug ou permissões mal configurados. |
| **API9:2023** | Improper Inventory Management | Endpoints antigos, versões esquecidas ou documentação desatualizada. |
| **API10:2023** | Unsafe Consumption of APIs | Confiar cegamente em dados, erros ou webhooks de APIs terceiras. |
