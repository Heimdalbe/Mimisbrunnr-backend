namespace Mimisbrunnr.Shared.Verkiezingsmodule;

public partial class VerkiezingsmoduleResponse
{
    public class PutVerkiezing
    {
        public required int Id { get; set; }
    }
}

public partial class VerkiezingsmoduleRequest
{
    public class PutVerkiezing
    {
        public string? Name { get; set; }
        public DateOnly? Date { get; set; }
        public bool? Published { get; set; }
        
        public class Validator : AbstractValidator<PutVerkiezing>
        {
            public Validator()
            {
                RuleFor(x => x.Name).NotEmpty().When(x => x.Name is not null);
                RuleFor(x => x.Date!.Value.Year).GreaterThanOrEqualTo(2018).When(x => x.Date is not null);
                RuleFor(x => x.Published);
            }
        }
    }
}