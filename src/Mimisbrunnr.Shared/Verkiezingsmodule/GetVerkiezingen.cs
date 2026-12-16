using Mimisbrunnr.Shared.Verkiezingsmodule.Dtos;

namespace Mimisbrunnr.Shared.Verkiezingsmodule;

public partial class VerkiezingsmoduleResponse
{
    public class GetVerkiezingen
    {
        public required IReadOnlyList<VerkiezingDto.Simple> Verkiezingen { get; set; }
        public required int Total { get; set; }
    }
}