namespace Mimisbrunnr.Shared.Verkiezingsmodule;

public partial class VerkiezingsmoduleResponse
{
    public class PostVerkiesbareFunctieKandidaat
    {
        public required int Id { get; set; }
    }
}

public partial class VerkiezingsmoduleRequest
{
    public class PostVerkiesbareFunctieKandidaat
    {
        public required string Name { get; set; }

        public class Validator : AbstractValidator<PostVerkiesbareFunctieKandidaat>
        {
            public Validator()
            {
                RuleFor(x => x.Name).NotNull().NotEmpty();
            }
        }
    }
}