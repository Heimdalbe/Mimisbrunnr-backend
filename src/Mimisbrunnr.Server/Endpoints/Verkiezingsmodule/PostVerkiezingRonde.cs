using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class PostVerkiezingRonde(IVerkiezingsmoduleService verkiezingsmoduleService) : Endpoint<VerkiezingsmoduleRequest.PostVerkiezingRonde, Result<VerkiezingsmoduleResponse.PostVerkiezingRonde>>
{
    public override void Configure()
    {
        Post("/api/verkiezingen/{id:int}/rondes");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.PostVerkiezingRonde>> ExecuteAsync(VerkiezingsmoduleRequest.PostVerkiezingRonde req, CancellationToken ct)
    {
        var id = Route<int>("id");
        return verkiezingsmoduleService.PostVerkiezingRonde(id, req, ct);
    }
}