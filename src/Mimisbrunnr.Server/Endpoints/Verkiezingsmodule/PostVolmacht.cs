using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class PostVolmacht(IVerkiezingsmoduleService verkiezingsmoduleService) : Endpoint<VerkiezingsmoduleRequest.PostVolmacht, Result<VerkiezingsmoduleResponse.PostVolmacht>>
{
    public override void Configure()
    {
        Post("/api/verkiezingen/{id:int}/volmacht");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.PostVolmacht>> ExecuteAsync(VerkiezingsmoduleRequest.PostVolmacht req, CancellationToken ct)
    {
        var id = Route<int>("id");
        return verkiezingsmoduleService.PostVolmacht(id, req, ct);
    }
}