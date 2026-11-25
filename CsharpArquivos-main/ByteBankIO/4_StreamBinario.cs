partial class Program
{
    static void EscritaBinaria()
    {
        using (FileStream fluxoDeArquivo = new("contaCorrente.txt", FileMode.Create))
        using (BinaryWriter escritor = new(fluxoDeArquivo))
        {
            escritor.Write(456);
            escritor.Write(546544);
            escritor.Write(4000.50);
            escritor.Write("Gustavo Braga");
        }
    }

    static void LeituraBinaria()
    {
        using (FileStream fluxoDeArquivo = new("contaCorrente.txt", FileMode.Open))
        using (BinaryReader leitor = new(fluxoDeArquivo))
        {
            int agencia = leitor.ReadInt32();
            int numeroConta = leitor.ReadInt32();
            double saldo = leitor.ReadDouble();
            string titular = leitor.ReadString();

            Console.WriteLine($"{agencia}/{numeroConta} {titular} {saldo}");
        }
    }
}
