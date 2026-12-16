using Mimisbrunnr.Shared.Identity;
using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Verkiezingsmodule.Dtos;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class GetVerkiesbareFunctieKandidaat(IVerkiezingsmoduleService verkiezingsmoduleService) : EndpointWithoutRequest<Result<KandidaatDto.Detailed>>
{
    public override void Configure()
    {
        Get("/api/verkiezingen/rondes/functies/kandidaten/{id:int}");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<KandidaatDto.Detailed>> ExecuteAsync(CancellationToken ct)
    {
        var id = Route<int>("id");
        return verkiezingsmoduleService.GetVerkiesbareFunctieKandidaat(id, ct);
    }
}