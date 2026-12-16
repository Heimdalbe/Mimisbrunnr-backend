using Destructurama.Attributed;
using Mimisbrunnr.Domain.Accounts;

namespace Mimisbrunnr.Shared.Verkiezingsmodule;

public partial class VerkiezingsmoduleResponse
{
    public class PostKandidaatStem
    {
        public required int Id { get; set; }
    }
}

public partial class VerkiezingsmoduleRequest
{
    public class PostKandidaatStem
    {
        [LogMasked] public required int VoterId { get; set; }
        [LogMasked] public required int KandidaatId { get; set; }

        public class Validator : AbstractValidator<PostKandidaatStem>
        {
            public Validator()
            {
                RuleFor(x => x.VoterId).NotEmpty();
                RuleFor(x => x.KandidaatId).NotEmpty();
            }
        }
    }
}