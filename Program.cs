///////////////////////////////////////////////////

using System.Reflection;
using Aula_C__15._06._2026.Models;

///////////////////////////////////////////////////

bool continuar = true;

void EscreverLista(string linha1, string linha2, string linha3, string linha4, string linha5, string linha6, string linha7, string linha8, string linha9, string linha10)
{
    Console.WriteLine("Digite o número ao lado da opção desejada");
    Console.WriteLine($"0 - Sair");
    if(linha1 is not null)  Console.WriteLine($"1 - {linha1}");
    if(linha2 is not null)  Console.WriteLine($"2 - {linha2}");
    if(linha3 is not null)  Console.WriteLine($"3 - {linha3}");
    if(linha4 is not null)  Console.WriteLine($"4 - {linha4}");
    if(linha5 is not null)  Console.WriteLine($"5 - {linha5}");
    if(linha6 is not null)  Console.WriteLine($"6 - {linha6}");
    if(linha7 is not null)  Console.WriteLine($"7 - {linha7}");
    if(linha8 is not null)  Console.WriteLine($"8 - {linha8}");
    if(linha9 is not null)  Console.WriteLine($"9 - {linha9}");
    if(linha10 is not null)  Console.WriteLine($"10 - {linha10}");
}

///////////////////////////////////////////////////

// =====================================================================================================
/*/////////////      Parte 1            */ Console.WriteLine("=======Parte 1=======");
// =====================================================================================================

// -----------------------------------------------------------------------------------------------------
/*/////////////      Aluno              */ Console.WriteLine("=======Aluno=======");
// -----------------------------------------------------------------------------------------------------

Aluno aluno = new();
aluno.Nome = "João";
aluno.Matricula = 100000000;

while (continuar)
{
    EscreverLista("Adicionar Nota", "Apresentar Aluno", "", "", "", "", "", "", "", "");
    switch (Console.ReadLine())
    {
        case "1":
            aluno.AdicionarNota();
            break;
        
        case "2":
            aluno.Apresentar();
            break;
        
        case "0":
            Console.WriteLine("Agradecemos a preferência");
            continuar = false;
            break;
    }
}

continuar = true;
//////////////////////////////////////

// -----------------------------------------------------------------------------------------------------
/*/////////////      Produto            */ Console.WriteLine("\n=======Produto=======\n");
// -----------------------------------------------------------------------------------------------------

Produto produto = new();

produto.Nome = "Cookie";
produto.Preco = (599 / 100);
produto.Quantidade = 10;
produto.Apresentar();

//////////////////////////////////////

// -----------------------------------------------------------------------------------------------------
/*/////////////      Livro              */ Console.WriteLine("\n=======Livro=======\n");
// -----------------------------------------------------------------------------------------------------

Livro livro = new();

livro.Titulo = "Cookie";
livro.Autor = "(599 / 100)";
livro.NumeroPaginas = 100;
livro.Apresentar();

//////////////////////////////////////

// -----------------------------------------------------------------------------------------------------
/*/////////////      Conta Bancária    */ Console.WriteLine("\n=======Conta Bancária=======\n");
// -----------------------------------------------------------------------------------------------------

ContaBancaria contaBancaria = new();

Console.WriteLine("Digite um número para a Conta Bancária");
contaBancaria.NumeroConta = int.Parse(Console.ReadLine()!);
decimal valor;

while (continuar)
{
    EscreverLista("Depositar", "Sacar", "Mostrar Saldo", "", "", "", "", "", "", "");
    switch (int.Parse(Console.ReadLine()!))
    {
        case 1:
            Console.Write("Digite o valor que deseja depositar: R$ ");
            valor = decimal.Parse(Console.ReadLine()!);
            contaBancaria.Depositar(valor);
            break;
        case 2:
            Console.Write("Digite o valor que deseja sacar: R$ ");
            valor = decimal.Parse(Console.ReadLine()!);
            contaBancaria.Sacar(valor);
            break;
        case 3:
            contaBancaria.MostrarSaldo();
            break;
        case 0:
            Console.Write("Agradeçemos a preferência");
            continuar = false;
            break;
        default:
            Console.Write("Operação Inválida");
            break;
    }
}
continuar = true;
//////////////////////////////////////

