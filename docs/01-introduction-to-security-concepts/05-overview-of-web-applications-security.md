# 🌐 Visão Geral de Segurança em Aplicações Web

**Módulo:** Introduction to Security Concepts  
**Aula 05:** Overview of Web Application Security

Esta aula mapeia os conceitos anteriores para uma **arquitetura web típica**, mostrando onde cada camada atua, quais portas/protocolos costumam ficar expostos e por que um firewall sozinho não resolve problemas de aplicação.

> 📝 **Notas de transcrição:** *Net bias* corresponde a **NetBIOS** (protocolo legado de rede); *OWASp* refere-se ao **OWASP** (*Open Web Application Security Project*).

---

## 1. Arquitetura Típica e Fluxo da Requisição

```text
[Cliente Web / Browser]
         │
         ▼  (Portas 80 HTTP / 443 HTTPS)
    [Firewall]  ──▶ bloqueia protocolos legados/inseguros (FTP, Telnet, NetBIOS)
         │
         ▼  (DMZ / Zona Desmilitarizada)
 [Servidor Web]  (ex.: Nginx, Apache)
         │
         ▼
 [Aplicação / API]  (ex.: ASP.NET Core / C#, Spring Boot, Express.js)
         │
         ▼  (Rede Interna / Segmentada)
 [Banco de Dados]  (ex.: PostgreSQL, MySQL, MongoDB)
 ```

## 2. Portas, Protocolos e o Papel do Firewall

- **Portas:** pontos de extremidade no sistema operacional associados a serviços de rede.
- **Porta 80 (HTTP):** tráfego web sem criptografia (em produção, costuma redirecionar para HTTPS).
- **Porta 443 (HTTPS):** HTTP sobre **TLS**, protegendo confidencialidade e integridade em trânsito.
- **Firewall:** filtra tráfego de entrada e saída com base em regras (hardware, software ou ambos).

### Limitação crítica do firewall
Abrir as portas **80 e 443** é necessário para a web funcionar, mas o payload encapsulado ali dentro continua chegando até a aplicação. Um firewall de rede **não** impede sozinho falhas de lógica, validação de entrada ou autorização dentro da API.

---

## 3. Superfície de Ataque por Camada

| Camada | Exemplos de tecnologia | Riscos comuns |
| :--- | :--- | :--- |
| **Cliente Web** | Chrome, Firefox, SPA | **XSS** (*Cross-Site Scripting*), vazamento de tokens no navegador. |
| **Servidor Web / Proxy** | Nginx, Apache | *Misconfiguration*, falhas de interpretação/normalização de URL. |
| **Aplicação / API** | .NET / C#, Spring Boot, Express | Validação fraca de entrada, BOLA/IDOR, falhas de autenticação/autorização. |
| **Banco de Dados** | PostgreSQL, MySQL, MongoDB | **SQL Injection** / NoSQL Injection, exposição indevida da rede. |

---

## 4. DMZ (Zona Desmilitarizada) e Defesa em Profundidade

A **DMZ** é uma sub-rede (física ou lógica) posicionada entre a Internet (não confiável) e a rede interna (alta confiança):
- **Na DMZ:** componentes que precisam responder externamente (ex.: *reverse proxy* / servidor web).
- **Na rede interna:** ativos sensíveis (ex.: bancos de dados), acessíveis apenas por rotas e credenciais estritas.

Mesmo que um atacante comprometa a borda, a segmentação reduz o acesso imediato aos dados centrais — reforçando **Confidencialidade**, **Integridade** e **Accountability**.

---

## 5. OWASP e OWASP API Security Top 10

O **OWASP** mantém guias, metodologias e listas de referência abertas. O **Top 10** consolida os riscos mais críticos para orientar priorização de correções, *code review* e testes antes de o código ir para produção.
