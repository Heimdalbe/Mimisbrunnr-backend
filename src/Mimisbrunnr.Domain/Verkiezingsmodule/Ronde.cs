namespace Mimisbrunnr.Domain.Verkiezingsmodule;

public class Ronde : Entity
{
    #region Fields
    private string _name;
    private ICollection<VerkiesbareFunctie> _verkiesbareFuncties;
    private bool _published;
    #endregion
    
    #region Properties
    public string Name
    {
        get { return _name; }
        set { _name = Guard.Against.NullOrEmpty(value); }
    }
    
    public ICollection<VerkiesbareFunctie> VerkiesbareFuncties
    {
        get { return _verkiesbareFuncties; }
        set { _verkiesbareFuncties = Guard.Against.Null(value); }
    }

    public bool Published
    {
        get { return _published; }
        private set { _published = value; }
    }
    #endregion
    
    #region Methods
    
    public void AddVerkiesbareFunctie(VerkiesbareFunctie verkiesbareFunctie)
    {
        if(!VerkiesbareFuncties.Contains(verkiesbareFunctie))
            _verkiesbareFuncties.Add(verkiesbareFunctie);
    }

    public void RemoveVerkiesbareFunctie(VerkiesbareFunctie verkiesbareFunctie)
    {
        _verkiesbareFuncties.Remove(verkiesbareFunctie);
    }

    public void RemoveVerkiesbareFuncties(List<VerkiesbareFunctie> verkiesbareFuncties)
    {
        verkiesbareFuncties.ForEach(RemoveVerkiesbareFunctie);
    }

    public void Publish(bool value)
    {
        Published = value && _verkiesbareFuncties.Count > 0;
    }
    
    #endregion
    
    #region Constructors
    public Ronde(string name, bool published)
    {
        Name = name;
        VerkiesbareFuncties = new List<VerkiesbareFunctie>();
        Published = published;
    }
    #endregion
}