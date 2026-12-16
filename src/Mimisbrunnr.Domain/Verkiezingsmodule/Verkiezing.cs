namespace Mimisbrunnr.Domain.Verkiezingsmodule;

public class Verkiezing : Entity
{
    #region Fields
    private string _name;
    private DateOnly _date;
    private ICollection<Ronde> _rondes;
    private ICollection<Voter> _voters;
    private bool _published;
    #endregion
    
    #region Properties
    public string Name
    {
        get { return _name; }
        set { _name = Guard.Against.NullOrEmpty(value); }
    }
    
    public DateOnly Date
    {
        get { return _date; }
        set { _date = Guard.Against.NullOrInvalidInput(value, nameof(Date), date => date.Year >= 2018); }
    }
    
    public ICollection<Ronde> Rondes
    {
        get { return _rondes; }
        set { _rondes = Guard.Against.Null(value); }
    }

    public ICollection<Voter> Voters
    {
        get { return _voters; }
        set { _voters = Guard.Against.Null(value); }
    }

    public bool Published
    {
        get { return _published; }
        private set { _published = value; }
    }
    #endregion
    
    #region Methods
    
    public void AddRonde(Ronde ronde)
    {
        if(!Rondes.Contains(ronde))
            _rondes.Add(ronde);
    }

    public void RemoveRonde(Ronde ronde)
    {
        _rondes.Remove(ronde);
    }

    public void RemoveRondes(List<Ronde> rondes)
    {
        rondes.ForEach(RemoveRonde);
    }
    
    public void AddVoter(Voter voter)
    {
        if(!Voters.Contains(voter))
            _voters.Add(voter);
    }
    
    public void AddVoters(List<Voter> voters)
    {
        voters.ForEach(AddVoter);
    }

    public void RemoveVoter(Voter voter)
    {
        _voters.Remove(voter);
    }

    public void RemoveVoters(List<Voter> voters)
    {
        voters.ForEach(RemoveVoter);
    }

    public void Publish(bool value)
    {
        Published = value && _rondes.Count > 0;
    }
    
    #endregion
    
    #region Constructors
    public Verkiezing(string name, DateOnly date, bool published)
    {
        Name = name;
        Date =  date;
        Rondes = new List<Ronde>();
        Voters = new List<Voter>();
        Published = published;
    }
    #endregion
}