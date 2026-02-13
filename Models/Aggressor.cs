namespace WeltRettung.Models;

public class Aggressor
{
    public int Id { get; set; }
    public string Vorname { get; set; }
    public string Nachname { get; set; }
    public string Spezialgebiet { get; set; }
    public Bedrohung? Bedrohung { get; set; }

    public int BedrohungId(WeltRettungDbContext DBcontext)
    {
        if (DBcontext.Bedrohungs.ToList().Find(x => x.AggressorId == this.Id).Id == null)
        {
            return 0;
        }
        else
        { 
            return DBcontext.Bedrohungs.ToList().Find(x => x.AggressorId == this.Id).Id;
        }
    }
}