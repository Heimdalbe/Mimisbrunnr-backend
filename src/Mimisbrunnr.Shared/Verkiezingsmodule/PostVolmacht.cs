namespace Mimisbrunnr.Shared.Verkiezingsmodule;

public partial class VerkiezingsmoduleResponse
{
    public class PostVolmacht
    {
        public required int Id { get; set; }
    }
}

public partial class VerkiezingsmoduleRequest
{
    public class PostVolmacht
    {
        public required int VoterId { get; set; }
        public int VolmachtId { get; set; }

        public class Validator : AbstractValidator<PostVolmacht>
        {
            public Validator()
            {
                RuleFor(x => x.VoterId).NotNull().NotEmpty();
                RuleFor(x => x.VolmachtId);
            }
        }
    }
}