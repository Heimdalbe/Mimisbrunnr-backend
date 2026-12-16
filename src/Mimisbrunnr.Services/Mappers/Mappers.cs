using Mimisbrunnr.Domain.Albums;
using Mimisbrunnr.Domain.Accounts;
using Mimisbrunnr.Domain.Common;
using Mimisbrunnr.Domain.Events;
using Mimisbrunnr.Domain.Praesidium;
using Mimisbrunnr.Domain.Sponsors;
using Mimisbrunnr.Domain.Verkiezingsmodule;
using Mimisbrunnr.Shared.Albums.Dtos;
using Mimisbrunnr.Shared.Accounts.Dtos;
using Mimisbrunnr.Shared.Common.Dtos;
using Mimisbrunnr.Shared.Events.Dtos;
using Mimisbrunnr.Shared.Identity;
using Mimisbrunnr.Shared.Praesidium.Dtos;
using Mimisbrunnr.Shared.Socials.Dtos;
using Mimisbrunnr.Shared.Sponsors.Dtos;
using Mimisbrunnr.Shared.Verkiezingsmodule.Dtos;

namespace Mimisbrunnr.Services.Mappers;

public static class Mappers
{
    #region Common

    #region Image
    public static ImageDto.Simple ImageToSimpleDto(Image image)
    {
        return new ImageDto.Simple
        {
            Url = image.Url,
            ThumbnailUrl = image.ThumbnailUrl,
            Description = image.Description,
        };
    }
    public static ImageDto.Detailed ImageToDetailedDto(Image image)
    {
        return new ImageDto.Detailed
        {
            Id = image.Id,
            Url = image.Url,
            ThumbnailUrl = image.ThumbnailUrl,
            Description = image.Description,
        };
    }
    #endregion

    #region SocialType
    public static SocialTypeDto.Simple SocialTypeToSimpleDto(SocialType socialType)
    {
        return new SocialTypeDto.Simple
        {
            Id = socialType.Id,
            Name = socialType.Name,
        };
    }
    public static SocialTypeDto.Detailed SocialTypeToDetailedDto(SocialType socialType)
    {
        return new SocialTypeDto.Detailed
        {
            Id = socialType.Id,
            Name = socialType.Name,
        };
    }
    #endregion

    #region Social
    public static SocialDto.Simple SocialToSimpleDto(Social social)
    {
        return new SocialDto.Simple
        {
            Id = social.Id,
            Type = SocialTypeToSimpleDto(social.Type),
            Url = social.Url
        };
    }
    public static SocialDto.Detailed SocialToDetailedDto(Social social)
    {
        return new SocialDto.Detailed
        {
            Id = social.Id,
            Type = SocialTypeToSimpleDto(social.Type),
            Url = social.Url
        };
    }
    #endregion
    
    #endregion
    
    #region Praesidium
    
    #region MemberDetails
    public static MemberDetailsDto.Simple MemberDetailtsToSimpleDto(MemberDetails  memberdetails)
    {
        return new MemberDetailsDto.Simple
        {
            Id = memberdetails.Id,
            FirstName = memberdetails.FirstName,
            LastName = memberdetails.LastName,
            Socials = memberdetails.Socials.Select(SocialToSimpleDto).ToArray(),
        };
    }
    public static MemberDetailsDto.Detailed MemberDetailtsToDetailedDto(MemberDetails  memberdetails)
    {
        return new MemberDetailsDto.Detailed
        {
            Id = memberdetails.Id,
            FirstName = memberdetails.FirstName,
            LastName = memberdetails.LastName,
            Socials = memberdetails.Socials.Select(SocialToSimpleDto).ToArray(),
            Quote = memberdetails.Quote,
            Trivia = memberdetails.Trivia,
            BirthDate = memberdetails.BirthDate,
            StudieRichting = memberdetails.StudieRichting,
            FavoriteGame = memberdetails.FavoriteGame,
            FavoriteHeimdal = memberdetails.FavoriteHeimdal,
        };
    }
    #endregion

