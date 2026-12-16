using Mimisbrunnr.Shared.Common.Dtos;

namespace Mimisbrunnr.Shared.Verkiezingsmodule.Dtos;

public static class KandidaatDto
{
    public class Simple
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
    }
    
    public class Detailed
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required int AantalStemmen { get; set; }
    }
}