using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class PutVerkiezing(IVerkiezingsmoduleService verkiezingsmoduleService) : Endpoint<VerkiezingsmoduleRequest.PutVerkiezing, Result<VerkiezingsmoduleResponse.PutVerkiezing>>
{
    public override void Configure()
    {
        Put("/api/verkiezingen/{id:int}");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.PutVerkiezing>> ExecuteAsync(VerkiezingsmoduleRequest.PutVerkiezing req, CancellationToken ct)
    {
        var id = Route<int>("id");
        return verkiezingsmoduleService.PutVerkiezing(id, req, ct);
    }
}