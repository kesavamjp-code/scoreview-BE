namespace FSH.WebApi.Domain.Cricket.Masters;

public class Ground : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string? Code { get; private set; }
    public string City { get; private set; } = string.Empty;
    public string? State { get; private set; }
    public string? Country { get; private set; }
    public string? Address { get; private set; }
    public string? Landmark { get; private set; }
    public double? Latitude { get; private set; }
    public double? Longitude { get; private set; }
    public int? SeatingCapacity { get; private set; }
    public bool HasFloodLights { get; private set; }
    public int PitchCount { get; private set; } = 1;
    public Guid? PitchTypeId { get; private set; }
    public string? ContactPerson { get; private set; }
    public string? ContactMobile { get; private set; }
    public string? ImageUrl { get; private set; }
    public string? Description { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private Ground()
    {
    }

    public Ground(
        string name,
        string? code,
        string city,
        string? state,
        string? country,
        string? address,
        string? landmark,
        double? latitude,
        double? longitude,
        int? seatingCapacity,
        bool hasFloodLights,
        int pitchCount,
        Guid? pitchTypeId,
        string? contactPerson,
        string? contactMobile,
        string? imageUrl,
        string? description)
    {
        Name = name;
        Code = code;
        City = city;
        State = state;
        Country = country;
        Address = address;
        Landmark = landmark;
        Latitude = latitude;
        Longitude = longitude;
        SeatingCapacity = seatingCapacity;
        HasFloodLights = hasFloodLights;
        PitchCount = pitchCount > 0 ? pitchCount : 1;
        PitchTypeId = pitchTypeId;
        ContactPerson = contactPerson;
        ContactMobile = contactMobile;
        ImageUrl = imageUrl;
        Description = description;
        IsActive = true;
    }

    public Ground Update(
        string name,
        string? code,
        string city,
        string? state,
        string? country,
        string? address,
        string? landmark,
        double? latitude,
        double? longitude,
        int? seatingCapacity,
        bool hasFloodLights,
        int pitchCount,
        Guid? pitchTypeId,
        string? contactPerson,
        string? contactMobile,
        string? imageUrl,
        string? description,
        bool isActive)
    {
        Name = name;
        Code = code;
        City = city;
        State = state;
        Country = country;
        Address = address;
        Landmark = landmark;
        Latitude = latitude;
        Longitude = longitude;
        SeatingCapacity = seatingCapacity;
        HasFloodLights = hasFloodLights;
        PitchCount = pitchCount > 0 ? pitchCount : PitchCount;
        PitchTypeId = pitchTypeId;
        ContactPerson = contactPerson;
        ContactMobile = contactMobile;
        ImageUrl = imageUrl;
        Description = description;
        IsActive = isActive;
        return this;
    }

    public Ground ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}

public class TournamentCategory : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string? Code { get; private set; }
    public string? Description { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private TournamentCategory()
    {
    }

    public TournamentCategory(string name, string? code, string? description, int displayOrder)
    {
        Name = name;
        Code = code;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = true;
    }

    public TournamentCategory Update(string name, string? code, string? description, int displayOrder, bool isActive)
    {
        Name = name;
        Code = code;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = isActive;
        return this;
    }
}

public class BallType : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string? Code { get; private set; }
    public string? Color { get; private set; }
    public int? WeightGrams { get; private set; }
    public string? Description { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private BallType()
    {
    }

    public BallType(string name, string? code, string? color, int? weightGrams, string? description, int displayOrder)
    {
        Name = name;
        Code = code;
        Color = color;
        WeightGrams = weightGrams;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = true;
    }

    public BallType Update(string name, string? code, string? color, int? weightGrams, string? description, int displayOrder, bool isActive)
    {
        Name = name;
        Code = code;
        Color = color;
        WeightGrams = weightGrams;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = isActive;
        return this;
    }
}

public class PitchType : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string? Code { get; private set; }
    public string? Surface { get; private set; }
    public string? Description { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private PitchType()
    {
    }

    public PitchType(string name, string? code, string? surface, string? description, int displayOrder)
    {
        Name = name;
        Code = code;
        Surface = surface;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = true;
    }

    public PitchType Update(string name, string? code, string? surface, string? description, int displayOrder, bool isActive)
    {
        Name = name;
        Code = code;
        Surface = surface;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = isActive;
        return this;
    }
}

public class MatchType : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string? Code { get; private set; }
    public int DefaultOvers { get; private set; } = 20;
    public int MaxOversPerBowler { get; private set; } = 4;
    public int PowerplayOvers { get; private set; } = 6;
    public int BallsPerOver { get; private set; } = 6;
    public string? Description { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private MatchType()
    {
    }

    public MatchType(
        string name,
        string? code,
        int defaultOvers,
        int maxOversPerBowler,
        int powerplayOvers,
        int ballsPerOver,
        string? description,
        int displayOrder)
    {
        Name = name;
        Code = code;
        DefaultOvers = defaultOvers;
        MaxOversPerBowler = maxOversPerBowler;
        PowerplayOvers = powerplayOvers;
        BallsPerOver = ballsPerOver > 0 ? ballsPerOver : 6;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = true;
    }

    public MatchType Update(
        string name,
        string? code,
        int defaultOvers,
        int maxOversPerBowler,
        int powerplayOvers,
        int ballsPerOver,
        string? description,
        int displayOrder,
        bool isActive)
    {
        Name = name;
        Code = code;
        DefaultOvers = defaultOvers;
        MaxOversPerBowler = maxOversPerBowler;
        PowerplayOvers = powerplayOvers;
        BallsPerOver = ballsPerOver > 0 ? ballsPerOver : 6;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = isActive;
        return this;
    }
}

