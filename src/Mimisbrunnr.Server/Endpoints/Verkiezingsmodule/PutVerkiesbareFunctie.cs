using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class PutVerkiesbareFunctie(IVerkiezingsmoduleService verkiezingsmoduleService) : Endpoint<VerkiezingsmoduleRequest.PutVerkiesbareFunctie, Result<VerkiezingsmoduleResponse.PutVerkiesbareFunctie>>
{
    public override void Configure()
    {
        Put("/api/verkiezingen/rondes/functies/{id:int}");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.PutVerkiesbareFunctie>> ExecuteAsync(VerkiezingsmoduleRequest.PutVerkiesbareFunctie req, CancellationToken ct)
    {
        var id = Route<int>("id");
        return verkiezingsmoduleService.PutVerkiesbareFunctie(id, req, ct);
    }
}