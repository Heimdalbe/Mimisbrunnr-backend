using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class GetRondeVerkiesbareFuncties(IVerkiezingsmoduleService verkiezingsmoduleService) : EndpointWithoutRequest<Result<VerkiezingsmoduleResponse.GetRondeVerkiesbareFuncties>>
{
    public override void Configure()
    {
        Get("/api/verkiezingen/rondes/{id:int}/functies");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.GetRondeVerkiesbareFuncties>> ExecuteAsync(CancellationToken ct)
    {
        var id = Route<int>("id");
        return verkiezingsmoduleService.GetRondeVerkiesbareFuncties(id, ct);
    }
}