    #region PraesidiumRole
    public static PraesidiumRoleDto.Simple RoleToSimpleDto(PraesidiumRole role)
    {
        return new PraesidiumRoleDto.Simple
        {
            Id = role.Id,
            Name = role.Name,
            Order = role.Order
        };
    }
    public static PraesidiumRoleDto.Detailed RoleToDetailedDto(PraesidiumRole role)
    {
        return new PraesidiumRoleDto.Detailed
        {
            Id = role.Id,
            Name = role.Name,
            Order = role.Order,
            Email = role.Email.Address
        };
    }
    #endregion

    #region PraesidiumTerm
    public static PraesidiumTermDto.YearRole TermToYearRoleDto(PraesidiumTerm term)
    {
        return new PraesidiumTermDto.YearRole
        {
            Role = RoleToSimpleDto(term.Role),
            Year = term.Year,
        };
    }
    
    public static PraesidiumTermDto.Simple TermToSimpleDto(PraesidiumTerm term)
    {
        return new PraesidiumTermDto.Simple
        {
            Id = term.Id,
            Member = MemberDetailtsToSimpleDto(term.MemberDetails),
            Role = RoleToSimpleDto(term.Role),
            Image = ImageToSimpleDto(term.Image),
            Year = term.Year,
        };
    }

    public static PraesidiumTermDto.Detailed TermToDetailedDto(PraesidiumTerm term)
    {
        return new PraesidiumTermDto.Detailed
        {
            Id = term.Id,
            Member = MemberDetailtsToDetailedDto(term.MemberDetails),
            Role = RoleToDetailedDto(term.Role),
            Image = ImageToSimpleDto(term.Image),
            Year = term.Year,
        };
    }
    #endregion
    
    #region EreLid
    public static ErelidDto.Simple ErelidToSimpleDto(Erelid erelid)
    {
        return new ErelidDto.Simple
        {
            Id = erelid.Id,
            Member = MemberDetailtsToSimpleDto(erelid.MemberDetails),
            Image = ImageToSimpleDto(erelid.Image),
        };
    }

    public static ErelidDto.Detailed ErelidToDetailedDto(Erelid erelid)
    {
        return new ErelidDto.Detailed
        {
            Id = erelid.Id,
            Member = MemberDetailtsToDetailedDto(erelid.MemberDetails),
            Image = ImageToSimpleDto(erelid.Image),
        };
    }
    #endregion

    #region SuperSchacht
    public static SuperSchachtDto.Simple SuperSchachtToSimpleDto(SuperSchacht superschacht)
    {
        return new SuperSchachtDto.Simple
        {
            Id = superschacht.Id,
            Member = MemberDetailtsToSimpleDto(superschacht.MemberDetails),
            Image = ImageToSimpleDto(superschacht.Image),
            Year = superschacht.Year,
        };
    }
    public static SuperSchachtDto.Detailed SuperSchachtToDetailedDto(SuperSchacht superschacht)
    {
        return new SuperSchachtDto.Detailed()
        {
            Id = superschacht.Id,
            Member = MemberDetailtsToDetailedDto(superschacht.MemberDetails),
            Image = ImageToSimpleDto(superschacht.Image),
            Year = superschacht.Year,
        };
    }
    #endregion

    #region LustrumLid
    public static LustrumLidDto.Simple LustrumLidToSimpleDto(LustrumLid lustrumLid)
    {
        return new LustrumLidDto.Simple
        {
            Id = lustrumLid.Id,
            Member = MemberDetailtsToSimpleDto(lustrumLid.MemberDetails),
            Image = ImageToSimpleDto(lustrumLid.Image),
            Year = lustrumLid.Year,
        };
    }
    public static LustrumLidDto.Detailed LustrumLidToDetailedDto(LustrumLid lustrumLid)
    {
        return new LustrumLidDto.Detailed
        {
            Id = lustrumLid.Id,
            Member = MemberDetailtsToDetailedDto(lustrumLid.MemberDetails),
            Image = ImageToSimpleDto(lustrumLid.Image),
            Year = lustrumLid.Year,
        };
    }
    #endregion
   
