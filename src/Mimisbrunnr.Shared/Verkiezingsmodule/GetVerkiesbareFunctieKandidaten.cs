using Mimisbrunnr.Shared.Verkiezingsmodule.Dtos;

namespace Mimisbrunnr.Shared.Verkiezingsmodule;

public partial class VerkiezingsmoduleResponse
{
    public class GetVerkiesbareFunctieKandidaten
    {
        public required IReadOnlyList<KandidaatDto.Simple> Kandidaten { get; set; }
    }
}