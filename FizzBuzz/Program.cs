namespace FizzBuzz
{
    internal class Program
    {
        static void Main(string[] args)
        {
             var detector = new FizzBuzzDetector();

            var input = "Mary had a little lamb Little lamb, little lamb Mary had a little lamb It's fleece was white as snow";

            var res = detector.GetOverlappings(input);
            
            Console.WriteLine($"String: {res.Output}");
            Console.WriteLine($"Count: {res.Count}");
        }
    }
}
