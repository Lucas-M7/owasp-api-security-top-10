using System;
using System.Collections.Generic;

// --- DADOS SIMULADOS (em uma API real, viriam do banco / identity provider / JWT) ---

// Catálogo de permissões granulares do sistema
const string PermReadOwnAccount = "accounts:read:own";
const string PermManageOwnAccount = "accounts:write:own";
const string PermViewCustomerAccounts = "accounts:read:customers";
const string PermModifySystemConfig = "system:config:write";

// Mapa de Roles -> conjunto de permissões agrupadas (RBAC)
Dictionary<string, HashSet<string>> rolePermissions = new()
{
    ["Customer"] = new() { PermReadOwnAccount, PermManageOwnAccount },
    ["Employee"] = new() { PermViewCustomerAccounts },
    ["Admin"] = new() { PermModifySystemConfig }
};

// Contas bancárias de exemplo com o dono (OwnerId) de cada uma
Dictionary<string, string> accountOwners = new()
{
    ["acc-1"] = "user-lucas",
    ["acc-2"] = "user-maria"
};

// Cenários de teste: (Usuário, Role, Ação desejada, Conta alvo)
(string UserId, string Role, string Permission, string AccountId)[] scenarios =
[
    ("user-lucas", "Customer", PermReadOwnAccount, "acc-1"),      // Deve permitir: dono da conta
    ("user-lucas", "Customer", PermReadOwnAccount, "acc-2"),      // Deve negar: tentativa de BOLA/IDOR
    ("user-admin", "Admin", PermViewCustomerAccounts, "acc-1"),   // Deve negar: segregação de funções
    ("user-admin", "Admin", PermModifySystemConfig, "acc-1"),     // Deve permitir: config do sistema
    ("user-emp",   "Employee", PermViewCustomerAccounts, "acc-2") // Deve permitir: atendimento
];

foreach (var s in scenarios)
{
    bool allowed = IsAuthorized(
        s.UserId,
        s.Role,
        s.Permission,
        s.AccountId,
        rolePermissions,
        accountOwners
    );

    string status = allowed ? "PERMITIDO" : "NEGADO (403)";
    Console.WriteLine($"{status} | user={s.UserId} | role={s.Role} | perm={s.Permission} | acc={s.AccountId}");
}

// Verifica autorização combinando:
// 1) Se a Role possui a permissão exigida
// 2) Se, quando a permissão é "own" (próprio recurso), o usuário realmente é o dono
bool IsAuthorized(
    string userId,
    string role,
    string requiredPermission,
    string accountId,
    Dictionary<string, HashSet<string>> permissionsByRole,
    Dictionary<string, string> ownersByAccount)
{
    // Se a role não existe no mapa, nega por padrão (fail-closed / default deny)
    if (!permissionsByRole.TryGetValue(role, out HashSet<string>? grantedPermissions))
    {
        return false;
    }

    // Confere se a função agrupa a permissão necessária
    if (!grantedPermissions.Contains(requiredPermission))
    {
        return false;
    }

    // Regra extra de escopo: permissões ":own" exigem comprovar propriedade do recurso
    if (requiredPermission.EndsWith(":own", StringComparison.Ordinal))
    {
        return ownersByAccount.TryGetValue(accountId, out string? ownerId)
               && ownerId == userId;
    }

    return true;
}
