using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class GetVerkiezingen(IVerkiezingsmoduleService verkiezingsmoduleService) : EndpointWithoutRequest<Result<VerkiezingsmoduleResponse.GetVerkiezingen>>
{
    public override void Configure()
    {
        Get("/api/verkiezingen");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.GetVerkiezingen>> ExecuteAsync(CancellationToken ct)
    {
        return verkiezingsmoduleService.GetVerkiezingen(ct);
    }
}