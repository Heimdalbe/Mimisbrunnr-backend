using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class GetVerkiesbareFunctieKandidaten(IVerkiezingsmoduleService verkiezingsmoduleService) : EndpointWithoutRequest<Result<VerkiezingsmoduleResponse.GetVerkiesbareFunctieKandidaten>>
{
    public override void Configure()
    {
        Get("/api/verkiezingen/rondes/functies/{id:int}/kandidaten");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.GetVerkiesbareFunctieKandidaten>> ExecuteAsync(CancellationToken ct)
    {
        var id = Route<int>("id");
        return verkiezingsmoduleService.GetVerkiesbareFunctieKandidaten(id, ct);
    }
}