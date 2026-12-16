namespace Mimisbrunnr.Shared.Verkiezingsmodule;

public partial class VerkiezingsmoduleResponse
{
    public class GetGestemd
    {
        public required IReadOnlyList<int> AccountIds { get; set; }
    }
}