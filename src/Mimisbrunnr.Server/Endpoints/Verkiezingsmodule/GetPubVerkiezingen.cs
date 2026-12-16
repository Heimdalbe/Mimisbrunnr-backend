using Mimisbrunnr.Shared.Common;
using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class GetPubVerkiezingen(IVerkiezingsmoduleService verkiezingsmoduleService) : Endpoint<QueryRequest.SkipTake, Result<VerkiezingsmoduleResponse.GetVerkiezingen>>
{
    public override void Configure()
    {
        Get("/api/verkiezingen/pub");
        Roles(AppRoles.Feut, AppRoles.Schacht, AppRoles.Commilitones);
    }

    public override Task<Result<VerkiezingsmoduleResponse.GetVerkiezingen>> ExecuteAsync(QueryRequest.SkipTake req, CancellationToken ct)
    {
        return verkiezingsmoduleService.GetPubVerkiezingen(req, ct);
    }
}