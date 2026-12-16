namespace Mimisbrunnr.Shared.Verkiezingsmodule;

public partial class VerkiezingsmoduleResponse
{
    public class PutKandidaat
    {
        public required int Id { get; set; }
    }
}

public partial class VerkiezingsmoduleRequest
{
    public class PutKandidaat 
    {
        public string? Name { get; set; }
        
        public class Validator : AbstractValidator<PutKandidaat>
        {
            public Validator()
            {
                RuleFor(x => x.Name).NotEmpty().When(x => x.Name is not null);
            }
        }
    }
}