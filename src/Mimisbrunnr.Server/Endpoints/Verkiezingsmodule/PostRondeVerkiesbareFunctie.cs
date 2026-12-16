using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class PostRondeVerkiesbareFunctie(IVerkiezingsmoduleService verkiezingsmoduleService) : Endpoint<VerkiezingsmoduleRequest.PostRondeVerkiesbareFunctie, Result<VerkiezingsmoduleResponse.PostRondeVerkiesbareFunctie>>
{
    public override void Configure()
    {
        Post("/api/verkiezingen/rondes/{id:int}/functies");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.PostRondeVerkiesbareFunctie>> ExecuteAsync(VerkiezingsmoduleRequest.PostRondeVerkiesbareFunctie req, CancellationToken ct)
    {
        var id = Route<int>("id");
        return verkiezingsmoduleService.PostRondeVerkiesbareFunctie(id, req, ct);
    }
}