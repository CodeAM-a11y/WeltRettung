namespace WeltRettung.Models;

public class Held
{
    public int Id { get; set; }
    public string Beruf { get; set; }
    public string Vorname { get; set; }
    public string Nachname { get; set; }
    public string EMail { get; set; }
    public bool über18 { get; set; }
    public int HeldenStärke { get; set; }
    public Bedrohung? Bedrohung { get; set; }
}