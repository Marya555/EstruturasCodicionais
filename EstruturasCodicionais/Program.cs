// ============ Exercício 1: Entrada em balada ============
Console.WriteLine("=== Entrada na Balada ===");
Console.Write("Digite sua idade: ");
int idade = Convert.ToInt32(Console.ReadLine());

Console.Write("Digite seu sexo (M/F): ");
string sexo = Console.ReadLine().ToUpper();

Console.Write("Você possui ingresso? (true/false): ");
bool ingresso = Convert.ToBoolean(Console.ReadLine());

if ((ingresso && idade >= 18) || (sexo == "F" && idade >= 18))
{
    Console.WriteLine("Pode entrar na balada!");
}
else
{
    Console.WriteLine("Não pode entrar.");
}

Console.WriteLine();


// ============ Exercício 2: Desconto no cinema ============
Console.WriteLine("=== Desconto no Cinema ===");
Console.Write("Digite sua idade: ");
int idadeCinema = Convert.ToInt32(Console.ReadLine());

Console.Write("Você é estudante? (true/false): ");
bool estudante = Convert.ToBoolean(Console.ReadLine());

if (idadeCinema < 12 || estudante || idadeCinema > 60)
{
    Console.WriteLine("Paga meia entrada.");
}
else
{
    Console.WriteLine("Paga entrada inteira.");
}

Console.WriteLine();


// ============ Exercício 3: Acesso ao jogo online ============
Console.WriteLine("=== Acesso ao Jogo Online ===");
Console.Write("Digite sua idade: ");
int idadeJogo = Convert.ToInt32(Console.ReadLine());

Console.Write("Possui assinatura? (true/false): ");
bool assinatura = Convert.ToBoolean(Console.ReadLine());

if ((assinatura && idadeJogo > 16) || (!assinatura && idadeJogo > 18))
{
    Console.WriteLine("Acesso liberado!");
}
else
{
    Console.WriteLine("Acesso negado.");
}

Console.WriteLine();


// ============ Exercício 4: Aprovado, Recuperação ou Reprovado ============
Console.WriteLine("=== Situação do Aluno ===");
Console.Write("Digite a primeira nota: ");
double nota1 = Convert.ToDouble(Console.ReadLine());

Console.Write("Digite a segunda nota: ");
double nota2 = Convert.ToDouble(Console.ReadLine());

Console.Write("Digite a terceira nota: ");
double nota3 = Convert.ToDouble(Console.ReadLine());

double media = (nota1 + nota2 + nota3) / 3;

Console.WriteLine($"Média final: {media:F1}");

if (media >= 7)
{
    Console.WriteLine("Aluno aprovado!");
}
else if (media >= 5 && media < 7)
{
    Console.WriteLine("Aluno em recuperação.");
}
else
{
    Console.WriteLine("Aluno reprovado.");
}
