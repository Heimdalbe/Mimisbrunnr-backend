namespace Mimisbrunnr.Domain.Verkiezingsmodule;

public class Kandidaat : Entity
{
    #region Fields
    private string _name;
    private int _aantalStemmen;
    #endregion
    
    #region Properties
    public string Name
    {
        get { return _name; }
        set { _name = Guard.Against.NullOrEmpty(value); }
    }
    
    public int AantalStemmen 
    { 
        get { return _aantalStemmen; }
        private set { _aantalStemmen = value; } 
    }
    #endregion
    
    #region Methods
    
    public void AddStem() => AantalStemmen++;
    
    #endregion
    
    #region Constructors
    public Kandidaat(string name)
    {
        Name = name;
        AantalStemmen = 0;
    }
    #endregion
}