    #endregion

    #region Event
    // Legacy events have no stored role selection yet.
    public static IReadOnlyList<string> EventAllowedRoles(Event e) => e.AllowedRoles ?? DefaultEventRoles(e.Accessibility);

    public static List<string> DefaultEventRoles(Accessibility accessibility) => accessibility switch
    {
        Accessibility.OPEN => [],
        Accessibility.HEIMIES => [AppRoles.Heimie],
        Accessibility.CLOSED => [AppRoles.Schacht, AppRoles.Commilitones],
        _ => ["Unknown"] // Fail closed for an unsupported stored audience.
    };

    public static EventDto.Simple EventToSimpleDto(Event e)
    {
        return new EventDto.Simple
        {
            Id = e.Id,
            Category = e.Category.ToString(),
            Accessibility = e.Accessibility.ToString(),
            AllowedRoles = EventAllowedRoles(e),
            Name = e.Name,
            Start = e.Start,
            End = e.End,
            Banner = e.Banner is null? null : ImageToSimpleDto(e.Banner),
            EntryFee = e.EntryFee,
            Url = e.Url,
            Published = e.Published,
        };
    }

    public static EventDto.Detailed EventToDetailedDto(Event e)
    {
        return new EventDto.Detailed
        {
            Id = e.Id,
            Category = e.Category.ToString(),
            Accessibility = e.Accessibility.ToString(),
            AllowedRoles = EventAllowedRoles(e),
            Name = e.Name,
            Location = e.Location,
            Start = e.Start,
            End = e.End,
            Description = e.Description,
            ICal = e.ICal,
            Banner = e.Banner is null? null : ImageToSimpleDto(e.Banner),
            Sponsors = e.Sponsors.Select(SponsorToSimpleDto).ToArray(),
            EntryFee = e.EntryFee,
            Url = e.Url,
            Published = e.Published,
        };

    }
    #endregion
    
    #region Sponsor

    public static SponsorDto.Simple SponsorToSimpleDto(Sponsor sponsor)
    {
        return new SponsorDto.Simple
        {
            Id = sponsor.Id,
            Name = sponsor.Name,
            Logo = ImageToSimpleDto(sponsor.Logo),
            Website = sponsor.Website,
            Order = sponsor.Order,
            OnHomePage = sponsor.OnHomePage,
            OnSponsorPage = sponsor.OnSponsorPage
        };
    }

    public static SponsorDto.Detailed SponsorToDetailedDto(Sponsor sponsor)
    {
        return new SponsorDto.Detailed
        {
            Id = sponsor.Id,
            Name = sponsor.Name,
            Logo = ImageToSimpleDto(sponsor.Logo),
            Website = sponsor.Website,
            Benefits = sponsor.Benefits,
            Description =  sponsor.Description,
            Rank = sponsor.SponsorRank.ToString(),
            LanSponsorRank = sponsor.LanSponsorRank.ToString(),
            Order = sponsor.Order,
            OnHomePage = sponsor.OnHomePage,
            OnSponsorPage = sponsor.OnSponsorPage
        };
    }
    
    #endregion
    
    #region Album

    public static AlbumDto.Simple AlbumToSimpleDto(Album album)
    {
        return new AlbumDto.Simple
        {
            Id = album.Id,
            Name = album.Name,
            Date = album.Date,
            CoverImage = album.CoverImage is null ? null : ImageToSimpleDto(album.CoverImage),
            Published = album.Published,
        };
    }

    public static AlbumDto.Detailed AlbumToDetailedDto(Album album)
    {
        return new AlbumDto.Detailed
        {
            Id = album.Id,
            Name = album.Name,
            Date = album.Date,
            CoverImage = album.CoverImage is null ? null : ImageToSimpleDto(album.CoverImage),
            Images = album.Images.Select(ImageToDetailedDto).ToArray(),
            Description = album.Description,
            Published = album.Published,
        };
    }

