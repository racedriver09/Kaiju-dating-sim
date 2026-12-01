// kaiju ska ha kärlekts nivå baserad på dina svar till den
// Man ska kuna fråga saker samt svara 
// Slutligt ska suman av dina "kärlekts poäng" visa om du van eller fellorade
public class Kaiju
{
   public int Effection = 0;
    public float size;
    public string? skin;
    public string? mouth;

    public string? spechal;
    public string? hands;

    public string? likes;

    public string? dyslikes;
    public void Finnal_answer()
    {
        if (Effection <= 20)
        {
            Console.WriteLine("The angrey kaiju proceded to eat you out how bad of a partner you would have bin");

        }
        else if (Effection <= 40)
        {
            Console.WriteLine("The kaiju did not like you and left into the ochean");
        }
        else if (Effection <= 50)
        {
            Console.WriteLine("The kaiju really liked you and you both went to destroy the nearest city");
        }

    }    
}

