namespace Mimisbrunnr.Shared.Verkiezingsmodule;

public partial class VerkiezingsmoduleResponse
{
    public class PutVerkiesbareFunctie 
    {
        public required int Id { get; set; }
    }
}

public partial class VerkiezingsmoduleRequest
{
    public class PutVerkiesbareFunctie
    {
        public string? Name { get; set; }
        public bool? Stembaar { get; set; }
        
        public class Validator : AbstractValidator<PutVerkiesbareFunctie>
        {
            public Validator()
            {
                RuleFor(x => x.Name).NotEmpty().When(x => x.Name is not null);
                RuleFor(x => x.Stembaar);
            }
        }
    }
}