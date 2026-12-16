using Mimisbrunnr.Shared.Verkiezingsmodule.Dtos;

namespace Mimisbrunnr.Shared.Verkiezingsmodule;

public partial class VerkiezingsmoduleResponse
{
    public class GetRondeVerkiesbareFuncties
    {
        public required IReadOnlyList<VerkiesbareFunctieDto.Simple> VerkiesbareFuncties { get; set; }
    }
}