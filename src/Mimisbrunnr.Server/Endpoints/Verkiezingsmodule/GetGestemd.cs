using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class GetGestemd(IVerkiezingsmoduleService verkiezingsmoduleService) : EndpointWithoutRequest<Result<VerkiezingsmoduleResponse.GetGestemd>>
{
    public override void Configure()
    {
        Get("/api/verkiezingen/rondes/functies/{id:int}/gestemd");
        Roles(AppRoles.Feut, AppRoles.Schacht, AppRoles.Commilitones, AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.GetGestemd>> ExecuteAsync(CancellationToken ct)
    {
        return verkiezingsmoduleService.GetGestemd(Route<int>("id"), ct);
    }
}