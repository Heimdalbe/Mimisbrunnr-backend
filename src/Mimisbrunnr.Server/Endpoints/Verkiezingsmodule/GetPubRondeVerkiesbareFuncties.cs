using Mimisbrunnr.Shared.Common;
using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class GetPubRondeVerkiesbareFuncties(IVerkiezingsmoduleService verkiezingsmoduleService) : Endpoint<QueryRequest.SkipTake, Result<VerkiezingsmoduleResponse.GetRondeVerkiesbareFuncties>>
{
    public override void Configure()
    {
        Get("/api/verkiezingen/rondes/{id:int}/functies/pub");
        Roles(AppRoles.Feut, AppRoles.Schacht, AppRoles.Commilitones);
    }

    public override Task<Result<VerkiezingsmoduleResponse.GetRondeVerkiesbareFuncties>> ExecuteAsync(QueryRequest.SkipTake req, CancellationToken ct)
    {
        var id = Route<int>("id");
        return verkiezingsmoduleService.GetPubRondeVerkiesbareFuncties(id, ct);
    }
}