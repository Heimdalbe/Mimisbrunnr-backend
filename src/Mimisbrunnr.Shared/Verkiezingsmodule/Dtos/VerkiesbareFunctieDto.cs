using Mimisbrunnr.Shared.Common.Dtos;

namespace Mimisbrunnr.Shared.Verkiezingsmodule.Dtos;

public static class VerkiesbareFunctieDto
{
    public class Simple
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required bool Stembaar { get; set; }
    }
    
    public class Detailed
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required IReadOnlyCollection<KandidaatDto.Detailed> Kandidaten { get; set; }
        public required bool Stembaar { get; set; }
    }
}