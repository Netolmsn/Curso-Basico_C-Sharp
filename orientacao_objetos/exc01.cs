class Banco
{
    public int Id;
    public string titular;
    public double saldo;
    public string senha;

    public void ExibirDadosConta()
    {
        Console.WriteLine(Id);
        Console.WriteLine(titular);
        Console.WriteLine(saldo);
        Console.WriteLine(senha);
        
    }
}

class Veiculo
{
    public int fabricacao;
    public string placa;
    public string modelo;
    public int velocidade = 0;

    public void ExibirInformacoes()
    {
        Console.WriteLine(fabricacao);
        Console.WriteLine(placa);
        Console.WriteLine(modelo);
        Console.WriteLine(velocidade);
    }
    public void Acelerar()
    {
        Console.WriteLine("Acelerando...");
        if (velocidade < 75)
        {
            velocidade = velocidade + 10;
        }
    }
    public void Frear()
    {
       Console.WriteLine("Freando...");
       if (velocidade > 0)
        {
            velocidade = velocidade - 15;
        }
    }

    public void Buzinar()
    {
        Console.WriteLine("Buzinando....");
    } 
}
