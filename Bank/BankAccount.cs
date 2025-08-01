namespace Bank;

public class BankAccount
{
    public string NumeroConta { get; }
    public string NomeTitular { get; }
    
    public decimal Saldo { get; private set; }

    public BankAccount(String numeroConta, string nomeTitular)
    {
        NumeroConta = numeroConta;
        NomeTitular = nomeTitular;
        Saldo = 0;
    }

    public bool Depositar(decimal quantia)
    {
        if (quantia <= 0)
        {
            Console.WriteLine("A Quantia tem que ser positiva");
            return false;
        }

        Saldo += quantia;
        return true;
    }

    public bool Sacar(decimal quantia)
    {
        if (quantia <=0)
        {  
           Console.WriteLine("Quantia de saque deve ser positiva");
           return false;
        }

        if (Saldo < quantia)
        {
            Console.WriteLine("saldo insuficiente para esse saque");
            return false;
        }

        Saldo -= quantia;
        return true;
    }
}