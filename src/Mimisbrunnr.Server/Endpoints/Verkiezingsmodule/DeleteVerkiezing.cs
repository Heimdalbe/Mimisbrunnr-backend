using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class DeleteVerkiezing(IVerkiezingsmoduleService verkiezingsmoduleService) : EndpointWithoutRequest<Result<VerkiezingsmoduleResponse.DeleteVerkiezing>>
{
    public override void Configure()
    {
        Delete("/api/verkiezingen/{id:int}");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.DeleteVerkiezing>> ExecuteAsync(CancellationToken ct)
    {
        int id = Route<int>("id");
        return verkiezingsmoduleService.DeleteVerkiezing(id, ct);
    }
}