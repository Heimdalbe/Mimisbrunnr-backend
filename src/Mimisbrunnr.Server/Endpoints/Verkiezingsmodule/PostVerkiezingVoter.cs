using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class PostVerkiezingVoter(IVerkiezingsmoduleService verkiezingsmoduleService) : Endpoint<VerkiezingsmoduleRequest.PostVerkiezingVoter, Result<VerkiezingsmoduleResponse.PostVerkiezingVoter>>
{
    public override void Configure()
    {
        Post("/api/verkiezingen/{id:int}/voters");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.PostVerkiezingVoter>> ExecuteAsync(VerkiezingsmoduleRequest.PostVerkiezingVoter req, CancellationToken ct)
    {
        var id = Route<int>("id");
        return verkiezingsmoduleService.PostVerkiezingVoter(id, req, ct);
    }
}