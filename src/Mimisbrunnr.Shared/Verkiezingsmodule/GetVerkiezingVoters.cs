using Mimisbrunnr.Shared.Verkiezingsmodule.Dtos;

namespace Mimisbrunnr.Shared.Verkiezingsmodule;

public partial class VerkiezingsmoduleResponse
{
    public class GetVerkiezingVoters
    {
        public required IReadOnlyList<VoterDto.Detailed> Voters { get; set; }
        public required int Total { get; set; }
    }
}