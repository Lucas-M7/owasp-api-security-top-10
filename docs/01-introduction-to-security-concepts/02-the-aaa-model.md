# 🔑 O Modelo AAA (Autenticação, Autorização e Responsabilidade)

**Módulo:** Introduction to Security Concepts  
**Aula 02:** The AAA Model - Authentication, Authorization, Accountability

O **Modelo AAA** (*Authentication, Authorization, Accountability*) é um dos pilares operacionais da segurança da informação. Enquanto a Tríade CIA define **o que** precisamos proteger, o modelo AAA ajuda a controlar **quem entra**, **o que pode fazer** e **o que ficou registrado**.

---

## 1. Autenticação (*Authentication*)

Responde à pergunta: **"Você é quem diz ser?"**

Para provar a identidade, o sistema exige evidências (fatores), normalmente agrupadas em três categorias:

| Fator | Ideia central | Exemplos |
| :--- | :--- | :--- |
| **Algo que você sabe** (*Knowledge*) | Segredo memorizado ou conhecido pelo usuário. | Senha, PIN, pergunta/resposta secreta. |
| **Algo que você tem** (*Possession*) | Artefato físico ou credencial digital sob posse do usuário. | Chave física (FIDO2/YubiKey), smart card, certificado digital, celular com app autenticador (TOTP). |
| **Algo que você é** (*Inherence*) | Característica biológica ou comportamental única. | Impressão digital, reconhecimento facial, voz. |

### Autenticação Multifator (MFA)
**MFA** exige **dois ou mais fatores independentes** para concluir a autenticação (ex.: senha + código no celular ou biometria). Analogia da aula: adicionar mais fechaduras na porta, comprometer um fator não basta para invadir a conta.

---

## 2. Autorização (*Authorization*)

Responde à pergunta: **"O que você tem permissão para fazer?"**

Acontece **depois** da autenticação. Mesmo que o sistema saiba quem você é, ele ainda precisa verificar se o seu papel, escopo ou vínculo com o recurso permite aquela operação.

- Em APIs modernas, costuma envolver **RBAC** (papéis, ex.: `Teacher`, `Admin`), **ABAC/policies** e **verificação de propriedade de recurso** (evitando falhas como BOLA/IDOR).
- Muitas vezes é centralizada em serviços de segurança ou *authorization servers* (ex.: OAuth 2.0 / OpenID Connect).

---

## 3. Responsabilidade (*Accountability*)

Responde à pergunta: **"Quem fez o quê, onde e quando?"**

É a capacidade de rastrear ações de usuários e sistemas por meio de **logs de auditoria, trilhas de eventos e telemetria**.

### Exemplo prático
Em um sistema escolar, se a nota de um aluno for alterada sem explicação, a **responsabilidade** permite consultar o histórico e descobrir qual professor fez a alteração, em qual horário e de qual turma, viabilizando investigação forense, auditoria e responsabilização.

> 💡 **Cuidado em APIs:** Logs de auditoria precisam registrar contexto suficiente (`ActorId`, `Action`, `ResourceId`, `Timestamp`, `CorrelationId`), mas **nunca** devem vazar segredos (senhas, tokens, chaves de API) ou dados sensíveis desnecessários.

---

## Resumo Comparativo

| Pilar | Momento no fluxo | Falha comum em APIs |
| :--- | :--- | :--- |
| **Authentication** | 1º — Entrada / identidade | Senhas fracas, ausência de MFA em contas críticas, validação falha de JWT. |
| **Authorization** | 2º — Decisão de acesso | Checar só se está logado, esquecer de validar role ou dono do recurso (BOLA/BFLA). |
| **Accountability** | Contínuo — Registro e auditoria | Não logar operações críticas, apagar/alterar logs sem controle, expor PII nos logs. |