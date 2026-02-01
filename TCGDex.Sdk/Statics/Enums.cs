namespace TCGDex.Sdk.Statics
{
    public enum ImageExtension
    {
        PNG,
        JPG,
        WEBP
    }

    public enum ImageQuality
    {
        HIGH,
        LOW
    }

    public enum ImageType
    {
        CardImage,
        Logo,
        Symbol
    }

    public enum FilterType
    {
        Like,           // default: name=pikachu
        NotLike,        // not:, notlike:
        Eq,             // eq: strict equality
        Neq,            // neq: strict not equality
        Gte,            // gte: greater or equal (numbers)
        Lte,            // lte: lesser or equal (numbers)
        Gt,             // gt: greater than (numbers)
        Lt,             // lt: lesser than (numbers)
        Null,           // null: is null
        NotNull         // notnull: is not null
    }

    public enum SortOrder
    {
        Asc,
        Desc
    }
}