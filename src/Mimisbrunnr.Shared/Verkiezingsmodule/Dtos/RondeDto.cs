using Mimisbrunnr.Shared.Common.Dtos;

namespace Mimisbrunnr.Shared.Verkiezingsmodule.Dtos;

public static class RondeDto
{
    public class Simple
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required bool Published { get; set; }
    }
    
    public class Detailed
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required IReadOnlyCollection<VerkiesbareFunctieDto.Detailed> VerkiesbareFuncties { get; set; }
        public required bool Published { get; set; }
    }
}