using Mimisbrunnr.Shared.Identity;
using Mimisbrunnr.Shared.Verkiezingsmodule;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class PostVerkiezing(IVerkiezingsmoduleService verkiezingsmoduleService) : Endpoint<VerkiezingsmoduleRequest.PostVerkiezing, Result<VerkiezingsmoduleResponse.PostVerkiezing>>
{
    public override void Configure()
    {
        Post("/api/verkiezingen");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.PostVerkiezing>> ExecuteAsync(VerkiezingsmoduleRequest.PostVerkiezing req, CancellationToken ct)
    {
        return verkiezingsmoduleService.PostVerkiezing(req, ct);
    }
}