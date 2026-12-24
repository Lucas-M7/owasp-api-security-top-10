# 🛡️ Autorização, Permissões e Funções (RBAC)

**Módulo:** Introduction to Security Concepts  
**Aula 04:** Authorization and Permissions

Depois de entender quem é o usuário (autenticação) e o que ficou registrado (responsabilidade/não repúdio), esta aula aprofunda a **autorização**: como definir e gerenciar **o que** cada identidade pode fazer em um sistema.

> 📝 **Nota de transcrição:** Onde a tradução automática menciona *"regra"* como equivalente a cargo, o termo original em inglês é **role** (papel/função), base do **RBAC** (*Role-Based Access Control*).

---

## 1. Permissões vs. Funções (*Roles*)

- **Permissão (*Permission*):** é a regra granular sobre uma ação em um recurso (ex.: `accounts:read`, `files:write`, `files:delete`).
- **Função / Papel (*Role*):** é um agrupamento de permissões relacionadas (como um cargo ou perfil) atribuído a usuários para facilitar a manutenção em escala.

Em vez de sair configurando 30 permissões na mão para cada conta, você atribui uma *role* e o usuário herda o conjunto associado a ela.

---

## 2. Exemplo da Aula: Aplicativo Bancário

| Papel (*Role*) | Escopo típico de permissões | Limite importante |
| :--- | :--- | :--- |
| **Cliente** (*Customer*) | Visualizar e gerenciar **apenas a própria conta**. | Não acessa contas de terceiros nem configurações do sistema. |
| **Funcionário do banco** (*Employee*) | Consultar e operar contas de clientes conforme atendimento. | Não deveria ter acesso irrestrito a configurações críticas de infraestrutura. |
| **Administrador** (*Admin*) | Alterar configurações e administração do sistema. | Por privacidade/segregação de funções, pode **não** ter acesso direto a dados de clientes. |

---

## 3. O que o RBAC sozinho NÃO resolve

Um erro comum em APIs é parar na checagem de *role* (`[Authorize(Roles = "Customer")]`). No exemplo bancário, um cliente autenticado com a *role* `Customer` ainda precisa passar por **checagem de propriedade** (ex.: `account.OwnerId == currentUserId`). Sem isso, abrem-se portas para:
- **BOLA / IDOR** (*API1:2023*): acessar ou alterar o recurso de outro usuário trocando um ID na URL.
- **BFLA** (*API5:2023*): executar endpoints administrativos sem ter a permissão/função exigida.

---

## 4. Conexão com os Próximos Conceitos
- **Privilégio mínimo (*Least Privilege*):** conceder apenas o estritamente necessário para a tarefa.
- **Escalonamento de privilégios (*Privilege Escalation*):** vertical (usuário comum virando admin) ou horizontal (acessar dados de outro usuário no mesmo nível).
