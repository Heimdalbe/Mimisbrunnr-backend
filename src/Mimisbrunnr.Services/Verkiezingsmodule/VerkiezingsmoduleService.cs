using Microsoft.EntityFrameworkCore;
using Mimisbrunnr.Domain.Verkiezingsmodule;
using Mimisbrunnr.Persistence;
using Mimisbrunnr.Services.Identity;
using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Verkiezingsmodule.Dtos;
using Mimisbrunnr.Shared.Common;
using Mimisbrunnr.Shared.Identity;
using static Mimisbrunnr.Services.Mappers.Mappers;

namespace Mimisbrunnr.Services.Verkiezingsmodule;

public class VerkiezingsmoduleService(ApplicationDbContext dbContext, ISessionContextProvider sessionContextProvider) : IVerkiezingsmoduleService
{
    private static readonly SemaphoreSlim StemLock = new(1, 1);
    
    #region Get

    public async Task<Result<VerkiezingsmoduleResponse.GetVerkiezingen>> GetPubVerkiezingen(QueryRequest.SkipTake req, CancellationToken ct)
    {
        var query = dbContext.Verkiezingen
            .AsNoTracking()
            .Where(v => v.Published);

        var total = await query.CountAsync(ct);

        var verkiezingen = await query
            .OrderByDescending(v => v.Date)
            .ThenByDescending(v => v.Id)
            .Skip(req.Skip)
            .Take(req.Take)
            .AsSplitQuery()
            .ToListAsync(ct);
        
        var dtos = verkiezingen.Select(VerkiezingToSimpleDto).ToList().AsReadOnly();
        
        return Result.Success(new VerkiezingsmoduleResponse.GetVerkiezingen{ Verkiezingen = dtos, Total = total});
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.GetVerkiezingen>> GetVerkiezingen(CancellationToken ct)
    {
        var verkiezingen = await dbContext.Verkiezingen
            .AsNoTracking()
            .OrderByDescending(v => v.Date)
            .ThenByDescending(v => v.Id)
            .AsSplitQuery()
            .ToListAsync(ct);
        
        var dtos = verkiezingen.Select(VerkiezingToSimpleDto).ToList().AsReadOnly();
        
        return Result.Success(new VerkiezingsmoduleResponse.GetVerkiezingen{ Verkiezingen = dtos,  Total = verkiezingen.Count });
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.GetVerkiezingVoters>> GetVerkiezingVoters(int verkiezingId, CancellationToken ct)
    {
        var voters = await dbContext.Verkiezingen
            .AsNoTracking()
            .Where(v => v.Id == verkiezingId)
            .SelectMany(v => v.Voters)
            .Include(v => v.Account)
            .Include(v => v.Volmacht)
            .ToListAsync(ct);
        
        var dtos = voters.Select(VoterToDetailedDto).ToList().AsReadOnly();
        
        return Result.Success(new VerkiezingsmoduleResponse.GetVerkiezingVoters{ Voters = dtos,  Total = voters.Count });
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.GetVerkiezingRondes>> GetPubVerkiezingRondes(int verkiezingId, CancellationToken ct)
    {
        var rondes = await dbContext.Verkiezingen
            .AsNoTracking()
            .Where(v => v.Id == verkiezingId && v.Published)
            .SelectMany(v => v.Rondes)
            .Where(r => r.Published)
            .OrderByDescending(r => r.Id)
            .ToListAsync(ct);
        
        var dtos = rondes.Select(RondeToSimpleDto).ToList().AsReadOnly();
        
        return Result.Success(new VerkiezingsmoduleResponse.GetVerkiezingRondes{ Rondes = dtos});
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.GetVerkiezingRondes>> GetVerkiezingRondes(int verkiezingId, CancellationToken ct)
    {
        var rondes = await dbContext.Verkiezingen
            .AsNoTracking()
            .Where(v => v.Id == verkiezingId)
            .SelectMany(v => v.Rondes)
            .OrderByDescending(r => r.Id)
            .ToListAsync(ct);
        
        var dtos = rondes.Select(RondeToSimpleDto).ToList().AsReadOnly();
        
        return Result.Success(new VerkiezingsmoduleResponse.GetVerkiezingRondes{ Rondes = dtos});
    }
    
    public async Task<Result<VerkiezingDto.Detailed>> GetVerkiezing(int id, CancellationToken ct)
    {
        var verkiezing = await dbContext.Verkiezingen
            .AsNoTracking()
            .Include(v => v.Rondes)
            .Include(v => v.Voters)
            .FirstOrDefaultAsync(v => v.Id == id, ct);
        
        if (verkiezing is null)
            return Result.NotFound($"Verkiezing with id {id} not found");
        
        return Result.Success(VerkiezingToDetailedDto(verkiezing));
    }
    
    public async Task<Result<RondeDto.Detailed>> GetVerkiezingRonde(int rondeId, CancellationToken ct)
    {
        var ronde = await dbContext.Rondes.Include(r => r.VerkiesbareFuncties)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == rondeId, ct);
        
        if (ronde is null)
            return Result.NotFound($"Ronde with id {rondeId} not found");
        
        return Result.Success(RondeToDetailedDto(ronde));
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.GetRondeVerkiesbareFuncties>> GetPubRondeVerkiesbareFuncties(int rondeId, CancellationToken ct)
    {
        var verkiesbareFuncties = await dbContext.Rondes
            .AsNoTracking()
            .Where(r => r.Id == rondeId && r.Published)
            .SelectMany(v => v.VerkiesbareFuncties)
            .OrderByDescending(r => r.Id)
            .ToListAsync(ct);
        
        var dtos = verkiesbareFuncties.Select(VerkiesbareFunctieToSimpleDto).ToList().AsReadOnly();
        
        return Result.Success(new VerkiezingsmoduleResponse.GetRondeVerkiesbareFuncties{ VerkiesbareFuncties = dtos});
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.GetRondeVerkiesbareFuncties>> GetRondeVerkiesbareFuncties(int rondeId, CancellationToken ct)
    {
        var verkiesbareFuncties = await dbContext.Rondes
            .AsNoTracking()
            .Where(r => r.Id == rondeId)
            .SelectMany(v => v.VerkiesbareFuncties)
            .OrderByDescending(r => r.Id)
            .ToListAsync(ct);   
        
        var dtos = verkiesbareFuncties.Select(VerkiesbareFunctieToSimpleDto).ToList().AsReadOnly();
        
        return Result.Success(new VerkiezingsmoduleResponse.GetRondeVerkiesbareFuncties{ VerkiesbareFuncties = dtos});
    }
    
    public async Task<Result<VerkiesbareFunctieDto.Detailed>> GetRondeVerkiesbareFunctie(int verkiesbareFunctieId, CancellationToken ct)
    {
        var verkiesbareFunctie = await dbContext.VerkiesbareFuncties
            .AsNoTracking()
            .Include(v => v.Kandidaten)
            .FirstOrDefaultAsync(v => v.Id == verkiesbareFunctieId, ct);
        
        if (verkiesbareFunctie is null)
            return Result.NotFound($"Verkiesbare functie with id {verkiesbareFunctieId} not found");
        
        return Result.Success(VerkiesbareFunctieToDetailedDto(verkiesbareFunctie));
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.GetVerkiesbareFunctieKandidaten>> GetPubVerkiesbareFunctieKandidaten(int rondeId, int verkiesbareFunctieId, CancellationToken ct)
    {
        var kandidaten = await dbContext.Rondes
            .AsNoTracking()
            .Where(r => r.Id == rondeId && r.Published)
            .SelectMany(v => v.VerkiesbareFuncties)
            .Where(v => v.Id == verkiesbareFunctieId)
            .SelectMany(v => v.Kandidaten)
            .OrderByDescending(r => r.Id)
            .ToListAsync(ct);
        
        var dtos = kandidaten.Select(KandidaatToSimpleDto).ToList().AsReadOnly();
        
        return Result.Success(new VerkiezingsmoduleResponse.GetVerkiesbareFunctieKandidaten{ Kandidaten = dtos});
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.GetVerkiesbareFunctieKandidaten>> GetVerkiesbareFunctieKandidaten(int verkiesbareFunctieId, CancellationToken ct)
    {
        var kandidaten = await dbContext.VerkiesbareFuncties
            .AsNoTracking()
            .Where(v => v.Id == verkiesbareFunctieId)
            .SelectMany(v => v.Kandidaten)
            .OrderByDescending(r => r.Id)
            .ToListAsync(ct);
        
        var dtos = kandidaten.Select(KandidaatToSimpleDto).ToList().AsReadOnly();
        
        return Result.Success(new VerkiezingsmoduleResponse.GetVerkiesbareFunctieKandidaten{ Kandidaten = dtos});
    }
    
    public async Task<Result<KandidaatDto.Detailed>> GetVerkiesbareFunctieKandidaat(int kandidaatId, CancellationToken ct)
    {
        var kandidaat = await dbContext.Kandidaten
            .AsNoTracking()
            .FirstOrDefaultAsync(k => k.Id == kandidaatId, ct);
        
        if (kandidaat is null)
            return Result.NotFound($"Kandidaat with id {kandidaatId} not found");
        
        return Result.Success(KandidaatToDetailedDto(kandidaat));
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.GetOwnedVotes>> GetOwnedVotes(int verkiezingId, CancellationToken ct)
    {
        var principal = sessionContextProvider.User;

        if (principal is null)
            return Result.Unauthorized("You are not logged in.");

        var userId = principal.GetUserId();

        var account = await dbContext.Accounts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.UserId == userId, ct);

        if (account is null)
            return Result.NotFound("Account not found");
        
        var rijen = await dbContext.Verkiezingen
            .Where(v => v.Id == verkiezingId)
            .SelectMany(v => v.Voters)
            .AsNoTracking()
            .Where(v => v.Account.Id == account.Id ||
                        v.Volmacht!.Id == account.Id)
            .Include(v => v.Account)
            .Include(v => v.Volmacht)
            .ToListAsync(ct);

        var gegeven = rijen.FirstOrDefault(v => v.Account.Id == account.Id && v.Volmacht is not null);
        var dtos = rijen.Where(v => v != gegeven).Select(VoterToDetailedDto).ToList().AsReadOnly();

        return Result.Success(new VerkiezingsmoduleResponse.GetOwnedVotes
        {
            Voters = dtos,
            Total = dtos.Count,
            VolmachtGegevenAan = gegeven is null ? null : AccountToDetailedDto(gegeven.Volmacht!)
        });
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.GetGestemd>> GetGestemd(int verkiesbareFunctieId, CancellationToken ct)
    {
        var accountIds = await dbContext.VerkiesbareFuncties
            .AsNoTracking()
            .Where(f => f.Id == verkiesbareFunctieId)
            .SelectMany(f => f.Gestemd)
            .Select(v => v.Account.Id)
            .ToListAsync(ct);

        return Result.Success(new VerkiezingsmoduleResponse.GetGestemd { AccountIds = accountIds });
    }
    
    #endregion
    
    #region Post
    
    public async Task<Result<VerkiezingsmoduleResponse.PostVerkiezing>> PostVerkiezing(VerkiezingsmoduleRequest.PostVerkiezing req, CancellationToken ct)
    {
        Verkiezing verkiezing = new Verkiezing(req.Name, req.Date, false);
        
        dbContext.Verkiezingen.Add(verkiezing);
        await dbContext.SaveChangesAsync(ct);
        
        return Result.Success(new VerkiezingsmoduleResponse.PostVerkiezing{Id = verkiezing.Id});
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.PostVerkiezingRonde>> PostVerkiezingRonde(int verkiezingId, VerkiezingsmoduleRequest.PostVerkiezingRonde req, CancellationToken ct)
    {
        var verkiezing = await dbContext.Verkiezingen.Include(v => v.Rondes).FirstOrDefaultAsync(v => v.Id == verkiezingId, ct);
        
        if (verkiezing is null)
            return Result.NotFound($"Verkiezing with id {verkiezingId} not found");
        
        var ronde = new Ronde(req.Name, false);
        verkiezing.AddRonde(ronde);
        
        await dbContext.SaveChangesAsync(ct);
        
        return Result.Success(new VerkiezingsmoduleResponse.PostVerkiezingRonde{Id = verkiezing.Id});
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.PostRondeVerkiesbareFunctie>> PostRondeVerkiesbareFunctie(int rondeId, VerkiezingsmoduleRequest.PostRondeVerkiesbareFunctie req, CancellationToken ct)
    {
        var ronde = await dbContext.Rondes.Include(r => r.VerkiesbareFuncties).FirstOrDefaultAsync(r => r.Id == rondeId, ct);
        
        if (ronde is null)
            return Result.NotFound($"Ronde with id {rondeId} not found");
        
        var verkiesbareFunctie = new VerkiesbareFunctie(req.Name, false);
        ronde.AddVerkiesbareFunctie(verkiesbareFunctie);
        
        await dbContext.SaveChangesAsync(ct);
        
        return Result.Success(new VerkiezingsmoduleResponse.PostRondeVerkiesbareFunctie{Id = ronde.Id});
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.PostVerkiesbareFunctieKandidaat>> PostVerkiesbareFunctieKandidaat(int verkiesbareFunctieId, VerkiezingsmoduleRequest.PostVerkiesbareFunctieKandidaat req, CancellationToken ct)
    {
        var verkiesbareFunctie = await dbContext.VerkiesbareFuncties.Include(v => v.Kandidaten).FirstOrDefaultAsync(v => v.Id == verkiesbareFunctieId, ct);
        
        if (verkiesbareFunctie is null)
            return Result.NotFound($"Verkiesbare functie with id {verkiesbareFunctieId} not found");
        
        var kandidaat = new Kandidaat(req.Name);
        verkiesbareFunctie.AddKandidaat(kandidaat);
        
        await dbContext.SaveChangesAsync(ct);
        
        return Result.Success(new VerkiezingsmoduleResponse.PostVerkiesbareFunctieKandidaat{Id = verkiesbareFunctie.Id});
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.PostKandidaatStem>> PostKandidaatStem(int verkiezingId, int verkiesbareFunctieId, VerkiezingsmoduleRequest.PostKandidaatStem req, CancellationToken ct)
{
    var principal = sessionContextProvider.User;
    if (principal is null)
        return Result.Unauthorized("You are not logged in.");

    var account = await dbContext.Accounts.FirstOrDefaultAsync(a => a.UserId == principal.GetUserId(), ct);
    if (account is null)
        return Result.NotFound("Account not found");

    var functie = await dbContext.Verkiezingen.Where(v => v.Id == verkiezingId)
        .SelectMany(v => v.Rondes).SelectMany(r => r.VerkiesbareFuncties)
        .FirstOrDefaultAsync(f => f.Id == verkiesbareFunctieId, ct);
    if (functie is null)
        return Result.NotFound("Verkiesbare functie not found");
    if (!functie.Stembaar)
        return Result.Unauthorized("This vote is not open.");

    var rij = await dbContext.Verkiezingen.Where(v => v.Id == verkiezingId)
        .SelectMany(v => v.Voters)
        .Include(v => v.Account).Include(v => v.Volmacht)
        .FirstOrDefaultAsync(v => v.Account.Id == req.VoterId, ct);
    if (rij is null || (rij.Volmacht ?? rij.Account).Id != account.Id)
        return Result.Unauthorized("You are not allowed to cast this vote.");

    await StemLock.WaitAsync(ct);
    try
    {
        if (await dbContext.VerkiesbareFuncties.Where(f => f.Id == verkiesbareFunctieId)
                .SelectMany(f => f.Gestemd).AnyAsync(s => s.Account.Id == req.VoterId, ct))
            return Result.Unauthorized("This vote has already been used.");

        var kandidaat = await dbContext.VerkiesbareFuncties.Where(f => f.Id == verkiesbareFunctieId)
            .SelectMany(f => f.Kandidaten).FirstOrDefaultAsync(k => k.Id == req.KandidaatId, ct);
        if (kandidaat is null)
            return Result.NotFound("Kandidaat not found");

        kandidaat.AddStem();
        functie.Gestemd.Add(new Voter(rij.Account, rij.Volmacht));
        await dbContext.SaveChangesAsync(ct);
    }
    finally { StemLock.Release(); }

    return Result.Success(new VerkiezingsmoduleResponse.PostKandidaatStem { Id = req.KandidaatId });
}
    
    public async Task<Result<VerkiezingsmoduleResponse.PostVerkiezingVoter>> PostVerkiezingVoter(int verkiezingId, VerkiezingsmoduleRequest.PostVerkiezingVoter req, CancellationToken ct)
    {
        var onList = await dbContext.Verkiezingen
            .Where(v => v.Id == verkiezingId)
            .SelectMany(v => v.Voters)
            .AnyAsync(v => v.Account.Id == req.VoterId, ct);

        if (onList)
        {
            return Result.Unauthorized($"This person is already on the voting list.");
        }
        
        var verkiezing = await dbContext.Verkiezingen.Include(v => v.Voters).FirstOrDefaultAsync(v => v.Id == verkiezingId, ct);
        
        var account = await dbContext.Accounts.FirstOrDefaultAsync(a => a.Id == req.VoterId, ct);
        var volmacht = await dbContext.Accounts.FirstOrDefaultAsync(a => a.Id == req.VolmachtId, ct);
        
        var voter = new Voter(account, volmacht);
        verkiezing.AddVoter(voter);
        
        await dbContext.SaveChangesAsync(ct);
        
        return Result.Success(new VerkiezingsmoduleResponse.PostVerkiezingVoter{Id = verkiezing.Id});
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.PostVolmacht>> PostVolmacht(int verkiezingId, VerkiezingsmoduleRequest.PostVolmacht req, CancellationToken ct)
    {
        var onList = await dbContext.Verkiezingen
            .Where(v => v.Id == verkiezingId)
            .SelectMany(v => v.Voters)
            .AnyAsync(v => v.Account.Id == req.VoterId, ct);

        if (onList)
        {
            return Result.Unauthorized($"This person is already on the voting list.");
        }

        if (req.VoterId == req.VolmachtId)
        {
            return Result.Unauthorized($"A volmacht cannot be given to themselves.");
        }
        
        var verkiezing = await dbContext.Verkiezingen.Include(v => v.Voters).FirstOrDefaultAsync(v => v.Id == verkiezingId, ct);
        
        var account = await dbContext.Accounts.FirstOrDefaultAsync(a => a.Id == req.VoterId, ct);
        var volmacht = await dbContext.Accounts.FirstOrDefaultAsync(a => a.Id == req.VolmachtId, ct);
        
        var voter = new Voter(account, volmacht);
        verkiezing.AddVoter(voter);
        
        await dbContext.SaveChangesAsync(ct);
        
        return Result.Success(new VerkiezingsmoduleResponse.PostVolmacht{Id = verkiezing.Id});
    }
    
    #endregion
    
    #region Put

    public async Task<Result<VerkiezingsmoduleResponse.PutVerkiezing>> PutVerkiezing(int id, VerkiezingsmoduleRequest.PutVerkiezing req, CancellationToken ct)
    {
        var verkiezing = await dbContext.Verkiezingen
            .Include(v => v.Rondes)
            .Include(v => v.Voters)
            .FirstOrDefaultAsync(v => v.Id == id, ct);
        
        if (verkiezing is null)
            return Result.NotFound($"Verkiezing with id {id} not found");
        
        if(req.Name is not null)
            verkiezing.Name = req.Name;
        
        if (req.Date is not null)
            verkiezing.Date = req.Date.Value;
        
        if (req.Published is not null)
            verkiezing.Publish(req.Published.Value);
        
        await dbContext.SaveChangesAsync(ct);
        
        return Result.Success(new VerkiezingsmoduleResponse.PutVerkiezing{Id = verkiezing.Id});
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.PutRonde>> PutRonde(int id, VerkiezingsmoduleRequest.PutRonde req, CancellationToken ct)
    {
        var ronde = await dbContext.Rondes
            .Include(v => v.VerkiesbareFuncties)
            .FirstOrDefaultAsync(v => v.Id == id, ct);
        
        if (ronde is null)
            return Result.NotFound($"Ronde with id {id} not found");
        
        if(req.Name is not null)
            ronde.Name = req.Name;
        
        if (req.Published is not null)
            ronde.Publish(req.Published.Value);
        
        await dbContext.SaveChangesAsync(ct);
        
        return Result.Success(new VerkiezingsmoduleResponse.PutRonde{Id = ronde.Id});
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.PutVerkiesbareFunctie>> PutVerkiesbareFunctie(int id, VerkiezingsmoduleRequest.PutVerkiesbareFunctie req, CancellationToken ct)
    {
        var verkiesbareFunctie = await dbContext.VerkiesbareFuncties
            .Include(v => v.Kandidaten)
            .FirstOrDefaultAsync(v => v.Id == id, ct);
        
        if (verkiesbareFunctie is null)
            return Result.NotFound($"Verkiesbare functie with id {id} not found");
        
        if(req.Name is not null)
            verkiesbareFunctie.Name = req.Name;
        
        if (req.Stembaar is not null)
            verkiesbareFunctie.MaakStembaar(req.Stembaar.Value);
        
        await dbContext.SaveChangesAsync(ct);
        
        return Result.Success(new VerkiezingsmoduleResponse.PutVerkiesbareFunctie{Id = verkiesbareFunctie.Id});
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.PutKandidaat>> PutKandidaat(int id, VerkiezingsmoduleRequest.PutKandidaat req, CancellationToken ct)
    {
        var kandidaat = await dbContext.Kandidaten
            .FirstOrDefaultAsync(v => v.Id == id, ct);
        
        if (kandidaat is null)
            return Result.NotFound($"Kandidaten with id {id} not found");
        
        if(req.Name is not null)
            kandidaat.Name = req.Name;
        
        await dbContext.SaveChangesAsync(ct);
        
        return Result.Success(new VerkiezingsmoduleResponse.PutKandidaat{Id = kandidaat.Id});
    }
    
    #endregion
    
    #region Delete
    
    public async Task<Result<VerkiezingsmoduleResponse.DeleteVerkiezing>> DeleteVerkiezing(int id, CancellationToken ct)
    {
        var verkiezing = await dbContext.Verkiezingen.FirstOrDefaultAsync(a => a.Id == id, ct);
        
        if (verkiezing is null)
            return Result.NotFound($"Verkiezing with id {id} not found");
        
        dbContext.Remove(verkiezing);
        await dbContext.SaveChangesAsync(ct);
        
        return Result.Success(new VerkiezingsmoduleResponse.DeleteVerkiezing{ Id = verkiezing.Id});
    }

    public async Task<Result<VerkiezingsmoduleResponse.DeleteVerkiezingVoter>> DeleteVerkiezingVoter(int verkiezingId, int voterId, CancellationToken ct)
    {
        var verkiezing = await dbContext.Verkiezingen.Include(v => v.Voters).FirstOrDefaultAsync(v => v.Id == verkiezingId, ct);
        
        if (verkiezing is null)
            return Result.NotFound($"Verkiezing with id {verkiezingId} not found");
        
        var voter = await dbContext.Voters.FirstOrDefaultAsync(i => i.Id == voterId, ct);
        
        if(voter is null || !verkiezing.Voters.Contains(voter))
            return Result.NotFound($"Voter with id {voterId} not found");
        
        verkiezing.RemoveVoter(voter);
        
        dbContext.Remove(voter);
        await dbContext.SaveChangesAsync(ct);
        
        return Result.Success(new VerkiezingsmoduleResponse.DeleteVerkiezingVoter{ Id = verkiezing.Id});
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.DeleteVerkiezingRonde>> DeleteVerkiezingRonde(int verkiezingId, int rondeId, CancellationToken ct)
    {
        var verkiezing = await dbContext.Verkiezingen.Include(v => v.Rondes).FirstOrDefaultAsync(v => v.Id == verkiezingId, ct);
        
        if (verkiezing is null)
            return Result.NotFound($"Verkiezing with id {verkiezingId} not found");
        
        var ronde = await dbContext.Rondes.FirstOrDefaultAsync(i => i.Id == rondeId, ct);
        
        if(ronde is null || !verkiezing.Rondes.Contains(ronde))
            return Result.NotFound($"Ronde with id {rondeId} not found");
        
        verkiezing.RemoveRonde(ronde);

        if (verkiezing.Rondes.Count <= 0)
        {
            verkiezing.Publish(false);
        }

        dbContext.Remove(ronde);
        await dbContext.SaveChangesAsync(ct);
        
        return Result.Success(new VerkiezingsmoduleResponse.DeleteVerkiezingRonde{ Id = verkiezing.Id});
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.DeleteRondeVerkiesbareFunctie>> DeleteRondeVerkiesbareFunctie(int rondeId, int verkiesbareFunctieId, CancellationToken ct)
    {
        var ronde = await dbContext.Rondes.Include(r => r.VerkiesbareFuncties).FirstOrDefaultAsync(r => r.Id == rondeId, ct);
        
        if (ronde is null)
            return Result.NotFound($"Ronde with id {rondeId} not found");
        
        var verkiesbareFunctie = await dbContext.VerkiesbareFuncties.FirstOrDefaultAsync(i => i.Id == verkiesbareFunctieId, ct);
        
        if(verkiesbareFunctie is null || !ronde.VerkiesbareFuncties.Contains(verkiesbareFunctie))
            return Result.NotFound($"Verkiesbare functie with id {verkiesbareFunctieId} not found");
        
        ronde.RemoveVerkiesbareFunctie(verkiesbareFunctie);

        if (ronde.VerkiesbareFuncties.Count <= 0)
        {
            ronde.Publish(false);
        }

        dbContext.Remove(verkiesbareFunctie);
        await dbContext.SaveChangesAsync(ct);
        
        return Result.Success(new VerkiezingsmoduleResponse.DeleteRondeVerkiesbareFunctie{ Id = ronde.Id});
    }
    
    public async Task<Result<VerkiezingsmoduleResponse.DeleteVerkiesbareFunctieKandidaat>> DeleteVerkiesbareFunctieKandidaat(int verkiesbareFunctieId, int kandidaatId, CancellationToken ct)
    {
        var verkiesbareFunctie = await dbContext.VerkiesbareFuncties.Include(v => v.Kandidaten).FirstOrDefaultAsync(v => v.Id == verkiesbareFunctieId, ct);
        
        if (verkiesbareFunctie is null)
            return Result.NotFound($"Verkiesbare functie with id {verkiesbareFunctieId} not found");
        
        var kandidaat = await dbContext.Kandidaten.FirstOrDefaultAsync(k => k.Id == kandidaatId, ct);
        
        if(kandidaat is null || !verkiesbareFunctie.Kandidaten.Contains(kandidaat))
            return Result.NotFound($"Kandidaat with id {kandidaatId} not found");
        
        verkiesbareFunctie.RemoveKandidaat(kandidaat);

        if (verkiesbareFunctie.Kandidaten.Count <= 0)
        {
            verkiesbareFunctie.MaakStembaar(false);
        }

        dbContext.Remove(kandidaat);
        await dbContext.SaveChangesAsync(ct);
        
        return Result.Success(new VerkiezingsmoduleResponse.DeleteVerkiesbareFunctieKandidaat{ Id = verkiesbareFunctie.Id});
    }
    
    #endregion
}