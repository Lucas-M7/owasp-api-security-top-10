# 🔐 A Tríade CIA (Confidencialidade, Integridade e Disponibilidade)

**Módulo:** Introduction to Security Concepts  
**Aula 01:** The CIA Triad - Confidentiality, Integrity, Availability

A **Tríade CIA** (*Confidentiality, Integrity, Availability*) é o modelo fundamental da segurança da informação. Ela define os três principais objetivos que devemos garantir ao projetar, desenvolver e manter sistemas e APIs seguras.

---

## 1. Confidencialidade (*Confidentiality*)

Garante que **somente usuários e sistemas autorizados** consigam acessar ou visualizar os dados.

Os dados podem estar em **três estados diferentes**, e cada um exige medidas de proteção específicas:

| Estado | O que é | Exemplos | Como proteger |
| :--- | :--- | :--- | :--- |
| **Em trânsito** (*In Transit*) | Dados trafegando pela rede entre remetente e destinatário. | E-mails, requisições HTTP cliente-servidor, chamadas entre APIs. | Protocolo **TLS/HTTPS** para evitar interceptação e adulteração. |
| **Em repouso / armazenamento** (*At Rest*) | Dados salvos em mídia persistente. | Banco de dados relacional, arquivos em disco, backups. | **Criptografia** forte para tornar os dados ilegíveis mesmo se o armazenamento for comprometido. |
| **Em processo / uso** (*In Use / Process*) | Dados carregados na memória enquanto o sistema executa uma operação. | Variáveis, tokens, senhas em memória RAM durante uma requisição. | Minimizar o tempo em memória, evitar vazamentos em logs/exceções e adotar práticas contra ataques baseados em memória. |

> 💡 **Ponto de atenção:** Muitos sistemas protegem bem dados em trânsito e em repouso, mas negligenciam os dados **em processo** — que, apesar de ficarem ativos por pouco tempo, também são alvo de ataques.

---

## 2. Integridade (*Integrity*)

Garante que os dados permaneçam **precisos, confiáveis e protegidos contra modificações ou substituições não detectadas**, seja em trânsito ou no armazenamento.

### Exemplo prático
Se um usuário (Mateus) baixa um aplicativo pela internet sem validação de integridade, um invasor pode interceptar ou substituir o arquivo original por um malware ou spyware, sem que Mateus perceba a alteração.

### Como aplicar no desenvolvimento seguro
- **Checksums / Hashes** (ex.: SHA-256) para verificar se um arquivo ou payload foi alterado.
- **Assinaturas digitais** para comprovar autenticidade e não alteração.
- **Protocolos seguros** (TLS/HTTPS) durante a transmissão.
- Controles de validação e integridade no backend e no banco de dados.

---

## 3. Disponibilidade (*Availability*)

Garante que os sistemas e dados estejam **acessíveis e funcionais** sempre que usuários autorizados precisarem deles.

### Como alcançar
- **Proteções físicas** (infraestrutura de servidores/data centers).
- **Redundância** (réplicas de bancos de dados, múltiplas instâncias da aplicação).
- **Balanceadores de carga** (*Load Balancers*) para distribuir requisições e evitar sobrecarga.
- Arquitetura **resiliente e confiável** (tratamento de falhas, rate limiting, timeouts).

---

## Resumo Rápido

| Pilar | Pergunta-chave | Foco no Backend / API |
| :--- | :--- | :--- |
| **Confidencialidade** | Quem pode ver esses dados? | HTTPS/TLS, criptografia, controle de acesso, cuidado com dados em memória. |
| **Integridade** | Esses dados são confiáveis e não foram alterados? | Hashes/checksums, assinaturas digitais, validação de entrada. |
| **Disponibilidade** | O sistema está no ar quando preciso? | Redundância, load balancer, resiliência. |

