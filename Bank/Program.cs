// See https://aka.ms/new-console-template for more information

using Bank;

var minhaConta = new BankAccount("12345-6", "Lucas");

Console.WriteLine($"Bem-vindo, {minhaConta.NomeTitular}");

while (true)
{
    Console.WriteLine("\n=========================");
    Console.WriteLine("   BANCO NOSSA GRANA     ");
    Console.WriteLine("=========================");
    Console.WriteLine("1. Ver Saldo");
    Console.WriteLine("2. Depositar");
    Console.WriteLine("3. Sacar");
    Console.WriteLine("4. Sair");
    Console.Write("Escolha uma opção: ");
    
    string userChoice = Console.ReadLine() ?? "";

    switch (userChoice)
    {
        case "1":
            Console.WriteLine($"Seu saldo atual é: {minhaConta.Saldo:C}");
            break;
        
        case "2":
            Console.WriteLine("Digite o Valor  para depositar: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal quantiaDeposito))
            {
                if (minhaConta.Depositar(quantiaDeposito))
                {
                    Console.WriteLine("Depoisto realizado com sucesso");   
                }
            }
            else
            {
                Console.WriteLine("valor invalido");
            }
            break;
        case "3":
            Console.Write("Digite a quantia para sacar: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal quantiaSaque))
            {
                if (minhaConta.Sacar(quantiaSaque))
                {
                    Console.WriteLine("Saque realizado com sucesso!");
                }
            }
            else
            {
                Console.WriteLine("Valor inválido.");
            }
            break;
        
        case "4":
            Console.WriteLine("Obrigado por usar o nosso banco");
            return;
    }

    Console.WriteLine("\nPressione qualquer tecla para continuar");
    Console.ReadKey();
    Console.Clear();


}