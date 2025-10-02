using System.Text;
using DesafioProjetoHospedagem.Models;

// Alterando a codificação do console para suportar caracteres especiais
// Console.OutputEncoding = Encoding.UTF8;

// Criando os modelos de hóspedes e cadastra na lista de hóspedes
List<Pessoa> hospedes = new List<Pessoa>();

// Criando os hóspedes
Pessoa p1 = new Pessoa(nome: "Leonardo", sobrenome: "Lopes");
Pessoa p2 = new Pessoa(nome: "Vinicius", sobrenome: "Andrade");
Pessoa p3 = new Pessoa(nome: "Carlos", sobrenome: "Vinicius");

// Adicionando os hóspedes à lista
hospedes.Add(p1);
hospedes.Add(p2);
hospedes.Add(p3);

// Criando a suíte
Suite suite = new Suite(tipoSuite: "Suíte de Luxo", capacidade: 3, valorDiaria: 60);

// Criando uma nova reserva e passando a suíte e os hóspedes
Reserva reserva = new Reserva(diasReservados: 5);

reserva.CadastrarSuite(suite);
reserva.CadastrarHospedes(hospedes);

// Exibindo no console a quantidade de hóspedes e o valor da diária
Console.WriteLine($"Hóspedes: {reserva.ObterQuantidadeHospedes()}");

foreach (var hospede in reserva.Hospedes)
{
    Console.WriteLine($"- {hospede.NomeCompleto}");
}

Console.WriteLine();
Console.WriteLine($"Capacidade da suíte: {reserva.Suite.Capacidade}");
Console.WriteLine();
Console.WriteLine($"Dias reservados: {reserva.DiasReservados}");
Console.WriteLine($"Valor da diária da suíte: {reserva.Suite.ValorDiaria}");
Console.WriteLine();
Console.WriteLine($"Valor total: {reserva.CalcularValorDiaria()}");