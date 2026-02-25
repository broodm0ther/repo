namespace GitIntegrationLab.Modules
{
    public class Greeting
    {
        public string SayHello(string name)
        {
            if (string.IsNullOrEmpty(name))
                return "Hello, stranger!";
            return $"Hello, dear {name}!";
        }
    }
}
