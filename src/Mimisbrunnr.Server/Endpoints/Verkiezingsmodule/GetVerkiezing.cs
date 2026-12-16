using Mimisbrunnr.Shared.Identity;
using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Verkiezingsmodule.Dtos;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class GetVerkiezing(IVerkiezingsmoduleService verkiezingsmoduleService) : EndpointWithoutRequest<Result<VerkiezingDto.Detailed>>
{
    public override void Configure()
    {
        Get("/api/verkiezingen/{id:int}");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingDto.Detailed>> ExecuteAsync(CancellationToken ct)
    {
        var id = Route<int>("id");
        return verkiezingsmoduleService.GetVerkiezing(id, ct);
    }
}