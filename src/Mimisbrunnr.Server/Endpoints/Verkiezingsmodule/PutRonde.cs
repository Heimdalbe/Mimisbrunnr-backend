using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class PutRonde(IVerkiezingsmoduleService verkiezingsmoduleService) : Endpoint<VerkiezingsmoduleRequest.PutRonde, Result<VerkiezingsmoduleResponse.PutRonde>>
{
    public override void Configure()
    {
        Put("/api/verkiezingen/rondes/{id:int}");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.PutRonde>> ExecuteAsync(VerkiezingsmoduleRequest.PutRonde req, CancellationToken ct)
    {
        var id = Route<int>("id");
        return verkiezingsmoduleService.PutRonde(id, req, ct);
    }
}