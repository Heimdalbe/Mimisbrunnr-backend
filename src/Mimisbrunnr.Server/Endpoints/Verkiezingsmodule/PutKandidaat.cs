using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class PutKandidaat(IVerkiezingsmoduleService verkiezingsmoduleService) : Endpoint<VerkiezingsmoduleRequest.PutKandidaat, Result<VerkiezingsmoduleResponse.PutKandidaat>>
{
    public override void Configure()
    {
        Put("/api/verkiezingen/rondes/functies/kandidaten/{id:int}");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.PutKandidaat>> ExecuteAsync(VerkiezingsmoduleRequest.PutKandidaat req, CancellationToken ct)
    {
        var id = Route<int>("id");
        return verkiezingsmoduleService.PutKandidaat(id, req, ct);
    }
}