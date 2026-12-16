namespace Mimisbrunnr.Shared.Verkiezingsmodule;

public partial class VerkiezingsmoduleResponse
{
    public class PostVerkiezingRonde
    {
        public required int Id { get; set; }
    }
}

public partial class VerkiezingsmoduleRequest
{
    public class PostVerkiezingRonde
    {
        public required string Name { get; set; }

        public class Validator : AbstractValidator<PostVerkiezingRonde>
        {
            public Validator()
            {
                RuleFor(x => x.Name).NotNull().NotEmpty();
            }
        }
    }
}