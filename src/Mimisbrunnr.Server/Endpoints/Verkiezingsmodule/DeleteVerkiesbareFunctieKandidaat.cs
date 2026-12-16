using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class DeleteVerkiesbareFunctieKandidaat(IVerkiezingsmoduleService verkiezingsmoduleService) : EndpointWithoutRequest<Result<VerkiezingsmoduleResponse.DeleteVerkiesbareFunctieKandidaat>>
{
    public override void Configure()
    {
        Delete("/api/verkiezingen/rondes/functies/{functieId:int}/kandidaten/{kandidaatId:int}");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.DeleteVerkiesbareFunctieKandidaat>> ExecuteAsync(CancellationToken ct)
    {
        var functieId = Route<int>("functieId");
        var kandidaatId = Route<int>("kandidaatId");
        
        return verkiezingsmoduleService.DeleteVerkiesbareFunctieKandidaat(functieId, kandidaatId, ct);
    }
}