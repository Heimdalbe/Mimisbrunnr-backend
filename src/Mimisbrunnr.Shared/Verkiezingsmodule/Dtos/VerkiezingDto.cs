using Mimisbrunnr.Shared.Common.Dtos;

namespace Mimisbrunnr.Shared.Verkiezingsmodule.Dtos;

public static class VerkiezingDto
{
    public class Simple
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required DateOnly Date { get; set; }
        public required bool Published { get; set; }
    }
    public class Detailed
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required DateOnly Date { get; set; }
        public required IReadOnlyCollection<RondeDto.Detailed> Rondes { get; set; }
        public required IReadOnlyCollection<VoterDto.Detailed> Voters { get; set; }
        public required bool Published { get; set; }
    }
}