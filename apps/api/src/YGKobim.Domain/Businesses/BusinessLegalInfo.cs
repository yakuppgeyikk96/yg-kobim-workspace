namespace YGKobim.Domain.Businesses;

public sealed class BusinessLegalInfo
{
    public string LegalName { get; private set; } = null!;
    public string TaxNumber { get; private set; } = null!;
    public string TaxOffice { get; private set; } = null!;

    private BusinessLegalInfo() { }

    public static BusinessLegalInfo Create(
        string legalName,
        string taxNumber,
        string taxOffice)
    {
        return new BusinessLegalInfo
        {
            LegalName = legalName.Trim(),
            TaxNumber = taxNumber.Trim(),
            TaxOffice = taxOffice.Trim(),
        };
    }
}