    #endregion

    #region Account

    public static AccountDto.Simple AccountToSimpleDto(Account account)
    {
        return new AccountDto.Simple
        {
            Id = account.Id,
            Name = account.Name,
            FirstName = account.FirstName,
            LastName = account.LastName,
        };
    }

    public static AccountDto.Detailed AccountToDetailedDto(Account account)
    {
        return new AccountDto.Detailed
        {
            Id = account.Id,
            Name = account.Name,
            FirstName = account.FirstName,
            LastName = account.LastName,
            Email = account.Email.Address
        };
    }

    #endregion
    
    #region Verkiezingsmodule
    
    public static VerkiezingDto.Simple VerkiezingToSimpleDto(Verkiezing verkiezing)
    {
        return new VerkiezingDto.Simple
        {
            Id = verkiezing.Id,
            Name = verkiezing.Name,
            Date = verkiezing.Date,
            Published = verkiezing.Published,
        };
    }

    public static VerkiezingDto.Detailed VerkiezingToDetailedDto(Verkiezing verkiezing)
    {
        return new VerkiezingDto.Detailed
        {
            Id = verkiezing.Id,
            Name = verkiezing.Name,
            Date = verkiezing.Date,
            Rondes = verkiezing.Rondes.Select(RondeToDetailedDto).ToArray(),
            Voters = verkiezing.Voters.Select(VoterToDetailedDto).ToArray(),
            Published = verkiezing.Published,
        };
    }
    
    public static RondeDto.Simple RondeToSimpleDto(Ronde ronde)
    {
        return new RondeDto.Simple
        {
            Id = ronde.Id,
            Name = ronde.Name,
            Published = ronde.Published,
        };
    }

    public static RondeDto.Detailed RondeToDetailedDto(Ronde ronde)
    {
        return new RondeDto.Detailed
        {
            Id = ronde.Id,
            Name = ronde.Name,
            VerkiesbareFuncties = ronde.VerkiesbareFuncties.Select(VerkiesbareFunctieToDetailedDto).ToArray(),
            Published = ronde.Published,
        };
    }
    
    public static VerkiesbareFunctieDto.Simple VerkiesbareFunctieToSimpleDto(VerkiesbareFunctie verkiesbareFunctie)
    {
        return new VerkiesbareFunctieDto.Simple
        {
            Id = verkiesbareFunctie.Id,
            Name = verkiesbareFunctie.Name,
            Stembaar = verkiesbareFunctie.Stembaar,
        };
    }

    public static VerkiesbareFunctieDto.Detailed VerkiesbareFunctieToDetailedDto(VerkiesbareFunctie verkiesbareFunctie)
    {
        return new VerkiesbareFunctieDto.Detailed
        {
            Id = verkiesbareFunctie.Id,
            Name = verkiesbareFunctie.Name,
            Kandidaten = verkiesbareFunctie.Kandidaten.Select(KandidaatToDetailedDto).ToArray(),
            Stembaar = verkiesbareFunctie.Stembaar,
        };
    }
    
    public static KandidaatDto.Simple KandidaatToSimpleDto(Kandidaat kandidaat)
    {
        return new KandidaatDto.Simple
        {
            Id = kandidaat.Id,
            Name = kandidaat.Name,
        };
    }

    public static KandidaatDto.Detailed KandidaatToDetailedDto(Kandidaat kandidaat)
    {
        return new KandidaatDto.Detailed
        {
            Id = kandidaat.Id,
            Name = kandidaat.Name,
            AantalStemmen = kandidaat.AantalStemmen,
        };
    }

    public static VoterDto.Detailed VoterToDetailedDto(Voter voter)
    {
        return new VoterDto.Detailed
        {
            Id = voter.Id,
            Account = AccountToDetailedDto(voter.Account),
            Volmacht = voter.Volmacht is null ? null :AccountToDetailedDto(voter.Volmacht),
        };
    }
    
    #endregion
}
