using System;
using System.Net.Http.Headers;

namespace Deliverable_8;

public class Coin
{
    public int Value {get; set;}
    public string Flip()
    {
        Random random = new Random();
        return (random.Next(2)==0)? "heads": "tails";
    }
}
