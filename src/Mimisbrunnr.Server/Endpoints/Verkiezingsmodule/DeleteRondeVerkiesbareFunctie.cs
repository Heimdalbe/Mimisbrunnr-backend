using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class DeleteRondeVerkiesbareFunctie(IVerkiezingsmoduleService verkiezingsmoduleService) : EndpointWithoutRequest<Result<VerkiezingsmoduleResponse.DeleteRondeVerkiesbareFunctie>>
{
    public override void Configure()
    {
        Delete("/api/verkiezingen/rondes/{rondeId:int}/functies/{functieId:int}");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.DeleteRondeVerkiesbareFunctie>> ExecuteAsync(CancellationToken ct)
    {
        var rondeId = Route<int>("rondeId");
        var functieId = Route<int>("functieId");
        
        return verkiezingsmoduleService.DeleteRondeVerkiesbareFunctie(rondeId, functieId, ct);
    }
}