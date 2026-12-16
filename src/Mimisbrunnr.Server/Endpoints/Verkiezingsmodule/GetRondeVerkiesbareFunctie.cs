using Mimisbrunnr.Shared.Identity;
using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Verkiezingsmodule.Dtos;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class GetRondeVerkiesbareFunctie(IVerkiezingsmoduleService verkiezingsmoduleService) : EndpointWithoutRequest<Result<VerkiesbareFunctieDto.Detailed>>
{
    public override void Configure()
    {
        Get("/api/verkiezingen/rondes/functies/{id:int}");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiesbareFunctieDto.Detailed>> ExecuteAsync(CancellationToken ct)
    {
        var id = Route<int>("id");
        return verkiezingsmoduleService.GetRondeVerkiesbareFunctie(id, ct);
    }
}