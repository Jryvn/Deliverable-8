namespace Deliverable_8;

class Program
{
    static void Main(string[] args)
    {
        Coin coin = new Coin();
        coin.Value = 25;
        for( int i = 0; i < 10; i++)
        {
            Console.WriteLine($"{coin.Value}:{coin.Flip()}");
        }
    }
}
