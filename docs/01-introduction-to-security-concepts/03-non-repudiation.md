# ✍️ Não Repúdio (*Non-Repudiation*)

**Módulo:** Introduction to Security Concepts  
**Aula 03:** Non-Repudiation

**Não repúdio** (*non-repudiation*) é a garantia de que uma parte **não consegue negar** ter enviado, recebido, assinado ou processado determinados dados. Ele não faz parte formalmente do modelo AAA, mas complementa a **Integridade** (Tríade CIA) e a **Responsabilidade** (AAA) com um nível mais forte de prova.

---

## 1. Ideia central e analogia

- **Repúdio:** negar a verdade ou validade de uma ação.
- **Não repúdio:** impedir essa negação com evidência verificável.
- **Analogia da aula:** um **recibo de entrega assinado**. Depois de assinar, fica difícil alegar que a encomenda nunca chegou.
- **Cenário Bob → Alice:** Bob não deve conseguir negar que enviou a mensagem, e Alice não deve conseguir negar que a recebeu (quando há confirmação/recibo assinado).

---

## 2. Não repúdio vs. Responsabilidade (*Accountability*)

Embora ambos envolvam rastreamento de ações, a diferença está no **nível de prova**:

| Aspecto | Responsabilidade (*Accountability*) | Não repúdio (*Non-Repudiation*) |
| :--- | :--- | :--- |
| **Foco** | Registrar eventos para auditoria e investigação. | Provar de forma verificável a autoria/participação. |
| **Ponto fraco típico** | Se duas pessoas compartilham a mesma conta/credencial, o log mostra a conta, mas não prova quem estava digitando. | Exige gestão rigorosa de chaves privadas, certificados e tempo confiável (timestamp). |
| **Mecanismos comuns** | Logs de auditoria, trilhas de eventos, SIEM, correlação de requisições. | Assinaturas digitais (PKI), certificados, recibos criptográficos, *audit logs* encadeados/imutáveis. |

---

## 3. Onde isso aparece em APIs e Backend

- **Webhooks assinados** (ex.: validar assinatura HMAC/assimétrica do provedor para garantir origem e integridade).
- **Operações financeiras ou contratuais** (aprovação de pagamento, emissão de documento, aceite de termo).
- **Comunicação entre serviços** (mTLS, JWT assinado com chave privada, *non-repudiation* de eventos críticos).

> ⚠️ **Nota técnica:** Um *hash* simples ou um segredo compartilhado (como HMAC clássico) prova integridade entre quem conhece o segredo, mas **não** oferece não repúdio isolado como uma **assinatura assimétrica** (chave privada exclusiva do remetente + chave pública para verificação), porque ambos os lados compartilham a mesma chave.
