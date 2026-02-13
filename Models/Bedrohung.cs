namespace WeltRettung.Models;

public class Bedrohung
{
    public int Id { get; set; }
    public string Bedrohungsname { get; set; }
    public bool BedrohungReal { get; set; }
    public int Bedrohungsgrad { get; set; }
    public int AggressorId { get; set; }
    public Aggressor? Aggressor { get; set; }
    public int? HeldId { get; set; }
    public Held? Held { get; set; }
}