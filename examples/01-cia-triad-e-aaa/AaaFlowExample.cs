using System.Collections.Generic;

// --- DADOS SIMULADOS (em uma API real, isso viria do JWT/Token e do banco de dados) ---

// Quem está tentando executar a ação (ex.: veio do token JWT após o login)
string actorId = "prof-ana";

// Qual o papel (role) desse usuário no sistema
string actorRole = "Teacher";

// ID do aluno cuja nota será alterada
string studentId = "aluno-101";

// Conjunto de IDs de alunos que pertencem à turma da professora Ana
// HashSet é usado aqui por ser rápido para verificar se um ID existe (Contains)
HashSet<string> assignedStudents = new() { "aluno-101", "aluno-102" };

// Repositório falso em memória apenas para armazenar os logs durante o exemplo
InMemoryAuditRepository auditRepository = new();

// Executa o fluxo AAA completo
ProcessGradeUpdate(actorId, actorRole, studentId, assignedStudents, auditRepository);

void ProcessGradeUpdate(
    string currentActorId,
    string currentActorRole,
    string targetStudentId,
    HashSet<string> allowedStudents,
    InMemoryAuditRepository repository)
{
    // 1. AUTENTICAÇÃO: valida se existe uma identidade comprovada para a chamada.
    // Na vida real, aqui entrariam validação de token JWT, hash de senha (Argon2/BCrypt) ou MFA.
    bool isAuthenticated = !string.IsNullOrWhiteSpace(currentActorId);

    if (!isAuthenticated)
    {
        // Em uma API REST, isso equivaleria a HTTP 401 Unauthorized
        Console.WriteLine("Acesso negado: identidade não comprovada (Authentication).");
        return;
    }

    // 2. AUTORIZAÇÃO: mesmo autenticado, verifica se o usuário tem permissão
    // para alterar a nota DAQUELE aluno específico (evita falhas como BOLA/IDOR e BFLA).
    bool hasPermission =
        string.Equals(currentActorRole, "Teacher", StringComparison.OrdinalIgnoreCase)
        && allowedStudents.Contains(targetStudentId);

    // 3. RESPONSABILIDADE (ACCOUNTABILITY): registra o evento para auditoria,
    // tanto em sucesso quanto em falha (tentativas negadas também importam!).
    AuditEntry auditLog = new(
        ActorId: currentActorId,
        Action: "UPDATE_GRADE",
        TargetStudentId: targetStudentId,
        Allowed: hasPermission,
        TimestampUtc: DateTimeOffset.UtcNow
    );

    repository.Save(auditLog);

    if (!hasPermission)
    {
        // Em uma API REST, isso equivaleria a HTTP 403 Forbidden
        Console.WriteLine($"Acesso negado para {currentActorId} (Authorization). Evento registrado na auditoria.");
        return;
    }

    // Só chega aqui se passou por Authentication e Authorization
    Console.WriteLine($"Nota do aluno {targetStudentId} atualizada por {currentActorId}.");
}

// --- TIPOS AUXILIARES (ficam após os top-level statements para evitar CS8803) ---

// Representa um registro imutável de auditoria
record AuditEntry(
    string ActorId,
    string Action,
    string TargetStudentId,
    bool Allowed,
    DateTimeOffset TimestampUtc
);

// Simula um banco de dados/tabela de logs de auditoria
class InMemoryAuditRepository
{
    private readonly List<AuditEntry> _entries = new();

    public void Save(AuditEntry entry)
    {
        _entries.Add(entry);
        Console.WriteLine($"[AUDIT] {entry.TimestampUtc:u} | {entry.ActorId} | {entry.Action} | Aluno={entry.TargetStudentId} | Allowed={entry.Allowed}");
    }
}
