using Mimisbrunnr.Shared.Verkiezingsmodule.Dtos;

namespace Mimisbrunnr.Shared.Verkiezingsmodule;

public partial class VerkiezingsmoduleResponse
{
    public class GetVerkiezingRondes
    {
        public required IReadOnlyList<RondeDto.Simple> Rondes { get; set; }
    }
}