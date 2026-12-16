using Mimisbrunnr.Shared.Accounts.Dtos;
using Mimisbrunnr.Shared.Common.Dtos;

namespace Mimisbrunnr.Shared.Verkiezingsmodule.Dtos;

public static class VoterDto
{
    public class Detailed
    {
        public required int Id { get; set; }
        public required AccountDto.Detailed Account { get; set; }
        public required AccountDto.Detailed? Volmacht { get; set; }
    }
}