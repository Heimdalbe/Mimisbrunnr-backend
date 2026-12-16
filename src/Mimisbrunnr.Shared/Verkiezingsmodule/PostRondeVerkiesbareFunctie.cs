namespace Mimisbrunnr.Shared.Verkiezingsmodule;

public partial class VerkiezingsmoduleResponse
{
    public class PostRondeVerkiesbareFunctie 
    {
        public required int Id { get; set; }
    }
}

public partial class VerkiezingsmoduleRequest
{
    public class PostRondeVerkiesbareFunctie 
    {
        public required string Name { get; set; }

        public class Validator : AbstractValidator<PostRondeVerkiesbareFunctie>
        {
            public Validator()
            {
                RuleFor(x => x.Name).NotNull().NotEmpty();
            }
        }
    }
}