// -----------------------------------------------------------------------------------------------------
/*/////////////      Carro              */ Console.WriteLine("\n=======Carro=======\n");
// -----------------------------------------------------------------------------------------------------

Carro carro = new();

carro.Marca = "Cookie";
carro.Modelo = "(599 / 100)";
carro.Ano = 2000;
carro.Ano = 100;
carro.Apresentar();

//////////////////////////////////////

// -----------------------------------------------------------------------------------------------------
/*/////////////      Pessoa             */ Console.WriteLine("\n=======Pessoa=======\n");
// -----------------------------------------------------------------------------------------------------

Pessoa pessoa = new();

pessoa.Idade = 100;
pessoa.Apresentar();

//////////////////////////////////////

// -----------------------------------------------------------------------------------------------------
/*/////////////      Retãngulo          */ Console.WriteLine("\n=======Retângulo=======\n");
// -----------------------------------------------------------------------------------------------------

Retangulo retangulo = new();
while (continuar)
{
    EscreverLista("Adicionar Altura", "Adicionar Base", "Calcular Área", "Apresentar", "", "", "", "", "", "");
    switch (Console.ReadLine())
    {
        case "1":
            Console.WriteLine("Digite o valor para a altura");
            retangulo.Altura = double.Parse(Console.ReadLine()!);
            break;
        
        case "2":
            Console.WriteLine("Digite o valor para a base");
            retangulo.Base = double.Parse(Console.ReadLine()!);
            break;
        
        case "3":
            retangulo.CalcularArea();
            break;
        
        case "4":
            retangulo.Apresentar();
            break;
        
        case "0":
            Console.WriteLine("Agradecemos a preferência");
            continuar = false;
            break;
    }
}

continuar = true;
//////////////////////////////////////

// -----------------------------------------------------------------------------------------------------
/*/////////////      Funcionario        */ Console.WriteLine("\n=======Funcionario=======\n");
// -----------------------------------------------------------------------------------------------------

Funcionario funcionario = new();

Console.WriteLine("Digite um nome");
funcionario.Nome = Console.ReadLine()!;

while (continuar)
{
    EscreverLista("Mudar Salário", "Apresentar", "", "", "", "", "", "", "", "");
    switch (Console.ReadLine())
    {
        case "1":
            Console.WriteLine("Digite o novo salário");
            funcionario.Salario = double.Parse(Console.ReadLine()!);
            break;
        
        case "2":
            funcionario.Apresentar();
            break;
        
        case "0":
            Console.WriteLine("Agradecemos a preferência");
            continuar = false;
            break;
    }
}

continuar = true;
//////////////////////////////////////

// =====================================================================================================
/*/////////////      Parte 2            */ Console.WriteLine("\n\n=======Parte 2=======\n\n");
// =====================================================================================================

// -----------------------------------------------------------------------------------------------------
/*/////////////      Círculo            */ Console.WriteLine("\n=======Círculo=======\n");
// -----------------------------------------------------------------------------------------------------

Circulo circulo = new();

circulo.Raio = 5;
Console.WriteLine($"Diâmetro: {circulo.Diametro}");
Console.WriteLine($"Área: {circulo.Area}");

//////////////////////////////////////

// -----------------------------------------------------------------------------------------------------
/*/////////////      Data               */ Console.WriteLine("\n=======Data=======\n");
// -----------------------------------------------------------------------------------------------------

Data data = new();

data.Dia = 30;
data.Dia = 100;
data.Mes = 10;
data.Mes = 100;
data.Ano = 2015;
data.Ano = 2700;
data.MostrarData();

//////////////////////////////////////

