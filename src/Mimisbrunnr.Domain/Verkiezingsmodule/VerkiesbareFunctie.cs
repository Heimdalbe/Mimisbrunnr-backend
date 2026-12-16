namespace Mimisbrunnr.Domain.Verkiezingsmodule;

public class VerkiesbareFunctie : Entity
{
    #region Fields
    private string _name;
    private ICollection<Kandidaat> _kandidaten;
    private ICollection<Voter> _gestemd;
    private bool _stembaar;
    #endregion
    
    #region Properties
    public string Name
    {
        get { return _name; }
        set { _name = Guard.Against.NullOrEmpty(value); }
    }
    
    public ICollection<Kandidaat> Kandidaten
    {
        get { return _kandidaten; }
        set { _kandidaten = Guard.Against.Null(value); }
    }

    public ICollection<Voter> Gestemd
    {
        get  { return _gestemd; }
        set { _gestemd = Guard.Against.Null(value); }
    }
    
    public bool Stembaar
    {
        get { return _stembaar; }
        private set { _stembaar = value; }
    }
    #endregion
    
    #region Methods
    
    public void AddKandidaat(Kandidaat kandidaat)
    {
        if(!Kandidaten.Contains(kandidaat))
            _kandidaten.Add(kandidaat);
    }
    
    public void AddKandidaten(List<Kandidaat> kandidaten)
    {
        kandidaten.ForEach(AddKandidaat);
    }

    public void RemoveKandidaat(Kandidaat kandidaat)
    {
        _kandidaten.Remove(kandidaat);
    }

    public void RemoveKandidaten(List<Kandidaat> kandidaten)
    {
        kandidaten.ForEach(RemoveKandidaat);
    }

    public void MaakStembaar(bool value)
    {
        Stembaar = value && _kandidaten.Count > 0;
    }
    
    #endregion
    
    #region Constructors
    public VerkiesbareFunctie(string name, bool stembaar)
    {
        Name = name;
        Kandidaten = new List<Kandidaat>();
        Gestemd = new List<Voter>();
        Stembaar = stembaar;
    }
    #endregion
}