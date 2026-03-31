public class DK : Character
{
    public string? Species { get; set; }
  public override string Display()
  {
    return $"Id: {Id}\nName: {Name}\nDescription: {Description}\nAlias: {string.Join(", ", Species)}\n";
  }
}