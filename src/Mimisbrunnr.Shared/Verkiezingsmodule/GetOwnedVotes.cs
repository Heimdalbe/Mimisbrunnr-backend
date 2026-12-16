using Mimisbrunnr.Shared.Accounts.Dtos;
using Mimisbrunnr.Shared.Verkiezingsmodule.Dtos;

namespace Mimisbrunnr.Shared.Verkiezingsmodule;

public partial class VerkiezingsmoduleResponse
{
    public class GetOwnedVotes
    {
        public required IReadOnlyList<VoterDto.Detailed> Voters { get; set; }
        public required int Total { get; set; }
        public AccountDto.Detailed? VolmachtGegevenAan { get; set; }
    }
}