public class City : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string? State { get; private set; }
    public string Country { get; private set; } = "India";
    public string? Pincode { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private City()
    {
    }

    public City(string name, string? state, string country, string? pincode)
    {
        Name = name;
        State = state;
        Country = string.IsNullOrWhiteSpace(country) ? "India" : country;
        Pincode = pincode;
        IsActive = true;
    }

    public City Update(string name, string? state, string country, string? pincode, bool isActive)
    {
        Name = name;
        State = state;
        Country = string.IsNullOrWhiteSpace(country) ? Country : country;
        Pincode = pincode;
        IsActive = isActive;
        return this;
    }
}

public class PlayerRole : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string? Code { get; private set; }
    public string? Description { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private PlayerRole()
    {
    }

    public PlayerRole(string name, string? code, string? description, int displayOrder)
    {
        Name = name;
        Code = code;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = true;
    }

    public PlayerRole Update(string name, string? code, string? description, int displayOrder, bool isActive)
    {
        Name = name;
        Code = code;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = isActive;
        return this;
    }
}

public class BattingStyle : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string? Code { get; private set; }
    public string? Description { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private BattingStyle()
    {
    }

    public BattingStyle(string name, string? code, string? description, int displayOrder)
    {
        Name = name;
        Code = code;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = true;
    }

    public BattingStyle Update(string name, string? code, string? description, int displayOrder, bool isActive)
    {
        Name = name;
        Code = code;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = isActive;
        return this;
    }
}

public class BowlingStyle : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string? Code { get; private set; }
    public string? Category { get; private set; }
    public string? Description { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private BowlingStyle()
    {
    }

    public BowlingStyle(string name, string? code, string? category, string? description, int displayOrder)
    {
        Name = name;
        Code = code;
        Category = category;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = true;
    }

    public BowlingStyle Update(string name, string? code, string? category, string? description, int displayOrder, bool isActive)
    {
        Name = name;
        Code = code;
        Category = category;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = isActive;
        return this;
    }
}

public class OfficialRole : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string? Code { get; private set; }
    public string? Description { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private OfficialRole()
    {
    }

    public OfficialRole(string name, string? code, string? description, int displayOrder)
    {
        Name = name;
        Code = code;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = true;
    }

    public OfficialRole Update(string name, string? code, string? description, int displayOrder, bool isActive)
    {
        Name = name;
        Code = code;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = isActive;
        return this;
    }
}

public class ExtraType : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public int DefaultRuns { get; private set; } = 1;
    public bool IsLegalDelivery { get; private set; }
    public bool CountsAgainstBowler { get; private set; } = true;
    public string? Description { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private ExtraType()
    {
    }

    public ExtraType(
        string name,
        string code,
        int defaultRuns,
        bool isLegalDelivery,
        bool countsAgainstBowler,
        string? description,
        int displayOrder)
    {
        Name = name;
        Code = code;
        DefaultRuns = defaultRuns;
        IsLegalDelivery = isLegalDelivery;
        CountsAgainstBowler = countsAgainstBowler;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = true;
    }

    public ExtraType Update(
        string name,
        string code,
        int defaultRuns,
        bool isLegalDelivery,
        bool countsAgainstBowler,
        string? description,
        int displayOrder,
        bool isActive)
    {
        Name = name;
        Code = code;
        DefaultRuns = defaultRuns;
        IsLegalDelivery = isLegalDelivery;
        CountsAgainstBowler = countsAgainstBowler;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = isActive;
        return this;
    }
}

public class WicketType : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public bool CreditsBowler { get; private set; } = true;
    public bool RequiresFielder { get; private set; }
    public string? Description { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private WicketType()
    {
    }

    public WicketType(
        string name,
        string code,
        bool creditsBowler,
        bool requiresFielder,
        string? description,
        int displayOrder)
    {
        Name = name;
        Code = code;
        CreditsBowler = creditsBowler;
        RequiresFielder = requiresFielder;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = true;
    }

    public WicketType Update(
        string name,
        string code,
        bool creditsBowler,
        bool requiresFielder,
        string? description,
        int displayOrder,
        bool isActive)
    {
        Name = name;
        Code = code;
        CreditsBowler = creditsBowler;
        RequiresFielder = requiresFielder;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = isActive;
        return this;
    }
}

public class ResultType : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private ResultType()
    {
    }

    public ResultType(string name, string code, string? description, int displayOrder)
    {
        Name = name;
        Code = code;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = true;
    }

    public ResultType Update(string name, string code, string? description, int displayOrder, bool isActive)
    {
        Name = name;
        Code = code;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = isActive;
        return this;
    }
}

public class AwardType : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private AwardType()
    {
    }

    public AwardType(string name, string code, string? description, int displayOrder)
    {
        Name = name;
        Code = code;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = true;
    }

    public AwardType Update(string name, string code, string? description, int displayOrder, bool isActive)
    {
        Name = name;
        Code = code;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = isActive;
        return this;
    }
}