// -----------------------------------------------------------------------------------------------------
/*/////////////      Temperatura        */ Console.WriteLine("\n=======Temperatura=======\n");
// -----------------------------------------------------------------------------------------------------

Temperatura temperatura = new();

temperatura.Celsius = 10;
temperatura.Celsius = 100;
temperatura.MostrarTemperaturas();

//////////////////////////////////////

// -----------------------------------------------------------------------------------------------------
/*/////////////      Voo                */ Console.WriteLine("\n=======Voo=======\n");
// -----------------------------------------------------------------------------------------------------

Voo voo = new();

voo.NumeroVoo = 10;
voo.Origem = "Caxias do Sul";
voo.Destino = "São Paulo";
voo.MostrarVoo();

voo.Origem = "São Paulo";
voo.Destino = "Caxias do Sul";
voo.MostrarVoo();

//////////////////////////////////////

// -----------------------------------------------------------------------------------------------------
/*/////////////      Paciente           */ Console.WriteLine("\n=======Paciente=======\n");
// -----------------------------------------------------------------------------------------------------

Paciente paciente = new();

paciente.Nome = "Pessoa";
paciente.Altura = 2;
paciente.Peso = 50;
Console.WriteLine(paciente.IMC());

//////////////////////////////////////

// -----------------------------------------------------------------------------------------------------
/*/////////////      Triângulo          */ Console.WriteLine("\n=======Conta Bancária=======\n");
// -----------------------------------------------------------------------------------------------------

Triangulo triangulo = new();

triangulo.LadoA = 30;
triangulo.LadoA = -100;
triangulo.LadoB = 10;
triangulo.LadoB = -100;
triangulo.LadoC = 15;
triangulo.LadoC = -2700;
triangulo.Apresentar();

//////////////////////////////////////

// -----------------------------------------------------------------------------------------------------
/*/////////////      Imóvel             */ Console.WriteLine("\n=======Imóvel=======\n");
// -----------------------------------------------------------------------------------------------------

Imovel imovel = new();

imovel.Endereco = "Rua";
imovel.Valor = 1200;
Console.WriteLine("Valor: R$" + imovel.Valor);
imovel.AplicarDesconto(10);
Console.WriteLine("Valor: R$" + imovel.Valor);

continuar = true;
//////////////////////////////////////

// -----------------------------------------------------------------------------------------------------
/*/////////////      Agenda             */ Console.WriteLine("\n=======Agenda=======\n");
// -----------------------------------------------------------------------------------------------------

Agenda agenda = new();

while (continuar)
{
    EscreverLista("Adicionar Contato", "ListarContatos", "", "", "", "", "", "", "", "");
    switch (Console.ReadLine())
    {
        case "1":
            agenda.AdicionarContato();
            break;
        
        case "2":
            agenda.ListarContatos();
            break;
        
        case "0":
            Console.WriteLine("Agradecemos a preferência");
            continuar = false;
            break;
    }
}

continuar = true;
//////////////////////////////////////

// -----------------------------------------------------------------------------------------------------
/*/////////////      Empresa            */ Console.WriteLine("\n=======Empresa=======\n");
// -----------------------------------------------------------------------------------------------------

Empresa empresa = new();

while (continuar)
{
    EscreverLista("Adicionar Funcionário", "Alterar Salário", "Mostrar Folha de Pagamento", "", "", "", "", "", "", "");
    switch (Console.ReadLine())
    {
        case "1":
            Console.WriteLine(empresa.AdicionarFuncionario());
            break;
        
        case "2":
            Console.WriteLine("Digite o nome do funcionário que deseja alterar o salário");
            string nome = Console.ReadLine()!;
            Console.WriteLine("Digite o novo salário do funcionário");
            double salario = double.Parse(Console.ReadLine()!);
            empresa.AlterarSalario(nome, salario);
            break;
        
        case "3":
            empresa.MostrarFolha();
            break;
        
        case "0":
            Console.WriteLine("Agradecemos a preferência");
            continuar = false;
            break;
    }
}
