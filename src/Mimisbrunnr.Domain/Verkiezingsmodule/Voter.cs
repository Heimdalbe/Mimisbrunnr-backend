using Mimisbrunnr.Domain.Accounts;

namespace Mimisbrunnr.Domain.Verkiezingsmodule;

public class Voter : Entity
{
    #region Fields
    private Account _account;
    private Account? _volmacht;
    #endregion
    
    #region Properties
    public Account Account 
    {
        get { return _account; }
        set { _account = Guard.Against.Null(value); }
    }
    
    public Account? Volmacht
    {
        get { return _volmacht; }
        set { _volmacht = value; }
    }
    #endregion
    
    #region Constructors
    private Voter() { }
    public Voter(Account account, Account? volmacht)
    {
        Account = account;
        Volmacht = volmacht;
    }
    #endregion
}