namespace Api.Models;

public class TodoItem
{
    public int ID {get; set;}
    public string Title {get;get;} = default!;
    public bool IsDone {get;get;}
    public DateTime CreatedAt {get;get;} = DateTime.UtcNow;
}