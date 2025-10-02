namespace DesafioProjetoHospedagem.Models;

public class Reserva
{
    public List<Pessoa> Hospedes { get; set; }
    public Suite Suite { get; set; }
    public int DiasReservados { get; set; }

    public Reserva() { }

    public Reserva(int diasReservados)
    {
        DiasReservados = diasReservados;
    }

    public void CadastrarHospedes(List<Pessoa> hospedes)
    {
        // Verificando se a capacidade é maior ou igual ao número de hóspedes sendo recebido
        if (hospedes.Count <= Suite.Capacidade)
        {
            Hospedes = hospedes;
        }

        // Caso contrário, o programa irá mostrar um erro de exceção
        else
        {
            try
            {
                throw new Exception("A capacidade da suíte é menor que o número de hóspedes.");
            }
            catch (Exception exception)
            {
                Console.WriteLine($"Erro: {exception.Message}");
            }
        }
    }

    public void CadastrarSuite(Suite suite)
    {
        Suite = suite;
    }

    public int ObterQuantidadeHospedes()
    {
        // Retornando a quantidade de hóspedes, será zero caso a suíte não possua a capacidade de receber a quantidade total de hóspedes
        return Hospedes?.Count ?? 0;
    }

    public decimal CalcularValorDiaria()
    {
        // Verificando se há hóspedes cadastrados
        if (Hospedes == null || Hospedes.Count == 0)
        {
            try
            {
                throw new Exception("Nenhum hóspede cadastrado na reserva.");
            }

            catch (Exception exception)
            {
                Console.WriteLine($"Erro: {exception.Message}");
            }
            return 0;
        }

        else
        {
            // Calculando o valor total da reserva
            decimal valorTotal = DiasReservados * Suite.ValorDiaria;

            if (DiasReservados >= 10)
            {
                // valorTotal = valorTotal - (0.1*valorTotal);
                // valorTotal-= valorTotal * 0.1M;
                // Multiplicar por 0.9 é a mesma coisa que aplicar 10% de desconto
                valorTotal *= 0.9M;
            }

            return valorTotal;
        }

    }
}