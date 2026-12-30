public interface ICommand
{
    Game game {get; set;}
    public void Execute<T>(T argument);
}