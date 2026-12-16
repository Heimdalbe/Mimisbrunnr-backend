using Mimisbrunnr.Shared.Identity;
using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Verkiezingsmodule.Dtos;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class GetVerkiezingRonde(IVerkiezingsmoduleService verkiezingsmoduleService) : EndpointWithoutRequest<Result<RondeDto.Detailed>>
{
    public override void Configure()
    {
        Get("/api/verkiezingen/rondes/{id:int}");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<RondeDto.Detailed>> ExecuteAsync(CancellationToken ct)
    {
        var id = Route<int>("id");
        return verkiezingsmoduleService.GetVerkiezingRonde(id, ct);
    }
}