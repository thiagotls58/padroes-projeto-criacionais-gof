namespace SimpleFactory;

public class PizzaFactory
{
    public static Pizza? CriarPizza(string tipo)
    {
        Pizza? pizza = tipo switch
        {
            "1" => new PizzaMussarela(),
            "2" => new PizzaCalabresa(),
            _ => null
        };
        return pizza;
    }
}