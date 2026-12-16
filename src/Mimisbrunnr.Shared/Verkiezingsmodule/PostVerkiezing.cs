namespace Mimisbrunnr.Shared.Verkiezingsmodule;

public partial class VerkiezingsmoduleResponse
{
    public class PostVerkiezing
    {
        public required int Id { get; set; }
    }
}

public partial class VerkiezingsmoduleRequest
{
    public class PostVerkiezing
    {
        public required string Name { get; set; }
        public required DateOnly Date { get; set; }
        
        public class Validator : AbstractValidator<PostVerkiezing>
        {
            public Validator()
            {
                RuleFor(x => x.Name).NotNull().NotEmpty();
                RuleFor(x => x.Date).NotNull();
                RuleFor(x => x.Date.Year).GreaterThanOrEqualTo(2018);
            }
        }
    }
}