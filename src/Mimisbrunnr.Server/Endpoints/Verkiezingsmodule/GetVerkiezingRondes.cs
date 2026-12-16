using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class GetVerkiezingRondes(IVerkiezingsmoduleService verkiezingsmoduleService) : EndpointWithoutRequest<Result<VerkiezingsmoduleResponse.GetVerkiezingRondes>>
{
    public override void Configure()
    {
        Get("/api/verkiezingen/{id:int}/rondes");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.GetVerkiezingRondes>> ExecuteAsync(CancellationToken ct)
    {
        var id = Route<int>("id");
        return verkiezingsmoduleService.GetVerkiezingRondes(id, ct);
    }
}