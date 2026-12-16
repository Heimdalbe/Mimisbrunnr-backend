using Mimisbrunnr.Domain.Accounts;

namespace Mimisbrunnr.Shared.Verkiezingsmodule;

public partial class VerkiezingsmoduleResponse
{
    public class PostVerkiezingVoter
    {
        public required int Id { get; set; }
    }
}

public partial class VerkiezingsmoduleRequest
{
    public class PostVerkiezingVoter
    {
        public required int VoterId { get; set; }
        public int VolmachtId { get; set; }

        public class Validator : AbstractValidator<PostVerkiezingVoter>
        {
            public Validator()
            {
                RuleFor(x => x.VoterId).NotNull().NotEmpty();
                RuleFor(x => x.VolmachtId);
            }
        }
    }
}