using System.Security.Cryptography;

// 1. Hash esperado (a "impressão digital" original do arquivo)
// Normalmente você obtém esse valor no site oficial do desenvolvedor ou em uma fonte confiável.
// Se um único bit do arquivo mudar, esse texto de 64 caracteres muda completamente.
string expectedHash = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855";

// 2. Lê todos os bytes (dados brutos) do arquivo que foi baixado para a memória
byte[] fileBytes = File.ReadAllBytes("app-installer.exe");

// 3. Calcula o hash SHA-256 do arquivo baixado e converte o resultado para texto em hexadecimal minúsculo
string actualHash = Convert.ToHexStringLower(SHA256.HashData(fileBytes));

// 4. Compara o hash esperado com o hash real de forma segura
// Aqui usamos FixedTimeEquals em vez de "==" para evitar ataques de temporização (timing attacks),
// pois ele leva sempre o mesmo tempo para comparar todos os bytes, mesmo se o primeiro já for diferente.
// Convert.FromHexString transforma os textos hexadecimais de volta em bytes para a comparação.
bool isValid = CryptographicOperations.FixedTimeEquals(
    Convert.FromHexString(expectedHash),
    Convert.FromHexString(actualHash)
);

// 5. Se os hashes forem diferentes, significa que o arquivo foi alterado ou corrompido
if (!isValid)
{
    throw new InvalidOperationException("Falha de integridade: o arquivo foi alterado!");
}

// 6. Se forem iguais, temos certeza de que o arquivo é idêntico ao original
Console.WriteLine("Integridade confirmada.");
