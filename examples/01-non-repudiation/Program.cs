using System.Security.Cryptography;
using System.Text;

// Mensagem que Bob quer enviar para Alice (ex.: payload de uma operação crítica)
string message = "Bob autoriza o envio do documento #42 para Alice.";

// Converte o texto da mensagem para bytes em UTF-8 (padrão usado em APIs e criptografia)
byte[] messageBytes = Encoding.UTF8.GetBytes(message);

// Gera um par de chaves RSA (2048 bits) para simular a identidade criptográfica de Bob.
// No dia a dia, a chave privada ficaria protegida em um HSM/cofre/certificado e NUNCA seria compartilhada.
using RSA bobKeyPair = RSA.Create(2048);

// Exporta apenas a chave pública (que pode ser distribuída para Alice/API verificar a assinatura)
byte[] bobPublicKey = bobKeyPair.ExportSubjectPublicKeyInfo();

// 1. ASSINATURA (lado de Bob):
// Bob assina o hash SHA-256 da mensagem usando a PRÓPRIA chave privada.
// Isso gera prova de autoria (não repúdio) + integridade.
byte[] signature = bobKeyPair.SignData(
    messageBytes,
    HashAlgorithmName.SHA256,
    RSASignaturePadding.Pss
);

// Simula um cenário onde Alice tenta alterar a mensagem após receber.
// Se você quiser testar a falha de não repúdio, troque "false" por "true".
bool simulateTampering = false;
byte[] receivedMessageBytes = simulateTampering
    ? Encoding.UTF8.GetBytes("Bob NUNCA autorizou o envio do documento #42.")
    : messageBytes;

// 2. VERIFICAÇÃO (lado de Alice / API):
// Cria um verificador usando APENAS a chave pública de Bob (ele não consegue forjar assinaturas).
using RSA verifier = RSA.Create();
verifier.ImportSubjectPublicKeyInfo(bobPublicKey, out _);

// Confere se a assinatura corresponde exatamente à mensagem recebida
bool isValidSignature = verifier.VerifyData(
    receivedMessageBytes,
    signature,
    HashAlgorithmName.SHA256,
    RSASignaturePadding.Pss
);

if (isValidSignature)
{
    // Se for true, Bob não consegue negar com facilidade que assinou esse conteúdo exato
    Console.WriteLine("Assinatura válida: não repúdio e integridade confirmados.");
}
else
{
    // Se for false, a mensagem foi alterada, a assinatura é falsa ou não veio da chave de Bob
    Console.WriteLine("FALHA: assinatura inválida ou mensagem adulterada.");
}
