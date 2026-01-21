// See https://aka.ms/new-console-template for more information


using SimpleFactory;

var opcao = Menu();
while (opcao != "0")
{
    var pizza = PizzaFactory.CriarPizza(opcao);
    
    if (pizza != null)
    {
        pizza.Preparar();
        pizza.Assar(20);
        pizza.Embalar();
        Console.WriteLine($"Pizza pronta: {pizza.Nome}");
        Console.ReadLine();
    }
    else
    {
        Console.WriteLine("Opção inválida.");
        Console.ReadLine();
    }
    
    opcao = Menu();
}

Console.WriteLine("Operação finalizada. Pressione Enter para continuar...");
Console.ReadLine();
Console.Clear();


string Menu()
{
    Console.Clear();
    
    Console.WriteLine("#### Pizzaria ####");
    Console.WriteLine("Informe a pizza desejada:");
    Console.WriteLine("1 - Mussarela");
    Console.WriteLine("2 - Calabresa");
    Console.WriteLine("0 - Sair");
    Console.Write("Opção selecionada: " );
   
    return Console.ReadLine()?.ToUpper() ?? "0";
}