namespace Mimisbrunnr.Shared.Verkiezingsmodule;

public partial class VerkiezingsmoduleResponse
{
    public class PutRonde
    {
        public required int Id { get; set; }
    }
}

public partial class VerkiezingsmoduleRequest
{
    public class PutRonde
    {
        public string? Name { get; set; }
        public bool? Published { get; set; }
        
        public class Validator : AbstractValidator<PutRonde>
        {
            public Validator()
            {
                RuleFor(x => x.Name).NotEmpty().When(x => x.Name is not null);
                RuleFor(x => x.Published);
            }
        }
    }
}